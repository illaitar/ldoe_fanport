"""Builds O(1) decompile/bundle_containers.json mapping every AssetBundle container path -> bundle filename."""
from __future__ import annotations
import concurrent.futures, json, time, warnings, zipfile
from pathlib import Path

APK = "/Users/nik/Downloads/last-day-on-earth-survival-1.55.2-mod-menu-5play.apk"

def _scan(names: list[str]) -> list[tuple[str, str]]:
    warnings.filterwarnings("ignore")
    import UnityPy
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    out: list[tuple[str, str]] = []
    with zipfile.ZipFile(APK, "r") as z:
        for bn in names:
            short = bn.split("/")[-1]
            try:
                env = UnityPy.load(z.read(bn))
                for obj in env.objects:
                    if obj.type.name == "AssetBundle":
                        d = obj.read()
                        for k, _ in d.m_Container:
                            out.append((k, short))
            except Exception:
                pass
    return out

def main() -> None:
    t0 = time.time()
    with zipfile.ZipFile(APK, "r") as z:
        all_b = [n for n in z.namelist() if n.startswith("assets/aa/Android/") and n.endswith(".bundle")]
    chunks = [all_b[i::8] for i in range(8)]
    mapping: dict[str, str] = {}
    with concurrent.futures.ProcessPoolExecutor(max_workers=8) as ex:
        for part in ex.map(_scan, chunks):
            for k, b in part:
                mapping[k] = b
    out_p = Path("decompile/bundle_containers.json")
    out_p.write_text(json.dumps(mapping, indent=None, separators=(",", ":")))
    print(f"Indexed {len(mapping)} container entries across {len(all_b)} bundles in {time.time()-t0:.1f}s")
    for pat in ["sunlightsystem", "location_home_2022", "scene_globalmap", "scene_location", "scene_bunker", "wasteland_terrain", "globalmapmask", "terrain", "pine"]:
        hits = [(k, v) for k, v in mapping.items() if pat in k.lower() and not k.lower().endswith((".png", ".tga", ".jpg", ".wav", ".mp3"))]
        if hits:
            print(f"=== {pat} ({len(hits)}) ===")
            for k, v in sorted(hits)[:15]:
                print(f"  {v} <- {k}")

if __name__ == "__main__":
    main()
