import json
f = r"D:\coding-essentials\project\Il2cppDumperUmamusume\Android\decoded\MaybeUseful\extracted_1083\son1083_camera.full.json"
data = json.load(open(f, encoding="utf-8"))

# find the worksheet dict (may be nested)
def find_sheet(o):
    if isinstance(o, dict):
        keys = set(o.keys())
        if "cameraPosKeys" in keys or "blinkLightList" in keys or "postFilmKeys" in keys:
            return o
        for v in o.values():
            r = find_sheet(v)
            if r: return r
    elif isinstance(o, list):
        for v in o:
            r = find_sheet(v)
            if r: return r
    return None

sheet = find_sheet(data)
if sheet is None:
    print("no worksheet found; top-level keys:", list(data.keys())[:30] if isinstance(data, dict) else type(data))
    raise SystemExit

def count(field):
    v = sheet.get(field)
    if v is None: return "MISSING"
    if isinstance(v, list): return len(v)
    if isinstance(v, dict):
        # grouped DataList with thisList, or a group list
        if "thisList" in v: return len(v["thisList"])
        return "obj"
    return v

# every field name -> count
print("=== ALL worksheet fields (1083) with counts ===")
for k in sorted(sheet.keys()):
    v = sheet[k]
    if isinstance(v, list):
        n = len(v)
        # if a grouped list, also sum nested keys
        nested = 0
        for g in v:
            if isinstance(g, dict):
                kk = g.get("keys")
                if isinstance(kk, dict) and "thisList" in kk: nested += len(kk["thisList"])
                elif isinstance(kk, list): nested += len(kk)
        extra = f" (nested keys={nested})" if nested else ""
        print(f"  {k:42} list[{n}]{extra}")
    elif isinstance(v, dict):
        if "thisList" in v:
            print(f"  {k:42} keys[{len(v['thisList'])}]")
        else:
            print(f"  {k:42} obj")
    else:
        print(f"  {k:42} = {v}")
