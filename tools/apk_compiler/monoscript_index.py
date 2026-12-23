"""Builds complete O(1) MonoScript index across all APK bundles and globalgamemanagers.assets.

Outputs decompile/monoscript_index.json:
  - by_canon: "<CAB_or_sf>:<path_id>" -> "Namespace.ClassName"
  - by_ggm_pid: "<path_id>" -> "Namespace.ClassName"
  - stats: counts of indexed bundles and MonoScripts
"""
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

ROOT = Path(__file__).resolve().parents[2]
OUT_PATH = ROOT / "decompile" / "monoscript_index.json"


def resolve_apk_path(override: str | Path | None = None) -> Path:
    if override:
        p = Path(override)
        if p.exists():
            return p
    for cand in [
        ROOT / "last-day-on-earth-survival-1.55.2-mod-menu-5play.apk",
        Path("/Users/nik/Downloads/last-day-on-earth-survival-1.55.2-mod-menu-5play.apk"),
    ]:
        if cand.exists():
            return cand
    raise FileNotFoundError("LDoE source APK not found in workspace root or ~/Downloads")


_ZF: zipfile.ZipFile | None = None


def _init_worker(apk_str: str) -> None:
    global _ZF
    import warnings as _w
    _w.filterwarnings("ignore")
    import UnityPy
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    _ZF = zipfile.ZipFile(apk_str, "r")


def _scan_bundle(entry: str) -> list[tuple[str, str]]:
    import UnityPy
    assert _ZF is not None
    out: list[tuple[str, str]] = []
    try:
        env = UnityPy.load(_ZF.read(entry))
    except Exception:
        return out
    for obj in env.objects:
        if obj.type.name == "MonoScript":
            try:
                d = obj.read()
                ns = getattr(d, "m_Namespace", "") or ""
                cls = getattr(d, "m_ClassName", "") or getattr(d, "m_Name", "") or ""
                full = f"{ns}.{cls}" if ns else cls
                if full:
                    out.append((f"{obj.assets_file.name}:{obj.path_id}", full))
            except Exception:
                pass
    return out


def build_monoscript_index(apk_path: Path | None = None, workers: int = 8) -> dict[str, Any]:
    import UnityPy
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    apk = resolve_apk_path(apk_path)
    t0 = time.time()

    by_canon: dict[str, str] = {}
    by_ggm_pid: dict[str, str] = {}

    with zipfile.ZipFile(apk, "r") as zf:
        ggm_parts = sorted(n for n in zf.namelist() if n.startswith("assets/bin/Data/globalgamemanagers.assets.split"))
        if ggm_parts:
            buf = b"".join(zf.read(p) for p in ggm_parts)
            env = UnityPy.load(buf)
            for obj in env.objects:
                if obj.type.name == "MonoScript":
                    try:
                        d = obj.read()
                        ns = getattr(d, "m_Namespace", "") or ""
                        cls = getattr(d, "m_ClassName", "") or getattr(d, "m_Name", "") or ""
                        full = f"{ns}.{cls}" if ns else cls
                        if full:
                            by_ggm_pid[str(obj.path_id)] = full
                            by_canon[f"globalgamemanagers.assets:{obj.path_id}"] = full
                    except Exception:
                        pass
        bundle_entries = sorted(n for n in zf.namelist() if n.startswith("assets/aa/Android/") and n.endswith(".bundle"))

    bundle_hits = 0
    with concurrent.futures.ProcessPoolExecutor(max_workers=workers, initializer=_init_worker, initargs=(str(apk),)) as pool:
        for start in range(0, len(bundle_entries), 128):
            for items in pool.map(_scan_bundle, bundle_entries[start : start + 128]):
                if items:
                    bundle_hits += 1
                    for canon, full in items:
                        by_canon[canon] = full

    payload = {
        "by_canon": by_canon,
        "by_ggm_pid": by_ggm_pid,
        "stats": {
            "ggm_scripts": len(by_ggm_pid),
            "bundle_scripts": len(by_canon) - len(by_ggm_pid),
            "bundles_with_scripts": bundle_hits,
            "total_canon": len(by_canon),
            "elapsed_sec": round(time.time() - t0, 2),
        },
    }
    OUT_PATH.parent.mkdir(parents=True, exist_ok=True)
    OUT_PATH.write_text(json.dumps(payload, separators=(",", ":")), encoding="utf-8")
    return payload


def load_monoscript_index() -> dict[str, Any]:
    if not OUT_PATH.exists():
        return build_monoscript_index()
    return json.loads(OUT_PATH.read_text(encoding="utf-8"))


def resolve_script_name(sf: Any, pptr: Any, ms_index: dict[str, Any], local_scripts: dict[tuple[str, int], str] | None = None) -> str:
    if pptr is None:
        return ""
    if isinstance(pptr, dict):
        fid = int(pptr.get("m_FileID", 0) or 0)
        pid = int(pptr.get("m_PathID", 0) or 0)
    else:
        fid = int(getattr(pptr, "file_id", getattr(pptr, "m_FileID", 0)) or 0)
        pid = int(getattr(pptr, "path_id", getattr(pptr, "m_PathID", 0)) or 0)
    if pid == 0:
        return ""
    by_canon: dict[str, str] = ms_index.get("by_canon", {})
    by_ggm: dict[str, str] = ms_index.get("by_ggm_pid", {})
    if fid == 0:
        sfn = getattr(sf, "name", "")
        if local_scripts and (sfn, pid) in local_scripts:
            return local_scripts[(sfn, pid)]
        hit = by_canon.get(f"{sfn}:{pid}", "")
        if hit:
            return hit
    else:
        exts = getattr(sf, "externals", [])
        if 0 <= fid - 1 < len(exts):
            ext_name = exts[fid - 1].path.split("/")[-1]
            hit = by_canon.get(f"{ext_name}:{pid}", "")
            if hit:
                return hit
    return by_ggm.get(str(pid), "")


if __name__ == "__main__":
    res = build_monoscript_index()
    print("[MONOSCRIPT INDEX DONE]", json.dumps(res["stats"]))
