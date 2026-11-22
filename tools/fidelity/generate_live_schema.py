"""Offline field-only Gallop.Live.Cutt schema import. Run with Python -I.

Reads a completed live_inventory census, retained raw bundles, and named dump.cs.
Never imports generate_gacha_schema (it writes on import), invokes Unity/the game,
edits existing carriers, or substitutes Object/int for unresolved typed PPtrs.
--out must be NEW. --allow-blocked emits only independent validated roots while
reporting blocked families. --emit installs at a NEW path in umamusume. Worksheet
integration is returned separately; neither import nor occurrence means playback.
"""
from __future__ import annotations
import argparse
import ast
from bisect import bisect_right
from collections import Counter, defaultdict
from dataclasses import dataclass, field
import gzip
import hashlib
import json
from pathlib import Path
import re
import sys
import uuid

NS = "Gallop.Live.Cutt"
WORKSHEET = NS + ".LiveTimelineWorkSheet"
ASSEMBLY = "umamusume"
OUTPUT = "LiveTimelineNativeSchema.g.cs"
FORMAT = "umaviewer.native-live-schema/1"
# audit_existing: an extra current field absent from the native/raw schema does
# not change any imported field's name/type. Preserve that compatibility note;
# identity, ordinal, storage and missing-member findings (including future codes)
# must fail closed. Missing enum names are not an exact native source contract,
# even when C# can hold their numeric values without declaring the members.
INFORMATIONAL_AUDITS = frozenset({"legacy_extra_serialized_field"})
# run: --allow-blocked bypasses only the batch gate, never dependency validation.
# An existing_schema_error or an unknown status is NOT an accepted root.
ACCEPTED_ROOT_STATUSES = frozenset({"existing", "ready_schema_only", "excluded_other_owner"})
EXCLUDED_PREFIXES = (
    "LiveTimelineTextureAnimation", "LiveTimelineKeyTextureAnimation",
    "LiveTimelineRenderer", "LiveTimelineKeyRenderer", "LiveTimelineKeyTailMotion",
    "LiveTimelineCharaWind", "LiveTimelineKeyCharaWind", "LiveTimelineDefine",
)
PRIMITIVES = {
    "bool": {"bool", "UInt8"}, "byte": {"UInt8", "unsigned char"},
    "sbyte": {"SInt8"}, "short": {"short", "SInt16"},
    "ushort": {"unsigned short", "UInt16"}, "int": {"int", "SInt32"},
    "uint": {"unsigned int", "UInt32"}, "long": {"SInt64"},
    "ulong": {"UInt64"}, "float": {"float"}, "double": {"double"},
    "char": {"char", "UInt16"}, "string": {"string"},
}
ALIASES = dict(zip(
    ("Boolean", "Byte", "SByte", "Int16", "UInt16", "Int32", "UInt32", "Int64", "UInt64", "Single", "Double", "Char", "String", "Object"),
    (*PRIMITIVES.keys(), "object"),
))
# Unity serialization tokens, NOT inferred game names or authored values.
UNITY_VALUES = {
    "UnityEngine.Vector2": {"Vector2f"}, "UnityEngine.Vector3": {"Vector3f"},
    "UnityEngine.Vector4": {"Vector4f"}, "UnityEngine.Quaternion": {"Quaternionf"},
    "UnityEngine.Color": {"ColorRGBA"}, "UnityEngine.Vector2Int": {"int2_storage"},
    "UnityEngine.Vector3Int": {"int3_storage"}, "UnityEngine.AnimationCurve": {"AnimationCurve"},
}
UNITY_OBJECTS = {
    "UnityEngine.Object", "UnityEngine.GameObject", "UnityEngine.Transform",
    "UnityEngine.AnimationClip", "UnityEngine.Texture", "UnityEngine.Texture2D",
    "UnityEngine.Material", "UnityEngine.ScriptableObject", "UnityEngine.MonoBehaviour",
}
UNITY_IMPORTS = {x.rsplit(".", 1)[-1]: x for x in UNITY_VALUES.keys() | UNITY_OBJECTS}
# _dump_oct/artifacts/dump.cs, UnityEngine.CoreModule: WrapMode TypeDefIndex 47471,
# LightShadows 47570, FogMode 47571. Identities only; storage/assembly stay native-checked.
UNITY_IMPORTS.update({x: "UnityEngine." + x for x in ("LightShadows", "WrapMode", "FogMode")})
UNITY_IMPORTS.update({x: "UnityEngine.Rendering." + x for x in (
    "BlendMode", "ShadowCastingMode", "AmbientMode", "CompareFunction", "CullMode")})
KEYWORDS = set("abstract as base bool break byte case catch char checked class const continue decimal default delegate do double else enum event explicit extern false finally fixed float for foreach goto if implicit in int interface internal is lock long namespace new null object operator out override params private protected public readonly ref return sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe ushort using virtual void volatile while".split())
IDENTIFIER = re.compile(r"^[A-Za-z_][A-Za-z_0-9]*$")

class SchemaError(ValueError):
    def __init__(self, code, detail):
        self.code, self.detail = code, detail
        super().__init__(f"{code}: {detail}")

def require(condition, code, detail):
    if not condition:
        raise SchemaError(code, detail)

def canonical(value):
    return json.dumps(value, sort_keys=True, ensure_ascii=True, allow_nan=False, separators=(",", ":"))

def sha(data):
    return hashlib.sha256(data).hexdigest()

def digest(value):
    return sha(canonical(value).encode("utf-8"))

def read_bytes(path, expected=None):
    path = Path(path).resolve(strict=True)
    before = path.stat()
    data = path.read_bytes()
    after = path.stat()
    require((before.st_size, before.st_mtime_ns) == (after.st_size, after.st_mtime_ns), "source_changed", str(path))
    identity = {"size": len(data), "sha256": sha(data)}
    if expected is not None:
        require(all(identity[k] == expected[k] for k in identity), "evidence_hash_mismatch", str(path))
    return data, identity

def read_json(path, expected=None):
    raw, identity = read_bytes(path, expected)
    if str(path).endswith(".gz"):
        raw = gzip.decompress(raw)
    return json.loads(raw.decode("utf-8-sig")), identity

def safe_child(root, relative):
    path = Path(root) / relative
    require(not Path(relative).is_absolute() and ".." not in Path(relative).parts, "unsafe_evidence_path", relative)
    require(path.resolve().is_relative_to(Path(root).resolve()), "unsafe_evidence_path", relative)
    return path

def compact_type(text):
    return re.sub(r"\s+", "", text).replace("global::", "")

def split_top(text, delimiter=","):
    result, start, depth = [], 0, 0
    for i, c in enumerate(text):
        if c in "<([{": depth += 1
        elif c in ">)]}": depth -= 1
        elif c == delimiter and depth == 0:
            result.append(text[start:i].strip()); start = i + 1
    if text[start:].strip(): result.append(text[start:].strip())
    return result

def generic(text):
    text = compact_type(text)
    if "<" not in text: return text, []
    require(text.endswith(">"), "unsupported_type_syntax", text)
    name, args = text.split("<", 1)
    return name, split_top(args[:-1])

def csharp_name(name):
    require(bool(IDENTIFIER.fullmatch(name)), "unemittable_identifier", name)
    return "@" + name if name in KEYWORDS else name

def cs_type(name):
    if name.endswith("[]"): return cs_type(name[:-2]) + "[]"
    outer, args = generic(name)
    value = outer if outer in PRIMITIVES or outer == "object" else "global::" + outer
    if args: value += "<" + ", ".join(cs_type(x) for x in args) + ">"
    return value

@dataclass
class Field:
    name: str
    type: str
    access: str = "public"
    serialized: bool = True
    reference: bool = False
    offset: str | None = None
    line: int = 0

@dataclass
class Type:
    name: str
    kind: str
    bases: list[str] = field(default_factory=list)
    fields: list[Field] = field(default_factory=list)
    values: list[tuple[str, int]] = field(default_factory=list)
    enum_underlying: str = "int"
    flags: bool = False
    assembly: str = ASSEMBLY
    line: int = 0
    type_def_index: int | None = None
    body_sha256: str = ""
    path: str = ""
    parameters: list[str] = field(default_factory=list)
    usings: list[str] = field(default_factory=list)
    static_usings: list[str] = field(default_factory=list)
    abstract_members: list[str] = field(default_factory=list)
    methods: list[str] = field(default_factory=list)
    modifiers: list[str] = field(default_factory=list)

    def schema(self):
        return {"name": self.name, "kind": self.kind, "bases": self.bases,
                "assembly": self.assembly, "parameters": self.parameters,
                "fields": [vars(f) | {"line": None} for f in self.fields],
                "values": self.values, "enum_underlying": self.enum_underlying, "flags": self.flags}

def enum_integer(text, known):
    text = re.sub(r"(?<=\d)[uUlL]+\b", "", text.strip())
    text = re.sub(r"\b([A-Za-z_]\w*\.)+([A-Za-z_]\w*)", r"\2", text)
    def evaluate(node):
        if isinstance(node, ast.Constant) and isinstance(node.value, int): return node.value
        if isinstance(node, ast.Name) and node.id in known: return known[node.id]
        if isinstance(node, ast.UnaryOp):
      
            val = evaluate(node.operand)
            if isinstance(node.op, ast.USub): return -val
            if isinstance(node.op, ast.UAdd): return val
            if isinstance(node.op, ast.Invert): return ~val
        if isinstance(node, ast.BinOp):
            a, b = evaluate(node.left), evaluate(node.right)
            operations = {ast.BitOr: lambda: a | b, ast.BitAnd: lambda: a & b, ast.BitXor: lambda: a ^ b,
                          ast.LShift: lambda: a << b, ast.RShift: lambda: a >> b, ast.Add: lambda: a + b,
                          ast.Sub: lambda: a - b, ast.Mult: lambda: a * b}
            if type(node.op) in operations: return operations[type(node.op)]()
        raise SchemaError("unsupported_enum_expression", text)
    return evaluate(ast.parse(text, mode="eval").body)

class NativeSource:
    """Decode referenced bodies only. Bind empty-namespace nested declarations to
    the NEXT same-image owner TypeDef, never a global short-name dictionary.
    """
    def __init__(self, text, identity=None):
        self.identity = identity or {"sha256": sha(text.encode()), "size": len(text.encode())}
        self.declarations, self.cache = {}, {}
        self.images = [(int(n), name.removesuffix(".dll")) for name, n in re.findall(
            r"(?m)^// Image \d+: ([^\n]+?) - (\d+)\s*$", text)]
        require(bool(self.images), "missing_native_assemblies", "dump.cs image table required")
        self.images.sort()
        line_starts = [m.start() for m in re.finditer("\n", text)]
        starts = list(re.finditer(r"(?m)^// Namespace:([^\n]*)\n", text))
        raw = []
        header = re.compile(r"(?m)^((?:public|private|internal|protected)[^\n]*?)\b(class|struct|enum|interface)\s+(.+?)\s*(?::\s*([^\n]+?))?\s*// TypeDefIndex: (\d+)\s*$")
        for i, start in enumerate(starts):
            body = text[start.end():starts[i+1].start() if i+1 < len(starts) else len(text)]
            match = header.search(body)
            if not match: continue
            mods, kind, declared, parent, idx = match.groups()
            declared = declared.strip()
            name, parameters = generic(declared) if re.fullmatch(r"[\w.]+<[^<>]+>", declared) else (declared, [])
            index = int(idx)
            assembly = self.images[bisect_right([x[0] for x in self.images], index)-1][1]
            raw.append({"namespace": start[1].strip(), "declared": name, "parameters": parameters,
                        "kind": kind, "bases": split_top(parent or ""), "index": index, "assembly": assembly,
                        "body": body, "line": bisect_right(line_starts, start.end()+match.start())+1,
                        "body_line": bisect_right(line_starts, start.end())+1, "mods": mods.split()})
        outers = defaultdict(list)
        for d in raw:
            if "." not in d["declared"]: outers[d["assembly"], d["declared"]].append(d)
        for d in raw:
            namespace = d["namespace"]
            if not namespace and "." in d["declared"]:
                owner = next((o for o in outers[d["assembly"], d["declared"].split(".")[0]] if o["index"] > d["index"]), None)
                if owner is not None: namespace = owner["namespace"]
            full = (namespace + "." if namespace else "") + d["declared"]
            self.declarations.setdefault(full, []).append(d)
        require(WORKSHEET in self.declarations, "wrong_native_namespace", WORKSHEET + " is absent")
        self.scope_hash = digest({n: [sha(x["body"].encode()) for x in v] for n, v in self.declarations.items() if n.startswith(NS + ".")})

    def has(self, name): return name in self.declarations

    def get(self, name):
        if name in self.cache: return self.cache[name]
        rows = self.declarations.get(name, [])
        require(len(rows) == 1, "unresolved_native_type", f"{name} ({len(rows)} declarations)")
        d = rows[0]
        t = Type(name, d["kind"], d["bases"], assembly=d["assembly"], line=d["line"],
                 type_def_index=d["index"], body_sha256=sha(d["body"].encode()),
                 parameters=d["parameters"], modifiers=d["mods"])
        t.flags = bool(re.search(r"(?m)^\[(?:System\.)?Flags\]", d["body"]))
        in_fields, attrs = False, []
        field_re = re.compile(r"^\s*(public|private|internal|protected)\s+((?:(?:static|readonly|volatile)\s+)*)(.+?)\s+([^\s;=]+);\s*//\s*(0x[0-9a-fA-F]+)")
        for i, line in enumerate(d["body"].splitlines()):
            if line.strip() == "// Fields": in_fields = True; continue
            if line.strip() in ("// Properties", "// Methods"): in_fields = False
            if not in_fields: continue
            if line.strip().startswith("["): attrs.append(line.strip()); continue
            if t.kind == "enum":
                m = re.match(r"\s*public const .+? (\w+) = (.+?);", line)
                if m:
                    t.values.append((m[1], enum_integer(m[2], dict(t.values)))); continue
            m = field_re.match(line)
            if m:
                access, mods, ty, fieldname, offset = m.groups()
                joined = " ".join(attrs)
                serialized = not any(x in mods for x in ("static", "readonly")) and "NonSerialized" not in joined and (
                    access == "public" or "SerializeField" in joined or "SerializeReference" in joined)
                if t.kind == "enum" and fieldname == "value__": t.enum_underlying = compact_type(ty)
                else: t.fields.append(Field(fieldname, compact_type(ty), access, serialized, "SerializeReference" in joined, offset, d["body_line"]+i))
                attrs = []
            elif line.strip() and not line.strip().startswith("//"): attrs = []
        self.cache[name] = t
        return t

    def resolve(self, token, owner, bindings=None, current=None):
        token = compact_type(token)
        bindings = bindings or {}
        if token in bindings: return bindings[token]
        if token.endswith("[]"): return self.resolve(token[:-2], owner, bindings, current) + "[]"
        outer, args = generic(token)
        if args:
            if outer in ("List", "System.Collections.Generic.List"):
                require(len(args) == 1, "unsupported_generic", token)
                resolved = "System.Collections.Generic.List"
            elif outer in ("IEquatable", "System.IEquatable"): resolved = "System.IEquatable"
            else: resolved = self.resolve(outer, owner, bindings, current)
            return resolved + "<" + ",".join(self.resolve(x, owner, bindings, current) for x in args) + ">"
        if token in PRIMITIVES or token == "object": return token
        if token.removeprefix("System.") in ALIASES: return ALIASES[token.removeprefix("System.")]
        if token in owner.parameters: return token
        def exists(n): return self.has(n) or (current is not None and n in current.types)
        if exists(token): return token
        scope = owner.name
        # Nested owners first, then enclosing namespaces, including outermost Gallop.
        while scope:
            candidate = scope + "." + token
            if exists(candidate): return candidate
            scope = scope.rpartition(".")[0]
        candidates = {u + "." + token for u in owner.static_usings + owner.usings if exists(u + "." + token)}
        if not candidates and token in UNITY_IMPORTS and self.has(UNITY_IMPORTS[token]): candidates.add(UNITY_IMPORTS[token])
        require(len(candidates) == 1, "unresolved_type_identity", f"{owner.name}: {token}; candidates={sorted(candidates)}")
        return next(iter(candidates))

    def serial_fields(self, concrete, seen=()):
        name, args = generic(concrete)
        require(name not in seen, "inheritance_cycle", concrete)
        t = self.get(name)
        require(len(args) == len(t.parameters), "generic_arity", concrete)
        bindings = dict(zip(t.parameters, args))
        result = []
        for base in t.bases:
            resolved = self.resolve(base, t, bindings)
            bname, _ = generic(resolved)
            if bname in ("object", "System.Object", "System.ValueType") or bname in UNITY_OBJECTS: continue
            if bname.startswith("System.I"): continue
            if self.get(bname).kind != "interface": result += self.serial_fields(resolved, (*seen, name))
        for f in t.fields:
            if f.serialized: result.append((t, f, self.resolve(f.type, t, bindings)))
        names = [f.name for _, f, _ in result]
        require(len(names) == len(set(names)), "native_field_hiding", concrete)
        return result

def strip_csharp(text):
    # Preserve offsets/newlines without interpreting authored literals.
    chars, i = list(text), 0
    while i < len(text):
        start = i
        if text.startswith("//", i):
            end = text.find(chr(10), i)
            i = len(text) if end < 0 else end
        elif text.startswith("/*", i):
            end = text.find("*/", i + 2)
            require(end >= 0, "unterminated_comment", str(i))
            i = end + 2
        elif text[i] in (chr(34), chr(39)):
            quote, verbatim = text[i], i > 0 and text[i-1] == "@"
            i += 1
            while i < len(text):
                if not verbatim and text[i] == chr(92): i += 2; continue
                if text[i] == quote:
                    if verbatim and i + 1 < len(text) and text[i+1] == quote: i += 2; continue
                    i += 1; break
                i += 1
        else:
            i += 1; continue
        for n in range(start, min(i, len(text))):
            if text[n] != chr(10): chars[n] = " "
    return "".join(chars)

def braces(text):
    stack, pairs = [], {}
    for i, c in enumerate(text):
        if c == "{": stack.append(i)
        elif c == "}":
            require(bool(stack), "csharp_unbalanced_brace", str(i))
            pairs[stack.pop()] = i
    require(not stack, "csharp_unbalanced_brace", str(stack[:3]))
    return pairs

def direct_members(clean, begin, end, pairs):
    start, i = begin + 1, begin + 1
    while i < end:
        if clean[i] == "{":
            prefix = clean[start:i].strip()
            close = pairs[i]
            if "=" not in prefix or "=>" in prefix:
                yield prefix, "block"
                start = close + 1
            i = close + 1
            continue
        if clean[i] == ";":
            yield clean[start:i].strip(), "semicolon"
            start = i + 1
        i += 1

def current_field(member):
    attributes = []
    while member.startswith("["):
        close = member.find("]")
        if close < 0: return []
        attributes.append(member[1:close]); member = member[close+1:].strip()
    if "=>" in member: return []
    before_value = member.split("=", 1)[0]
    if "(" in before_value or re.search(r"\b(?:event|delegate|return|using)\b", before_value): return []
    match = re.match(r"^((?:(?:public|private|protected|internal|static|readonly|const|volatile|new)\s+)+)(.+)$", member, re.S)
    if not match: return []
    modifiers, remainder = match.groups()
    chunks = split_top(remainder)
    first = re.match(r"^(.+?)\s+(@?\w+)\s*(?:=([\s\S]*))?$", chunks[0], re.S) if chunks else None
    if not first: return []
    ty, name, _ = first.groups()
    access = next((a for a in ("public", "private", "protected", "internal") if a in modifiers.split()), "private")
    attrs = " ".join(attributes)
    serialized = not any(x in modifiers.split() for x in ("static", "const", "readonly")) and "NonSerialized" not in attrs and (
        access == "public" or "SerializeField" in attrs or "SerializeReference" in attrs)
    result = [Field(name.lstrip("@"), compact_type(ty), access, serialized, "SerializeReference" in attrs)]
    for item in chunks[1:]:
        m = re.match(r"^(@?\w+)\s*(?:=.*)?$", item, re.S)
        require(m is not None, "unsupported_current_field", member)
        result.append(Field(m[1].lstrip("@"), compact_type(ty), access, serialized, "SerializeReference" in attrs))
    return result

def parse_current(text, path="", assembly=ASSEMBLY):
    clean = strip_csharp(text)
    pairs = braces(clean)
    namespaces = []
    for m in re.finditer(r"\bnamespace\s+([\w.]+)\s*([{;])", clean):
        begin = m.end()-1
        namespaces.append((m.start(), pairs[begin] if m[2] == "{" else len(clean), m[1]))
    usings = re.findall(r"(?m)^\s*using\s+([\w.]+)\s*;", clean)
    static_usings = re.findall(r"(?m)^\s*using\s+static\s+([\w.]+)\s*;", clean)
    declarations = []
    pat = r"\b(class|struct|enum|interface)\s+(@?\w+)(\s*<[^{};]+?>)?\s*([^{};]*?)\{"
    for m in re.finditer(pat, clean):
        start = m.end()-1
        outer = [d for d in declarations if d["begin"] < m.start() < d["end"]]
        ns = ".".join(x[2] for x in namespaces if x[0] < m.start() < x[1])
        parent_name = outer[-1]["type"].name if outer else ns
        name = (parent_name + "." if parent_name else "") + m[2].lstrip("@")
        before = clean[max(0, clean.rfind("\n", 0, m.start())):m.start()]
        suffix = m[4].split("where", 1)[0].strip()
        bases = split_top(suffix[1:]) if suffix.startswith(":") else []
        t = Type(name, m[1], bases, path=path, assembly=assembly, usings=usings,
                 static_usings=static_usings, parameters=split_top(m[3].strip()[1:-1]) if m[3] else [],
                 body_sha256=sha(text[m.start():pairs[start]+1].encode()), modifiers=before.split())
        declarations.append({"begin": start, "end": pairs[start], "type": t})
        if t.kind == "enum":
            t.enum_underlying = compact_type(bases[0]) if bases else "int"
            t.bases = []
            t.flags = "Flags" in clean[max(0, m.start()-150):m.start()]
            known, previous = {}, -1
            for item in split_top(clean[start+1:pairs[start]]):
                fields = item.split("=", 1)
                member = fields[0].strip().lstrip("@")
                require(bool(IDENTIFIER.fullmatch(member)), "unsupported_current_enum", name + "." + item)
                value = enum_integer(fields[1], known) if len(fields) == 2 else previous + 1
                known[member], previous = value, value
                t.values.append((member, value))
        else:
            for member, form in direct_members(clean, start, pairs[start], pairs):
                if not member: continue
                if "abstract" in member.split(): t.abstract_members.append(member)
                fields = current_field(member) if form == "semicolon" else []
                t.fields.extend(fields)
                if not fields and not re.search(r"\b(class|struct|enum|interface)\b", member): t.methods.append(member)
    return [d["type"] for d in declarations]

class CurrentSource:
    def __init__(self):
        self.types, self.inputs, self.buffers, self.used = {}, {}, {}, set()

    def add(self, text, path="", assembly=ASSEMBLY):
        for t in parse_current(text, path, assembly): self.types.setdefault(t.name, []).append(t)

    def get(self, name):
        rows = self.types.get(name, [])
        require(len(rows) == 1, "existing_type_collision", f"{name}: {[r.path for r in rows]}")
        self.used.add(rows[0].path)
        return rows[0]

    def serial_fields(self, concrete, native, seen=()):
        name, args = generic(concrete)
        require(name not in seen, "existing_inheritance_cycle", concrete)
        t = self.get(name)
        bindings = dict(zip(t.parameters, args))
        result = []
        for base in t.bases:
            resolved = native.resolve(base, t, bindings, self)
            bname, _ = generic(resolved)
            if bname in self.types and self.get(bname).kind != "interface": result += self.serial_fields(resolved, native, (*seen, name))
        for f in t.fields:
            if f.serialized: result.append((t, f, native.resolve(f.type, t, bindings, self)))
        return result

    @classmethod
    def from_project(cls, project, exclude=()):
        self = cls()
        root = Path(project).resolve()
        skipped = {Path(x).resolve() for x in exclude}
        for path in sorted((root/"Assets/Scripts").rglob("*.cs")):
            if path.resolve() in skipped: continue
            raw, identity = read_bytes(path)
            text = raw.decode("utf-8-sig", errors="replace")
            if not re.search(r"\bnamespace\s+(?:Gallop(?:\.|\s)|AnimateToUnity(?:\.|\s))", text): continue
            self.add(text, path.relative_to(root).as_posix(), assembly_for(path, root))
            self.inputs[path.relative_to(root).as_posix()] = identity
            self.buffers[path.relative_to(root).as_posix()] = raw
        return self

def assembly_for(path, project):
    path, root = Path(path).resolve(), Path(project).resolve()
    for folder in path.parents:
        require(folder.is_relative_to(root), "assembly_not_found", str(path))
        files, refs = sorted(folder.glob("*.asmdef")), sorted(folder.glob("*.asmref"))
        require(len(files) + len(refs) <= 1, "ambiguous_assembly", str(folder))
        if files:
            value, _ = read_json(files[0]); return value["name"]
        if refs:
            ref = read_json(refs[0])[0]["reference"]
            if not ref.startswith("GUID:"): return ref
            matches = []
            for candidate in (root/"Assets").rglob("*.asmdef.meta"):
                if "guid: " + ref[5:] in candidate.read_text(encoding="utf-8"):
                    matches.append(read_json(candidate.with_suffix(""))[0]["name"])
            require(len(matches) == 1, "assembly_reference_unresolved", ref)
            return matches[0]
        if folder == root: break
    raise SchemaError("assembly_not_found", str(path))

def raw_schema(node):
    names = ("m_Type", "m_Name", "m_ByteSize", "m_Index", "m_MetaFlag", "m_Version", "m_TypeFlags", "m_RefTypeHash")
    return {**{name: getattr(node, name, None) for name in names}, "children": [raw_schema(c) for c in node.m_Children]}

def raw_body(node):
    # Omit placement name/index, but retain widths, flags, versions and child order.
    return {k: ([{**raw_body(c), "m_Name": c["m_Name"]} for c in v] if k == "children" else v)
            for k, v in node.items() if k not in ("m_Index", "m_Name")}

def load_census(census, catalog, native_identity, expected_bundles):
    import UnityPy
    from UnityPy.helpers.TypeTreeNode import TypeTreeNode
    census, catalog = Path(census).resolve(), Path(catalog).resolve()
    manifest, mid = read_json(census/"manifest.json")
    cm, cmid = read_json(catalog/"manifest.json")
    require(manifest.get("status") == "complete_offline_phase", "incomplete_census", str(census))
    require(manifest.get("source_id") == cm.get("source_id"), "catalog_identity_mismatch", str(catalog))
    cat, catid = read_json(catalog/"catalog.json", cm["files"]["catalog.json"])
    require(cat["sources"]["dump"]["sha256"] == native_identity["sha256"], "native_source_version_mismatch", "Catalog uses a different dump; never mix versions")
    bundles = sorted(k for k in manifest["files"] if k.endswith("/source.bundle"))
    require(len(bundles) == expected_bundles, "incomplete_census", f"expected {expected_bundles}, found {len(bundles)}")
    inputs, roots, objects, scripts_seen = {}, {}, [], Counter()
    for relative in bundles:
        path = safe_child(census, relative)
        data, identity = read_bytes(path, manifest["files"][relative])
        inputs[relative] = identity
        env = UnityPy.load(data)  # Bytes only: no filesystem dependency auto-loading.
        scripts = {}
        for obj in env.objects:
            if obj.type.name == "MonoScript": scripts[obj.assets_file.name, obj.path_id] = obj.read_typetree()
        worksheet_count = 0
        for obj in sorted(env.objects, key=lambda o: (o.assets_file.name, o.path_id)):
            if obj.type.name != "MonoBehaviour": continue
            node = obj.serialized_type.node
            require(node is not None, "missing_raw_typetree", relative)
            indices = [i for i, child in enumerate(node.m_Children) if child.m_Name == "m_Script"]
            require(len(indices) == 1, "missing_script_pointer", relative)
            prefix = TypeTreeNode(node.m_Level, node.m_Type, node.m_Name, node.m_ByteSize, node.m_Version, node.m_Children[:indices[0]+1])
            pointer = obj.read_typetree(nodes=prefix, check_read=False)["m_Script"]
            require(pointer["m_FileID"] == 0, "external_script_identity_unresolved", relative)
            script = scripts.get((obj.assets_file.name, pointer["m_PathID"]))
            require(script is not None, "script_identity_unresolved", relative)
            script_name = script["m_Namespace"] + "." + script["m_ClassName"]
            scripts_seen[script_name] += 1
            if script_name != WORKSHEET: continue
            require(script["m_AssemblyName"].removesuffix(".dll") == ASSEMBLY, "worksheet_assembly_mismatch", script["m_AssemblyName"])
            tree = raw_schema(node)
            tree_hash = digest(tree)
            saved_relative = path.parent.relative_to(census).as_posix() + "/schema_" + tree_hash + ".json.gz"
            require(saved_relative in manifest["files"], "raw_schema_not_in_census", saved_relative)
            if saved_relative not in inputs:
                saved, saved_id = read_json(safe_child(census, saved_relative), manifest["files"][saved_relative])
                require(saved == tree, "raw_schema_changed", saved_relative)
                inputs[saved_relative] = saved_id
            roots[tree_hash] = tree
            worksheet_count += 1
            objects.append({"bundle": relative, "serialized_file": obj.assets_file.name, "path_id": obj.path_id,
                            "schema_sha256": tree_hash, "script": {"class": script["m_ClassName"], "namespace": script["m_Namespace"], "assembly": script["m_AssemblyName"]}})
        inputs[relative]["worksheet_objects"] = worksheet_count
    require(bool(roots), "no_native_worksheets", str(census))
    evidence = {"source_id": manifest["source_id"], "census_manifest": mid, "catalog_manifest": cmid,
                "catalog": catid, "parser": {"UnityPy": UnityPy.__version__}, "inputs": inputs,
                "bundle_count": len(bundles), "worksheet_objects": objects, "worksheet_schema_count": len(roots),
                "script_counts": dict(sorted(scripts_seen.items())), "worksheet_schema_files": sum("/schema_" in k for k in inputs)}
    return roots, evidence

def array_element(node):
    children = node["children"]
    if len(children) != 1 or children[0]["m_Type"] != "Array": return None
    array = children[0]["children"]
    require(len(array) == 2 and array[0]["m_Name"] == "size" and array[0]["m_Type"] == "int" and array[1]["m_Name"] == "data", "malformed_serialized_array", node["m_Name"])
    return array[1]

def excluded(name, enum_owners=()):
    short = name.removeprefix(NS + ".")
    return short.startswith(EXCLUDED_PREFIXES) or "BgColor2" in short or name in enum_owners

class Importer:
    def __init__(self, native, current):
        self.native, self.current = native, current
        self.enum_exclusions = {n for n, rows in current.types.items() if any(t.kind == "enum" and t.path.endswith("/LiveTimelineDefine.cs") for t in rows)}
        self.shapes = defaultdict(dict)
        self.own_fields = defaultdict(dict)
        self.dependencies = defaultdict(set)
        self.raw_errors = {}
        self.raw_mapped, self.audits = set(), {}
        self.pointer_checks, self.managed_reference_errors = {}, []

    def map_node(self, node, concrete, path):
        raw = node["m_Type"]
        if node.get("m_RefTypeHash") not in (0, None) or raw in ("ManagedReferencesRegistry", "managedReference", "ReferencedObject"):
            self.managed_reference_errors.append(path)
            raise SchemaError("managed_reference_requires_explicit_schema", path + " " + raw)
        if concrete in PRIMITIVES:
            require(raw in PRIMITIVES[concrete], "raw_native_type_collision", f"{path}: {raw} != {concrete}"); return
        if concrete in UNITY_VALUES:
            require(raw in UNITY_VALUES[concrete], "raw_native_type_collision", f"{path}: {raw} != {concrete}"); return
        name, args = generic(concrete)
        if concrete.endswith("[]") or name == "System.Collections.Generic.List":
            inner = concrete[:-2] if concrete.endswith("[]") else args[0]
            element = array_element(node)
            require(element is not None, "array_list_shape_collision", f"{path}: {concrete} / {raw}")
            self.map_node(element, inner, path + "[]"); return
        if raw.startswith("PPtr<"):
            target = raw[5:-1].removeprefix("$")
            require(target == name.rsplit(".", 1)[-1], "typed_pptr_collision", f"{path}: {raw} != {name}")
            require(name in UNITY_OBJECTS or name in self.current.types, "unresolved_typed_pptr", f"{path}: exact {name} required; Object/int fallback forbidden")
            if name not in UNITY_OBJECTS:
                t = self.current.get(name)
                require(t.assembly == self.native.get(name).assembly, "pptr_assembly_collision", name)
                seen, frontier, is_object = set(), [name], False
                while frontier:
                    item = frontier.pop()
                    if item in seen: continue
                    seen.add(item)
                    if item in UNITY_OBJECTS: is_object = True; continue
                    if item in self.current.types:
                        ct = self.current.get(item)
                        frontier += [self.native.resolve(b, ct, current=self.current) for b in ct.bases]
                require(is_object, "typed_pptr_not_unity_object", path + ": " + name)
            self.pointer_checks[path] = {"raw": raw, "managed_type": name, "status": "exact_type_available"}; return
        t = self.native.get(name)
        if t.kind == "enum":
            require(raw in PRIMITIVES.get(t.enum_underlying, set()), "enum_storage_collision", path)
            self.raw_mapped.add(name); return
        require(name.startswith(NS + "."), "external_inline_type_requires_owner", path + ": " + name)
        require(raw == name.rsplit(".", 1)[-1], "raw_native_type_collision", f"{path}: {raw} != {name}")
        self.raw_mapped.add(name)
        if concrete in self.raw_errors: raise self.raw_errors[concrete]
        shape_hash = digest(raw_body(node))
        if shape_hash in self.shapes[concrete]: return
        self.shapes[concrete][shape_hash] = node
        try:
            serial = self.native.serial_fields(concrete)
            native_fields = {f.name: (owner, f, ty) for owner, f, ty in serial}
            order = [f.name for _, f, _ in serial]
            observed = []
            for child in node["children"]:
                fieldname = child["m_Name"]
                if child["m_Type"] == "ManagedReferencesRegistry": self.map_node(child, "object", path + "." + fieldname)
                require(fieldname in native_fields, "legacy_raw_field_collision", f"{path}.{fieldname} not serialized in named native source")
                owner, f, ty = native_fields[fieldname]
                require(not f.reference, "managed_reference_requires_explicit_schema", path + "." + fieldname)
                observed.append(fieldname)
                self.own_fields[owner.name][fieldname] = (f, ty)
                # Concrete bindings keep Holder<int> independent of Holder<BadEnum>.
                self.dependencies[concrete].add(ty)
                self.map_node(child, ty, path + "." + fieldname)
            require(observed == [f for f in order if f in observed], "legacy_raw_field_order_collision", path)
        except SchemaError as error:
            # shapes also terminates recursion; a partial/failed map is never a
            # validated cache hit for another root, or another schema variant.
            self.raw_errors[concrete] = error
            raise

    def audit_existing(self, concrete):
        if concrete in self.audits: return self.audits[concrete]
        name, _ = generic(concrete)
        if name not in self.current.types: return []
        collisions = []
        nt, ct = self.native.get(name), self.current.get(name)
        if nt.kind != ct.kind or nt.assembly != ct.assembly:
            collisions.append({"code": "existing_type_identity_collision", "native": nt.kind+","+nt.assembly, "existing": ct.kind+","+ct.assembly})
        if nt.kind == "enum":
            new, old = dict(nt.values), dict(ct.values)
            for k, v in old.items():
                if k not in new or new[k] != v: collisions.append({"code": "legacy_enum_value_collision", "field": k, "existing": v, "native": new.get(k)})
            if nt.enum_underlying != ct.enum_underlying: collisions.append({"code": "legacy_enum_storage_collision", "existing": ct.enum_underlying, "native": nt.enum_underlying})
            for k in new.keys() - old.keys(): collisions.append({"code": "missing_native_enum_member", "field": k, "native": new[k]})
        else:
            expected = {f.name: ty for _, f, ty in self.native.serial_fields(concrete)}
            existing = {f.name: ty for _, f, ty in self.current.serial_fields(concrete, self.native)}
            for k, ty in existing.items():
                if k not in expected or ty != expected[k]: collisions.append({"code": "legacy_extra_serialized_field" if k not in expected else "legacy_field_type_collision", "field": k, "existing": ty, "native": expected.get(k)})
            observed = {c["m_Name"] for shape in self.shapes.get(concrete, {}).values() for c in shape["children"]}
            # Raw observations belong to the native DECLARING owner. A field
            # seen only through a derived shape can cross a flattened-away
            # ancestor before reaching this existing carrier boundary.
            observed.update(f.name for owner, f, _ in self.native.serial_fields(concrete)
                            if f.name in self.own_fields.get(owner.name, {}))
            for k in observed - existing.keys(): collisions.append({"code": "existing_missing_raw_field", "field": k, "native": expected.get(k)})
        self.audits[concrete] = sorted(collisions, key=canonical)
        return self.audits[concrete]

    def closure(self, concrete, collected, visited=None):
        visited = visited or set()
        name, args = generic(concrete)
        if concrete.endswith("[]"): return self.closure(concrete[:-2], collected, visited)
        if name == "System.Collections.Generic.List": return self.closure(args[0], collected, visited)
        if name in PRIMITIVES or name in UNITY_VALUES or name in UNITY_OBJECTS: return
        if concrete in visited: return
        visited.add(concrete)
        if concrete in self.raw_errors: raise self.raw_errors[concrete]
        if name.startswith("UnityEngine."):
            require(self.native.get(name).assembly.startswith("UnityEngine"), "engine_assembly_collision", name); return
        t = self.native.get(name)
        if excluded(name, self.enum_exclusions): require(name in self.current.types, "excluded_owner_dependency", name)
        if name in self.current.types:
            issues = self.audit_existing(concrete)
            blocking = [x for x in issues if x["code"] not in INFORMATIONAL_AUDITS]
            require(not blocking, "legacy_schema_dependency", name + ": " + canonical(blocking))
            ct = self.current.get(name)
            require(not ct.abstract_members, "existing_abstract_member_dependency", name)
            # Matching field type names do not prove their enum/carrier schemas
            # compatible. Audit raw-reachable dependencies transitively, without
            # turning existing fields into a request to generate missing owners.
            for arg in args: self.closure(arg, collected, visited)
            dependencies = set(self.dependencies.get(concrete, ()))
            if t.kind != "enum":
                # Use each inherited field's declaring owner, as in the audit,
                # but resolve its dependency in this carrier's concrete binding.
                dependencies.update(ty for owner, f, ty in self.native.serial_fields(concrete)
                                    if f.name in self.own_fields.get(owner.name, {}))
                # Serialization may flatten native inheritance into the current
                # carrier. Its native-only ancestors are not C# dependencies;
                # audit_existing already compares the inherited field contract.
                bindings = dict(zip(ct.parameters, args))
                for base in ct.bases:
                    resolved = self.native.resolve(base, ct, bindings, self.current)
                    bname, _ = generic(resolved)
                    # Match serial_fields: implemented interfaces and the CLR/
                    # Unity roots are not serialized carrier dependencies.
                    if bname in ("object", "System.Object", "System.ValueType") or bname in UNITY_OBJECTS or bname.startswith("System.I"): continue
                    if self.native.get(bname).kind != "interface": dependencies.add(resolved)
            for dependency in sorted(dependencies):
                required = set()
                self.closure(dependency, required, visited)
                require(not required, "existing_dependency_requires_owner", name + ": " + canonical(sorted(required)))
            return
        require(not excluded(name, self.enum_exclusions), "excluded_owner_dependency", name)
        require(name.startswith(NS + ".") and t.assembly == ASSEMBLY, "external_type_requires_owner", name)
        require(t.kind in ("class", "struct", "enum"), "behavioral_type_not_carrier", name)
        outer = name.rsplit(".", 1)[0]
        if outer != NS:
            require(outer not in self.current.types, "missing_nested_type_existing_owner", name)
            require(self.native.has(outer), "unknown_nested_owner", name)
            self.closure(outer, collected, visited)
        bindings = dict(zip(t.parameters, args))
        for base in t.bases:
            resolved = self.native.resolve(base, t, bindings)
            bname, _ = generic(resolved)
            require(not bname.startswith("System.I") and (not self.native.has(bname) or self.native.get(bname).kind != "interface"), "interface_requires_behavior", name + ": " + resolved)
            self.closure(resolved, collected, visited)
        if t.kind != "enum":
            for f, ty in self.own_fields.get(name, {}).values(): self.closure(ty, collected, visited)
        collected.add(name)

    def run(self, schemas):
        root = self.native.get(WORKSHEET)
        available = {f.name: (f, self.native.resolve(f.type, root)) for f in root.fields if f.serialized}
        existing = {f.name: self.native.resolve(f.type, self.current.get(WORKSHEET), current=self.current) for f in self.current.get(WORKSHEET).fields if f.serialized}
        rows, collected = {}, set()
        engine_header = {"m_GameObject", "m_Enabled", "m_Script", "m_Name"}
        for schema_hash, schema in sorted(schemas.items()):
            for node in schema["children"]:
                name = node["m_Name"]
                if name in engine_header: continue
                require(name in available, "legacy_worksheet_field_collision", name)
                f, ty = available[name]
                row = rows.setdefault(name, {"name": name, "type": ty, "declaration": "[SerializeField] public " + cs_type(ty) + " " + csharp_name(name) + ";", "native_line": f.line, "native_offset": f.offset, "schema_sha256": [], "already_declared": name in existing, "errors": []})
                row["schema_sha256"].append(schema_hash)
                base_type = ty.removesuffix("[]")
                if generic(base_type)[0] == "System.Collections.Generic.List": base_type = generic(base_type)[1][0]
                if excluded(base_type, self.enum_exclusions): row["status"] = "excluded_other_owner"; continue
                try:
                    if name in existing: require(existing[name] == ty, "legacy_worksheet_field_type_collision", f"{name}: {existing[name]} != {ty}")
                    self.map_node(node, ty, WORKSHEET + "." + name)
                except SchemaError as error: row["errors"].append({"code": error.code, "detail": error.detail})
        # Finish all raw maps before checking shared bases and dependencies.
        for name, row in sorted(rows.items()):
            if row.get("status") == "excluded_other_owner": continue
            if row["errors"]:
                row["status"] = "existing_schema_error" if row["already_declared"] else "blocked"; continue
            try:
                own = set()
                self.closure(row["type"], own)
                # Existing worksheet declarations are not requests to create
                # missing owners; otherwise own would be silently discarded.
                require(not row["already_declared"] or not own, "existing_dependency_requires_owner",
                        WORKSHEET + "." + name + ": " + canonical(sorted(own)))
                row["new_types"] = sorted(own)
                row["status"] = "existing" if row["already_declared"] else "ready_schema_only"
                if not row["already_declared"]: collected.update(own)
            except SchemaError as error:
                row["errors"].append({"code": error.code, "detail": error.detail})
                row["status"] = "existing_schema_error" if row["already_declared"] else "blocked"
        for concrete in sorted(self.shapes.keys() | self.raw_mapped):
            name, args = generic(concrete)
            if name in self.current.types and (args or not self.native.get(name).parameters):
                try: self.audit_existing(concrete)
                except SchemaError as error: self.audits[concrete] = [{"code": error.code, "detail": error.detail}]
        return sorted(collected), [rows[k] for k in sorted(rows)]

    def specs(self, names):
        result = {}
        for name in names:
            t = self.native.get(name)
            fields = [(f, self.own_fields[name][f.name][1]) for f in t.fields if f.name in self.own_fields[name]]
            result[name] = {"native": t, "fields": fields, "bases": [self.native.resolve(b, t) for b in t.bases]}
        return result

def emit(specs, native):
    lines = ["// <auto-generated>", "// DATA CARRIERS ONLY. No native methods, evaluators, or runtime implementation.",
             "// Source: artifacts/dump.cs + hash-verified all-catalog bundle raw typetrees.",
             "// Generator: tools/fidelity/generate_live_schema.py (Python -I).",
             "// Native file SHA-256: " + native.identity["sha256"],
             "// Gallop.Live.Cutt source/body SHA-256: " + native.scope_hash,
             "// Assembly identity: umamusume (existing Assets/Scripts/umamusume.asmdef).",
             "// Existing carriers/worksheet/LiveTimelineDefine are deliberately NOT modified.",
             "// </auto-generated>", "", "namespace " + NS, "{"]
    children = defaultdict(list)
    for name in sorted(specs): children[name.rsplit(".", 1)[0]].append(name)
    def render(name, indent):
        spec = specs[name]; t = spec["native"]; pad = "    " * indent
        lines.extend([pad + "// TypeDefIndex " + str(t.type_def_index) + "; dump.cs:" + str(t.line), pad + "// Native body SHA-256: " + t.body_sha256, pad + "// Native field-schema SHA-256: " + digest(t.schema())])
        if t.kind != "enum": lines.append(pad + "[System.Serializable]")
        elif t.flags: lines.append(pad + "[System.Flags]")
        decl = "public " + ("abstract " if "abstract" in t.modifiers else "") + t.kind + " " + csharp_name(name.rsplit(".", 1)[-1])
        if t.kind == "enum": decl += " : " + t.enum_underlying
        elif spec["bases"]: decl += " : " + ", ".join(cs_type(b) for b in spec["bases"])
        lines.extend([pad + decl, pad + "{"])
        if t.kind == "enum":
            for member, value in t.values:
                suffix = "UL" if t.enum_underlying == "ulong" else "L" if t.enum_underlying == "long" else "U" if t.enum_underlying == "uint" else ""
                lines.append(pad + "    " + csharp_name(member) + " = " + str(value) + suffix + ",")
        else:
            for f, ty in spec["fields"]:
                if f.access != "public": lines.append(pad + "    [UnityEngine.SerializeField]")
                lines.append(pad + "    " + f.access + " " + cs_type(ty) + " " + csharp_name(f.name) + "; // native " + str(f.offset))
        for nested in children.get(name, []): lines.append(""); render(nested, indent+1)
        lines.extend([pad + "}", ""])
    for name in children[NS]: render(name, 1)
    lines.extend(["}", ""])
    return "\n".join(lines)

def verify_generated(text, specs, native, current):
    parsed = parse_current(text)
    require({t.name for t in parsed} == set(specs) and len(parsed) == len(specs), "generated_type_set_collision", "declarations differ")
    for t in parsed:
        expected = specs[t.name]; nt = expected["native"]
        require(t.name not in current.types, "generated_existing_type_collision", t.name)
        require(t.kind == nt.kind and not t.methods and not t.abstract_members, "generated_behavior_or_kind", t.name)
        if t.kind == "enum":
            require(t.values == nt.values and t.enum_underlying == nt.enum_underlying, "generated_enum_collision", t.name)
        else:
            fields = [(f.name, compact_type(f.type), f.access, f.serialized) for f in t.fields]
            wanted = [(f.name, ty, f.access, True) for f, ty in expected["fields"]]
            require(fields == wanted, "generated_field_collision", t.name + ": " + canonical(fields))
            require([compact_type(b) for b in t.bases] == expected["bases"], "generated_base_collision", t.name)

def write_new(path, data):
    with Path(path).open("xb") as stream: stream.write(data)

def install_new(project, target, data):
    project, target = Path(project).resolve(), Path(target).resolve()
    expected = project/"Assets/Scripts/umamusume/Gallop/Live/Cutt/Serialization"
    require(target.parent == expected and target.name == OUTPUT, "output_scope_violation", str(target))
    require(not target.exists() and not target.with_suffix(target.suffix + ".meta").exists(), "output_exists", str(target))
    require(assembly_for(target, project) == ASSEMBLY, "output_assembly_mismatch", str(target))
    if not expected.exists(): expected.mkdir()
    folder_meta = expected.with_suffix(".meta")
    def guid(path): return uuid.uuid5(uuid.NAMESPACE_URL, "umaviewer/native-live-schema/" + path.relative_to(project).as_posix()).hex
    if not folder_meta.exists():
        write_new(folder_meta, ("fileFormatVersion: 2\nguid: " + guid(expected) + "\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n").encode())
    write_new(target.with_suffix(target.suffix + ".meta"), ("fileFormatVersion: 2\nguid: " + guid(target) + "\nMonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n").encode())
    write_new(target, data)

def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("dump", "catalog", "census", "project", "out"): parser.add_argument("--"+name, required=True, type=Path)
    parser.add_argument("--expected-bundles", required=True, type=int)
    parser.add_argument("--allow-blocked", action="store_true")
    parser.add_argument("--emit", type=Path)
    args = parser.parse_args(argv)
    require(sys.flags.isolated, "isolated_python_required", "Run python -I with paths as arguments")
    require(not args.out.exists() and args.out.parent.is_dir(), "output_exists", "--out must be a NEW directory")
    require(not args.out.resolve().is_relative_to((args.project/"Assets").resolve()), "evidence_in_assets", str(args.out))
    if args.emit: require(not args.emit.exists(), "output_exists", str(args.emit))
    native_bytes, native_identity = read_bytes(args.dump)
    native = NativeSource(native_bytes.decode("utf-8-sig"), native_identity)
    current = CurrentSource.from_project(args.project)
    schemas, evidence = load_census(args.census, args.catalog, native_identity, args.expected_bundles)
    importer = Importer(native, current)
    names, rows = importer.run(schemas)
    specs = importer.specs(names)
    output = emit(specs, native)
    verify_generated(output, specs, native, current)
    blocked = [r for r in rows if r.get("errors") or r.get("status") not in ACCEPTED_ROOT_STATUSES]
    ready = [r for r in rows if r["status"] == "ready_schema_only"]
    type_reports = {}
    for name in sorted(importer.raw_mapped | set(names)):
        t = native.get(name)
        type_reports[name] = {"assembly": t.assembly, "type_def_index": t.type_def_index, "native_line": t.line,
            "native_body_sha256": t.body_sha256, "native_schema_sha256": digest(t.schema()), "native_schema": t.schema(), "emitted": name in specs,
            "raw_shape_sha256": sorted({h for concrete, shapes in importer.shapes.items() if generic(concrete)[0] == name for h in shapes})}
    report = {"format": FORMAT, "status": "schema_import_only", "runtime": {"implemented": False, "evaluated": False, "engine_verified": False,
        "reason": "Data carriers only. Worksheet integration and complete runtime vertical slice still required."},
        "source": {"native_file": native_identity, "native_scope_body_sha256": native.scope_hash, "census": evidence,
                   "current_sources": current.inputs, "generator_sha256": sha(Path(__file__).read_bytes())},
        "ownership_exclusions": list(EXCLUDED_PREFIXES) + ["*BgColor2*", "all enums declared in LiveTimelineDefine.cs"],
        "generated_types": names, "generated_file": OUTPUT, "generated_sha256": sha(output.encode()), "worksheet_fields": rows,
        "types": type_reports, "legacy_collisions": importer.audits, "typed_pptr_checks": importer.pointer_checks,
        "managed_reference_errors": sorted(importer.managed_reference_errors),
        "counts": {"generated_types": len(names), "ready_new_worksheet_fields": len(ready), "worksheet_field_status": dict(sorted(Counter(r["status"] for r in rows).items()))},
        "verification": {"raw_bundle_hashes": True, "saved_raw_typetrees_equal_fresh_bundle_trees": True, "generated_declarations_match_spec": True, "compiled": False}}
    report["source"]["current_sources"] = {p: current.inputs[p] for p in sorted(current.used) if p}
    for relative in sorted(current.used):
        if relative: read_bytes(args.project/relative, current.inputs[relative])
    read_bytes(args.dump, native_identity)
    args.out.mkdir()
    for relative in sorted(current.used):
        if not relative: continue
        target = args.out/"current_sources"/relative
        target.parent.mkdir(parents=True, exist_ok=True)
        write_new(target, current.buffers[relative])
    write_new(args.out/"schema-import.json", (json.dumps(report, indent=2, sort_keys=True) + "\n").encode())
    for h, tree in sorted(schemas.items()): write_new(args.out/("raw_worksheet_"+h+".json.gz"), gzip.compress(canonical(tree).encode(), mtime=0))
    if blocked and not args.allow_blocked:
        print(canonical({"status": "blocked_no_csharp_emitted", "blocked": len(blocked), "report": str((args.out/"schema-import.json").resolve())})); return 2
    write_new(args.out/OUTPUT, output.encode())
    snippet = "// SCHEMA ONLY. Add to existing LiveTimelineWorkSheet; no runtime support implied.\n" + "\n".join(r["declaration"] for r in ready) + "\n"
    write_new(args.out/"worksheet-fields.cs.txt", snippet.encode())
    if args.emit: install_new(args.project, args.emit, output.encode())
    print(canonical({"status": "schema_import_only", "generated_types": len(names), "ready_worksheet_fields": len(ready), "blocked_worksheet_fields": len(blocked), "report": str((args.out/"schema-import.json").resolve())}))
    return 0

if __name__ == "__main__":
    try: raise SystemExit(main())
    except SchemaError as error:
        print(canonical({"status": "error", "code": error.code, "detail": error.detail}), file=sys.stderr)
        raise SystemExit(2)
