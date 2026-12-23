"""Fast parallel UI + Font compiler scanning all APK bundles -> packs/ui.ldoepak."""
from __future__ import annotations

import concurrent.futures
import json
import sys
import time
import warnings
import zipfile
from pathlib import Path
from typing import Any

warnings.filterwarnings("ignore")

APK_PATH = Path("/Users/nik/Downloads/last-day-on-earth-survival-1.55.2-mod-menu-5play.apk")
PACKS_DIR = Path("/Users/nik/Desktop/AI-Projects/ldoe/packs")

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk
from unity_ui import extract_ui_trees_from_env

_ZF: zipfile.ZipFile | None = None


def _init_w(apk: str) -> None:
    global _ZF
    import warnings as _w
    _w.filterwarnings("ignore")
    import UnityPy
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    _ZF = zipfile.ZipFile(apk, "r")


def _scan(entry: str) -> tuple[list[tuple[str, str, bytes]], list[tuple[str, str, bytes]]]:
    import UnityPy
    assert _ZF is not None
    uis: list[tuple[str, str, bytes]] = []
    fonts: list[tuple[str, str, bytes]] = []
    try:
        env = UnityPy.load(_ZF.read(entry))
    except Exception:
        return uis, fonts
    bname = entry.split("/")[-1]
    has_rt = False
    for obj in env.objects:
        t = obj.type.name
        if t == "RectTransform":
            has_rt = True
        elif t == "Font":
            try:
                d = obj.read()
                fd = bytes(getattr(d, "m_FontData", b"") or b"")
                if len(fd) > 100:
                    fonts.append((f"{obj.assets_file.name}:{obj.path_id}", d.m_Name or "", fd))
            except Exception:
                pass
    if has_rt:
        for uk, tree in extract_ui_trees_from_env(env, bname, {}):
            uis.append((uk, tree["name"], json.dumps(tree, separators=(",", ":")).encode("utf-8")))
    return uis, fonts


def main() -> None:
    t0 = time.time()
    with zipfile.ZipFile(APK_PATH, "r") as z:
        entries = sorted(n for n in z.namelist() if n.startswith("assets/aa/Android/") and n.endswith(".bundle"))
    w_ui = lpk.LpkWriter(PACKS_DIR / "ui.ldoepak", zstd_level=6)
    idx_path = PACKS_DIR / "index.json"
    index = json.loads(idx_path.read_text(encoding="utf-8"))
    ui_by_name: dict[str, list[str]] = {}
    font_by_name: dict[str, str] = {}

    with concurrent.futures.ProcessPoolExecutor(max_workers=8, initializer=_init_w, initargs=(str(APK_PATH),)) as pool:
        for start in range(0, len(entries), 128):
            for uis, fonts in pool.map(_scan, entries[start : start + 128]):
                for uk, nm, blob in uis:
                    w_ui.add(uk, blob, lpk.KIND_UI_JSON, compress=True, dedup=True)
                    ui_by_name.setdefault(nm, []).append(uk)
                for canon, nm, blob in fonts:
                    w_ui.add("font/" + canon, blob, lpk.KIND_FONT, compress=True, dedup=True)
                    if nm and nm not in font_by_name:
                        font_by_name[nm] = "font/" + canon

    st = w_ui.close()
    index["ui_by_name"] = ui_by_name
    index["font_by_name"] = font_by_name
    index["stats"]["ui"] = st
    idx_path.write_text(json.dumps(index, separators=(",", ":")), encoding="utf-8")
    print(f"[UI DONE] {st['entries']} entries ({st['pack_bytes']/1e6:.2f} MB) in {time.time() - t0:.1f}s")


if __name__ == "__main__":
    main()
