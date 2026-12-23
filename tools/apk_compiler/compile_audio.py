"""Dedicated parallel compiler for ALL AudioClip objects across all APK bundles -> packs/audio.ldoepak (MP3)."""
from __future__ import annotations

import concurrent.futures
import json
import subprocess
import sys
import time
import warnings
import zipfile
from pathlib import Path

warnings.filterwarnings("ignore")

APK_PATH = Path("/Users/nik/Downloads/last-day-on-earth-survival-1.55.2-mod-menu-5play.apk")
PACKS_DIR = Path("/Users/nik/Desktop/AI-Projects/ldoe/packs")

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk


def _wav_to_mp3(item: tuple[str, str, bytes]) -> tuple[str, str, bytes | None]:
    canon, nm, wb = item
    try:
        p = subprocess.run(
            [
                "/opt/homebrew/bin/ffmpeg",
                "-hide_banner", "-loglevel", "error",
                "-f", "wav", "-i", "pipe:0",
                "-c:a", "libmp3lame", "-q:a", "5",
                "-f", "mp3", "pipe:1",
            ],
            input=wb,
            stdout=subprocess.PIPE,
            stderr=subprocess.PIPE,
            timeout=25,
        )
        if p.returncode == 0 and len(p.stdout) > 64:
            return canon, nm, p.stdout
    except Exception:
        pass
    return canon, nm, None


def main() -> None:
    import UnityPy
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    t0 = time.time()

    idx_path = PACKS_DIR / "index.json"
    index = json.loads(idx_path.read_text(encoding="utf-8"))
    ci = json.loads(Path("/Users/nik/Desktop/AI-Projects/ldoe/decompile/catalog_index.json").read_text(encoding="utf-8"))

    # Find all bundles that contain audio keys OR scan known audio bundles from catalog + any remaining
    aud_bundles = sorted(set(
        v for k, v in ci["bundles"].items()
        if any(t in k.lower() for t in ("audio", "sound", "music", ".wav", ".ogg", ".mp3", "sfx"))
    ))
    print(f"[AUDIO] Scanning {len(aud_bundles)} candidate audio bundles...")

    raw_clips: list[tuple[str, str, bytes]] = []
    seen: set[str] = set()
    with zipfile.ZipFile(APK_PATH, "r") as z:
        znames = set(z.namelist())
        for bname in aud_bundles:
            entry = f"assets/aa/Android/{bname}"
            if entry not in znames:
                continue
            try:
                env = UnityPy.load(z.read(entry))
            except Exception:
                continue
            for obj in env.objects:
                if obj.type.name != "AudioClip":
                    continue
                canon = f"{obj.assets_file.name}:{obj.path_id}"
                if canon in seen:
                    continue
                try:
                    d = obj.read()
                    samples = d.samples
                    if samples:
                        wb = next(iter(samples.values()))
                        if wb:
                            raw_clips.append((canon, d.m_Name or "", wb))
                            seen.add(canon)
                except Exception:
                    pass

    print(f"[AUDIO] Extracted {len(raw_clips)} WAV streams in {time.time() - t0:.1f}s. Encoding MP3 on 12 threads...")
    w_aud = lpk.LpkWriter(PACKS_DIR / "audio.ldoepak", zstd_level=3)
    aud_by_name: dict[str, str] = {}
    ok_cnt = 0
    with concurrent.futures.ThreadPoolExecutor(max_workers=12) as pool:
        for canon, nm, mp3 in pool.map(_wav_to_mp3, raw_clips):
            if mp3 is not None:
                w_aud.add(canon, mp3, lpk.KIND_AUDIO_OGG, compress=False, dedup=True)
                if nm and nm not in aud_by_name:
                    aud_by_name[nm] = canon
                ok_cnt += 1

    st = w_aud.close()
    index["audio_by_name"] = aud_by_name
    index["stats"]["audio"] = st
    idx_path.write_text(json.dumps(index, separators=(",", ":")), encoding="utf-8")
    print(f"[AUDIO DONE] {ok_cnt}/{len(raw_clips)} clips -> packs/audio.ldoepak ({st['pack_bytes']/1e6:.1f} MB) in {time.time() - t0:.1f}s")


if __name__ == "__main__":
    main()
