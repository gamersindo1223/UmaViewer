"""Small strict client for the local Unity HTTP MCP bridge."""

import argparse
import io
import itertools
import json
import sys
import urllib.error
import urllib.request


class McpError(RuntimeError):
    pass


_NO_RESPONSE = object()


def matching_response(messages, request_id):
    messages = messages if isinstance(messages, list) else [messages]
    for message in messages:
        if not isinstance(message, dict) or message.get("id") != request_id:
            continue
        if "error" in message:
            raise McpError(json.dumps(message["error"], ensure_ascii=False))
        if "result" not in message:
            raise McpError("Response has neither result nor error")
        return message["result"]
    return _NO_RESPONSE


def read_sse_response(stream, request_id):
    """Consume complete SSE events, returning before EOF when this RPC responds."""
    data = []
    while True:
        raw = stream.readline()
        eof = raw in (b"", "")
        line = raw.decode("utf-8") if isinstance(raw, bytes) else raw
        line = line.rstrip("\r\n")
        if not line:
            if data:
                result = matching_response(json.loads("\n".join(data)), request_id)
                data.clear()
                if result is not _NO_RESPONSE:
                    return result
            if eof:
                break
        elif line.startswith("data:"):
            value = line[5:]
            data.append(value[1:] if value.startswith(" ") else value)
        # Ignore comments, event names, ids, retries and unrelated notifications.
    raise McpError(f"No response for request {request_id!r}")


def response_for(raw, request_id):
    """Parse a buffered JSON response or SSE fixture without accepting notifications."""
    text = raw.decode("utf-8") if isinstance(raw, bytes) else raw
    if text.lstrip().startswith(("{", "[")):
        result = matching_response(json.loads(text), request_id)
        if result is not _NO_RESPONSE:
            return result
        raise McpError(f"No response for request {request_id!r}")
    return read_sse_response(io.StringIO(text), request_id)


def tool_result(result):
    if result.get("isError"):
        raise McpError(json.dumps(result, ensure_ascii=False))
    value = result.get("structuredContent")
    if value is None:
        texts = [entry["text"] for entry in result.get("content", []) if entry.get("type") == "text"]
        if len(texts) == 1:
            try:
                value = json.loads(texts[0])
            except json.JSONDecodeError:
                value = texts[0]
        else:
            value = texts if texts else result
    if isinstance(value, dict) and isinstance(value.get("result"), dict) and "success" in value["result"]:
        value = value["result"]
    if isinstance(value, dict) and value.get("success") is False:
        raise McpError(json.dumps(value, ensure_ascii=False))
    return value


class UnityMcp:
    def __init__(self, url="http://127.0.0.1:8080/mcp", timeout=60):
        self.url, self.timeout = url, timeout
        self.session_id = None
        self.ids = itertools.count(1)
        self.request("initialize", {
            "protocolVersion": "2024-11-05", "capabilities": {},
            "clientInfo": {"name": "umaviewer-fidelity", "version": "1"},
        })
        self.request("notifications/initialized", notification=True)

    def request(self, method, params=None, notification=False):
        payload = {"jsonrpc": "2.0", "method": method}
        if params is not None:
            payload["params"] = params
        if not notification:
            payload["id"] = next(self.ids)
        headers = {"Content-Type": "application/json", "Accept": "application/json, text/event-stream"}
        if self.session_id:
            headers["Mcp-Session-Id"] = self.session_id
        request = urllib.request.Request(self.url, json.dumps(payload).encode(), headers, method="POST")
        try:
            with urllib.request.urlopen(request, timeout=self.timeout) as response:
                self.session_id = response.headers.get("Mcp-Session-Id", self.session_id)
                if notification:
                    return None
                content_type = response.headers.get("Content-Type", "").split(";", 1)[0].strip().lower()
                if content_type == "text/event-stream":
                    return read_sse_response(response, payload["id"])
                return response_for(response.read(), payload["id"])
        except urllib.error.HTTPError as error:
            raise McpError(f"HTTP {error.code}: {error.read().decode(errors='replace')}") from error

    def resource(self, uri):
        result = self.request("resources/read", {"uri": uri})
        values = []
        for entry in result.get("contents", []):
            if "text" not in entry:
                continue
            try:
                values.append(json.loads(entry["text"]))
            except json.JSONDecodeError:
                values.append(entry["text"])
        return values[0] if len(values) == 1 else values

    def tool(self, name, **arguments):
        return tool_result(self.request("tools/call", {"name": name, "arguments": arguments}))

    def execute(self, code):
        return self.tool("execute_code", action="execute", code=code)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--timeout", type=float, default=60)
    commands = parser.add_subparsers(dest="command", required=True)
    commands.add_parser("code", help="Execute C# from stdin")
    resource = commands.add_parser("resource")
    resource.add_argument("uri")
    tool = commands.add_parser("tool")
    tool.add_argument("name")
    tool.add_argument("--arguments", default="{}", help="JSON object, or '-' for stdin")
    commands.add_parser("list")
    args = parser.parse_args()
    client = UnityMcp(timeout=args.timeout)
    if args.command == "code":
        result = client.execute(sys.stdin.read())
    elif args.command == "resource":
        result = client.resource(args.uri)
    elif args.command == "list":
        result = client.request("tools/list")
    else:
        arguments = json.loads(sys.stdin.read() if args.arguments == "-" else args.arguments)
        result = client.tool(args.name, **arguments)
    print(json.dumps(result, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    try:
        main()
    except (McpError, urllib.error.URLError, TimeoutError, json.JSONDecodeError) as error:
        print(str(error), file=sys.stderr)
        sys.exit(1)
