# Offline ZZZ portraits. Only --batch publishes icons; --self-check uses two cached imports.
import argparse
import ctypes
import hashlib
import json
import os
from pathlib import Path
import struct
import subprocess
import sys
import tempfile
import time

os.environ.update(OPENBLAS_NUM_THREADS='1', OMP_NUM_THREADS='1', NUMBA_NUM_THREADS='1')
from numba import njit

ROOT = Path(__file__).resolve().parents[2]
LOCAL = ROOT / "tools/model_import/.local"
CATALOG = LOCAL / "ZZZ/zzz.json"
READER = LOCAL / "readers/StarRail"
LIVE = ROOT.parent / "LiveCache"
CACHE = LIVE / "models/ZZZ"
CHECK = ("Avatar_Female_Size02_Alice_Model", "Avatar_Female_Size01_AriaIdol_Model")
SIZE = 128 * 128 * 4
GIB = 1024**3


@njit
def draw(rgba, depth, xyz, uv, triangles, tex):
    h, w = depth.shape
    th, tw = tex.shape[:2]
    for a, b, c in triangles:
        x0, y0, z0 = xyz[a]
        x1, y1, z1 = xyz[b]
        x2, y2, z2 = xyz[c]
        det = (x1-x0)*(y2-y0) - (x2-x0)*(y1-y0)
        if abs(det) < 1e-10:
            continue
        for y in range(max(0, int(min(y0,y1,y2))), min(h, int(max(y0,y1,y2))+1)):
            for x in range(max(0, int(min(x0,x1,x2))), min(w, int(max(x0,x1,x2))+1)):
                u = ((x-x0)*(y2-y0) - (x2-x0)*(y-y0)) / det
                v = ((x1-x0)*(y-y0) - (x-x0)*(y1-y0)) / det
                t = 1-u-v
                if min(t,u,v) < 0:
                    continue
                z = t*z0 + u*z1 + v*z2
                if z <= depth[y,x]:
                    continue
                i = int((t*uv[a,0] + u*uv[b,0] + v*uv[c,0]) % 1 * tw) % tw
                j = th-1 - int((t*uv[a,1] + u*uv[b,1] + v*uv[c,1]) % 1 * th) % th
                if tex[j,i,3]:
                    depth[y,x] = z
                    for k in range(4):
                        rgba[y,x,k] = tex[j,i,k]


def skin_matrices(bones):
    import numpy as np
    world, feet = [], {}
    for bone in bones:
        x, y, z, w = bone["localRotation"]
        m = np.eye(4)
        m[:3,:3] = np.array([[1-2*(y*y+z*z), 2*(x*y-w*z), 2*(x*z+w*y)],
                             [2*(x*y+w*z), 1-2*(x*x+z*z), 2*(y*z-w*x)],
                             [2*(x*z-w*y), 2*(y*z+w*x), 1-2*(x*x+y*y)]]) * bone["localScale"]
        m[:3,3] = bone["localPosition"]
        parent = bone["parentIndex"]
        world.append(m if parent == -1 else world[parent] @ m)
        feet[bone["name"]] = world[-1][[0,2],3]
    forward = sum(feet[p+"Toe0"] - feet[p+"Foot"] for p in ("Bip001 L ", "Bip001 R ")
                  if p+"Toe0" in feet and p+"Foot" in feet)
    length = np.linalg.norm(forward)
    # Match ExternalModelLibrary.Map: retain the authored yaw if no toe direction exists.
    s, c = forward / length if length > 1e-7 else (0,1)
    yaw = np.array([[c,0,-s,0], [0,1,0,0], [s,0,c,0]])
    posed = yaw @ np.array(world)
    return posed @ np.array([b["bindPose"] for b in bones]).reshape(-1,4,4), {b['name']:m[:,3] for b,m in zip(bones,posed)}


def mesh(path, skin):
    import numpy as np
    data = path.read_bytes()
    magic, version, n, count, channels, flags, _, _ = struct.unpack_from("<4s7I", data)
    if magic != b"GMDL" or version != 1 or not (n and count and channels and flags & 8):
        raise ValueError("invalid skinned mesh")
    pos = np.frombuffer(data, "<f4", 3*n, 32).reshape(n,3)
    offset = 32 + n*(12 + 12*bool(flags&1) + 16*bool(flags&2))
    uv = np.frombuffer(data, "<f4", 2*n, offset).reshape(n,2)
    offset += n*(8*channels + 4*bool(flags&4))
    ids = np.frombuffer(data, "<u2", 4*n, offset).reshape(n,4)
    weights = np.frombuffer(data, "<f4", 4*n, offset+8*n).reshape(n,4)
    indices = np.frombuffer(data, "<u4", count, offset+24*n)
    xyz = np.einsum("ni,nijk,nk->nj", weights, skin[ids], np.c_[pos,np.ones(n)])
    if indices.max() >= n or not np.isfinite(xyz).all() or not np.isfinite(uv).all():
        raise ValueError("invalid vertex data")
    return xyz, uv, indices


def render(folder, entry):
    import numpy as np
    from PIL import Image

    def asset(name):
        path = (folder / name).resolve(strict=True)
        if not path.is_relative_to(folder):
            raise ValueError("unexpected asset path")
        return path

    model = json.loads(asset("model.json").read_bytes())
    if model["id"] != entry or model["formatVersion"] != 1:
        raise ValueError("wrong model")
    skin, joints = skin_matrices(json.loads(asset("skeleton.json").read_bytes())["bones"])
    materials = {m["index"]: m for m in json.loads(asset("materials.json").read_bytes())}
    meshes = [(m, *mesh(asset(m["binFile"]), skin)) for m in model["meshes"] if m['hasSkin'] and m['uvChannels']]
    face = next((p for m,p,_,_ in meshes if m["name"].lower().endswith("_face")), None)
    if face is None:
        # Some models have an integrated face or a helmet. Frame the head against the shoulders.
        center = joints['Bip001 Head'][:2].copy()
        width = np.linalg.norm(joints['Bip001 R UpperArm'] - joints['Bip001 L UpperArm']) * 1.5
        center[1] += width / 6
    else:
        center = (face.max(0) + face.min(0))[:2] / 2
        width = 2 * np.ptp(face[:,:2], axis=0).max()
    if width <= 0:
        raise ValueError("empty face")
    rgba = np.zeros((256,256,4), np.uint8)
    depth = np.full((256,256), -np.inf)
    for item, xyz, uv, indices in meshes:
        # Increasing Y goes directly into bottom-up output rows.
        xyz[:,:2] = (xyz[:,:2] - center) * [-256/width, 256/width] + 127.5
        for sub in item["submeshes"]:
            start, count = sub["indexOffset"], sub["indexCount"]
            if start < 0 or count < 0 or count % 3 or start+count > len(indices):
                raise ValueError("invalid submesh")
            triangles = indices[start:start+count].reshape(-1,3)
            textures = materials[sub["materialIndex"]]["textures"]
            main = textures.get("_MainTex") or next((t for t in textures.values() if t["role"] == "albedo"), None)
            if not main or xyz[:,1].max() < 0 or xyz[:,1].min() > 255:
                continue
            with Image.open(asset(main["file"])) as image:
                if image.format!='PNG' or image.width*image.height > 16777216:
                    raise ValueError('unsupported diffuse image')
                draw(rgba, depth, xyz, uv, triangles, np.asarray(image.convert("RGBA")))
    if not rgba[:,:,3].any():
        raise ValueError("empty portrait")
    return Image.fromarray(rgba).resize((128,128), Image.Resampling.BOX).tobytes()


def available():
    # MEMORYSTATUSEX: length/load, total/available physical, total/available commit.
    status = (ctypes.c_uint64 * 8)(64)
    if not ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(status)):
        raise ctypes.WinError()
    return status[2], status[4]


def worker(cmd, scratch):
    physical, commit = available()
    if physical < 2*GIB or commit < 3*GIB:
        print("Paused: waiting for 2 GiB physical and 3 GiB commit available", flush=True)
        while physical < 2*GIB or commit < 3*GIB:
            time.sleep(2)
            physical, commit = available()
    deadline = time.monotonic() + 240
    env = dict(os.environ, TEMP=str(scratch), TMP=str(scratch), DOTNET_ROOT=str(LOCAL/"dotnet"),
               DOTNET_MULTILEVEL_LOOKUP="0", DOTNET_CLI_TELEMETRY_OPTOUT="1")
    # Only the thumbnail worker: collect transient objects early and cap its managed heap at 1.5 GiB.
    env.setdefault('DOTNET_GCConserveMemory', '9')
    env.setdefault('DOTNET_GCHeapHardLimit', '60000000')  # .NET parses this value as hex.
    with tempfile.TemporaryFile(dir=scratch) as errors, subprocess.Popen(
            cmd, cwd=READER, env=env, stdout=subprocess.DEVNULL, stderr=errors) as proc:
        try:
            while proc.poll() is None:
                # Physical pressure pauses the next launch, not the active job.
                if available()[1] < 2*GIB:
                    raise MemoryError
                if time.monotonic() >= deadline:
                    raise TimeoutError
                time.sleep(.25)
        finally:
            if proc.poll() is None:
                proc.kill()
        if proc.returncode:
            # Program.cs emits only its own stage and exception class. Discard library output.
            errors.seek(max(0, errors.tell()-4096))
            for line in errors.read().splitlines():
                if line.startswith(b'Character export failed. '):
                    raise ValueError(line[:100].decode('ascii', 'replace'))
            raise ChildProcessError(proc.returncode)


def check_cache(*paths):
    for path in (LIVE, LIVE/"models", CACHE, CACHE/"portraits", *paths):
        if path.is_symlink() or path.is_junction():
            raise SystemExit("Refusing linked cache path")


def run(check, limit, start):
    entries = CHECK if check else [r["id"] for r in json.loads(CATALOG.read_bytes())["models"]]
    if not 0 < len(entries) <= 4096 or len(set(entries)) != len(entries):
        raise ValueError("unexpected catalog")
    done = skipped = failed = 0
    for entry in entries[start-1:]:
        if done + failed >= limit:
            break
        key = hashlib.sha256(entry.encode("utf-8")).hexdigest()[:24].upper()
        source = CACHE / key
        target = CACHE / "portraits" / (key + ".rgba")
        check_cache(source, target)
        if not check and ((source/"model.json").is_file() or (target.is_file() and target.stat().st_size == SIZE)):
            skipped += 1
            continue
        if not check and target.exists():
            print(entry, "invalid existing icon; left untouched", flush=True)
            failed += 1
            continue
        stage = "extract"
        try:
            with tempfile.TemporaryDirectory(dir=LIVE, prefix="zzz-portrait-") as tmp:
                scratch = Path(tmp)
                if not check:
                    game = Path(json.loads((ROOT/"Config.json").read_bytes())["external_game_datapath"]["zzz"]).resolve(strict=True)
                    source = scratch / "export"
                    worker([LOCAL/"dotnet/dotnet.exe", READER/"UmaViewer.Import.StarRail.dll",
                            "--game-dir", game, "--catalog", CATALOG, "--extract", entry, "--out", source], scratch)
                stage = "render"
                raw = scratch / "portrait.rgba"
                if available()[1] < 2*GIB:
                    raise MemoryError
                pixels = render(source, entry)
                if len(pixels) != SIZE or not any(pixels[3::4]):
                    raise ValueError("invalid icon")
                if check:
                    assert 0 in pixels[3::4] and len(set(pixels[::4])) > 32
                else:
                    stage = "publish"
                    check_cache(target)
                    target.parent.mkdir(parents=True, exist_ok=True)
                    check_cache(target)
                    raw.write_bytes(pixels)
                    raw.rename(target)
                done += 1
                print(entry, len(pixels), "bytes", flush=True)
        except MemoryError:
            if check:
                raise
            print(entry, "skipped at memory reserve", flush=True)
            failed += 1
        except (OSError, ValueError, KeyError, IndexError, struct.error) as error:
            detail = str(error) if type(error) is ValueError else type(error).__name__
            print(entry, stage, detail[:100], flush=True)
            failed += 1
    print(f"{done} rendered, {skipped} skipped, {failed} failed")
    return int(bool(failed))


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--batch", action="store_true")
    mode.add_argument("--self-check", action="store_true")
    parser.add_argument("--limit", type=int, help="maximum missing icons to attempt in this batch")
    parser.add_argument("--start", type=int, default=1, help="one-based first catalog entry")
    args = parser.parse_args()
    if args.start != 1 and (not args.batch or not 1 <= args.start <= 4096):
        parser.error("--start requires --batch and a value between 1 and 4096")
    if args.limit is not None and (not args.batch or not 1 <= args.limit <= 4096):
        parser.error("--limit requires --batch and a value between 1 and 4096")
    sys.exit(run(args.self_check, args.limit or 4096, args.start))
