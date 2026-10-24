// Enables the MCP-for-Unity HTTP bridge to auto-start with the editor.
//
// The bridge is how the external tooling drives this project (load a live, seek, capture,
// measure). The package ships this off by default and only turns it on when you click the
// toggle in its Advanced settings window — which means an editor restart silently loses the
// bridge until someone opens that window. Setting the package's own preference here keeps it
// on, so `http://127.0.0.1:8080/mcp` comes back by itself after a reload.
//
// It writes only the package's own key and does nothing else; remove this file to opt out.
using UnityEditor;

[InitializeOnLoad]
internal static class McpAutoStart
{
    static McpAutoStart()
    {
        EditorPrefs.SetBool("MCPForUnity.AutoStartOnLoad", true);
    }
}
