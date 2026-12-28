"""Mass-repairs all 6,895 Unity 6 materials & builds compact Russian localization for LDOE.
1. Re-runs patch_ldoe_shaders.py with upgraded URP shaders (VertexLit white-emit guard,
   BuilderDraft hologram, Glass fresnel, Blood particle, Road offset decal).
2. Fixes all 61 materials where _EmitValue > 0 while _EmitTex is null (fileID: 0) -> _EmitValue: 0.
3. Fixes the 1 missing-shader material (DefaultTerrain.mat) -> URP/Lit shader GUID.
4. Generates StreamingAssets/ldoe_data/i2_ru_compact.json from decompile/i2_ru.json.
"""
from __future__ import annotations

import json
import re
import subprocess
import sys
from pathlib import Path

ASSETS = Path("unity_client/Assets")
URP_LIT_GUID = "933532a4fcc9baf4fa0491de14d08ed7"


def fix_materials() -> None:
    emit_fixed = 0
    missing_fixed = 0

    for mp in sorted(ASSETS.rglob("*.mat")):
        txt = mp.read_text(encoding="utf-8", errors="ignore")
        orig = txt

        # 1. Fix missing shader
        if "m_Shader: {fileID: 0}" in txt:
            txt = txt.replace(
                "m_Shader: {fileID: 0}",
                f"m_Shader: {{fileID: 4800000, guid: {URP_LIT_GUID}, type: 3}}",
            )
            missing_fixed += 1

        # 2. Fix white-glow bug: _EmitValue > 0 while _EmitTex is null
        if re.search(r"_EmitTex:\s*\n\s*m_Texture:\s*\{fileID:\s*0\}", txt):
            new_txt, n = re.subn(r"(_EmitValue:\s*)([1-9][0-9.]*|0\.[0-9]*[1-9][0-9]*)", r"\g<1>0", txt)
            if n > 0:
                txt = new_txt
                emit_fixed += 1

        if txt != orig:
            mp.write_text(txt, encoding="utf-8")

    print(f"[fix_all_materials] Fixed missing-shader mats: {missing_fixed}, white-emit mats: {emit_fixed}")


def build_i2_ru_compact() -> None:
    src = Path("decompile/i2_ru.json")
    dst = Path("unity_client/Assets/StreamingAssets/ldoe_data/i2_ru_compact.json")
    if not src.exists():
        print("[fix_all_materials] decompile/i2_ru.json not found, skipping localization export.")
        return

    raw = json.loads(src.read_text(encoding="utf-8", errors="ignore"))
    keep_prefixes = (
        "ui_", "location_", "item_", "perk_", "skill_", "quest_", "act_", "bunker_",
        "workbench_", "craft_", "dialog_", "button_", "enemy_", "zombie_", "chopper",
        "bike", "atv", "boat", "dog_", "raider", "settlement", "survivor", "tutorial_",
    )
    compact: dict[str, str] = {}
    if isinstance(raw, dict):
        for k, v in raw.items():
            if not isinstance(v, str) or not v.strip():
                continue
            kl = k.lower()
            if any(kl.startswith(p) for p in keep_prefixes) and len(v) <= 240:
                compact[k] = v.strip()

    dst.parent.mkdir(parents=True, exist_ok=True)
    dst.write_text(json.dumps(compact, ensure_ascii=False, separators=(",", ":")), encoding="utf-8")
    print(f"[fix_all_materials] Exported {len(compact)} Russian UI/game keys -> {dst} ({dst.stat().st_size // 1024} KB)")


def main() -> None:
    subprocess.run([sys.executable, "tools/unity_bootstrap/patch_ldoe_shaders.py"], check=True)
    fix_materials()
    build_i2_ru_compact()


if __name__ == "__main__":
    main()
