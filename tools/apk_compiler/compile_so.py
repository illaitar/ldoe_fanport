"""Compiles real APK ScriptableObjects into packs/configs.ldoepak (preserving i2_ru & existing configs).

Extracts:
  - so/sunlight_presets   : ALL SunLightSystemData + FixedSunLightSystemData (exact day/night/biome/bunker lighting)
  - so/survivor_parts     : ALL CharacterGenerationBodypartResourcesAsset (1,246 modular body/armor/backpack specs)
  - so/weapon_assets      : ALL WeaponGenerationWeaponAsset (135 weapons with modules, meshes, muzzle/hit/break offsets)
  - so/dog_parts          : ALL DogGenerator ScriptableObjects
  - so/vehicle_configs    : Bike & ATV config ScriptableObjects
"""
from __future__ import annotations

import json
import struct
import sys
import time
import warnings
import zipfile
from pathlib import Path
from typing import Any

warnings.filterwarnings("ignore")

ROOT = Path(__file__).resolve().parents[2]
PACKS_DIR = ROOT / "packs"
DECOMPILE_DIR = ROOT / "decompile"

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk
import zstandard as zstd
from monoscript_index import load_monoscript_index, resolve_apk_path, resolve_script_name


def _pptr_resolve(sf: Any, pptr: Any) -> str:
    if not pptr:
        return ""
    if isinstance(pptr, dict):
        fid = int(pptr.get("m_FileID", 0) or 0)
        pid = int(pptr.get("m_PathID", 0) or 0)
    else:
        fid = int(getattr(pptr, "file_id", 0) or 0)
        pid = int(getattr(pptr, "path_id", 0) or 0)
    if pid == 0:
        return ""
    if fid == 0:
        return f"{sf.name}:{pid}"
    exts = getattr(sf, "externals", [])
    if 0 <= fid - 1 < len(exts):
        return f"{exts[fid - 1].path.split('/')[-1]}:{pid}"
    return ""


def _col(c: Any, default: list[float] | None = None) -> list[float]:
    if not isinstance(c, dict):
        return default or [1.0, 1.0, 1.0, 1.0]
    return [
        round(float(c.get("r", 1.0)), 4),
        round(float(c.get("g", 1.0)), 4),
        round(float(c.get("b", 1.0)), 4),
        round(float(c.get("a", 1.0)), 4),
    ]


def _vec3(v: Any) -> list[float]:
    if not isinstance(v, dict):
        return [0.0, 0.0, 0.0]
    return [round(float(v.get("x", 0.0)), 4), round(float(v.get("y", 0.0)), 4), round(float(v.get("z", 0.0)), 4)]


def _vec2(v: Any) -> list[float]:
    if not isinstance(v, dict):
        return [0.0, 0.0]
    return [round(float(v.get("x", 0.0)), 4), round(float(v.get("y", 0.0)), 4)]


def _curve(c: Any) -> list[list[float]]:
    if not isinstance(c, dict):
        return []
    out = []
    for kf in c.get("m_Curve", []) or []:
        if isinstance(kf, dict):
            out.append([round(float(kf.get("time", 0.0)), 4), round(float(kf.get("value", 0.0)), 4)])
    return out


def _read_existing_lpk(path: Path) -> list[tuple[str, bytes, int]]:
    if not path.exists():
        return []
    data = path.read_bytes()
    magic, ver, count, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", data[:28])
    assert magic == lpk.MAGIC and ver == lpk.VERSION
    toc_raw = zstd.ZstdDecompressor().decompress(data[idx_off : idx_off + idx_zsz], max_output_size=idx_rsz)
    out: list[tuple[str, bytes, int]] = []
    pos = 0
    dctx = zstd.ZstdDecompressor()
    for _ in range(count):
        (klen,) = struct.unpack_from("<H", toc_raw, pos)
        pos += 2
        key = toc_raw[pos : pos + klen].decode("utf-8")
        pos += klen
        off, csz, rsz, flags, kind = struct.unpack_from("<QIIBB", toc_raw, pos)
        pos += 18
        raw = data[off : off + csz]
        if flags == lpk.FLAG_ZSTD:
            raw = dctx.decompress(raw, max_output_size=rsz)
        out.append((key, raw, kind))
    return out


def main() -> None:
    import UnityPy
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    t0 = time.time()

    apk_path = resolve_apk_path()
    ms_index = load_monoscript_index()
    bc: dict[str, str] = json.loads((DECOMPILE_DIR / "bundle_containers.json").read_text(encoding="utf-8"))

    # Group relevant bundles by target category
    sunlight_bundles = sorted({
        v for k, v in bc.items()
        if k.endswith(".asset") and ("SunLightSystemData" in k or "FixedSunLightSystemData" in k)
    })
    survivor_bundles = sorted({
        v for k, v in bc.items()
        if k.startswith("Assets/ContentAddressable/SurvivorGenerator/") and k.endswith(".asset")
    })
    weapon_bundles = sorted({
        v for k, v in bc.items()
        if k.startswith("Assets/ContentAddressable/Content/Equipment/Weapons/") and k.endswith(".asset")
    })
    dog_bundles = sorted({
        v for k, v in bc.items()
        if k.startswith("Assets/ContentAddressable/DogGenerator/") and k.endswith(".asset")
    })
    vehicle_bundles = sorted({
        v for k, v in bc.items()
        if (k.startswith("Assets/ContentAddressable/Content/Vehicles/Bike/Config/") or k.startswith("Assets/ContentAddressable/Content/Vehicles/ATV/ATVConfig/"))
        and k.endswith(".asset")
    })

    sunlight_fixed: dict[str, Any] = {}
    sunlight_cycles: dict[str, Any] = {}
    sunlight_states: dict[str, Any] = {}
    survivor_parts: dict[str, Any] = {}
    weapon_assets: dict[str, Any] = {}
    dog_parts: dict[str, Any] = {}
    vehicle_configs: dict[str, Any] = {}

    all_bundles = sorted(set(sunlight_bundles) | set(survivor_bundles) | set(weapon_bundles) | set(dog_bundles) | set(vehicle_bundles))
    print(f"[SO] Scanning {len(all_bundles)} target ScriptableObject bundles...")

    with zipfile.ZipFile(apk_path, "r") as zf:
        for bname in all_bundles:
            try:
                env = UnityPy.load(zf.read(f"assets/aa/Android/{bname}"))
            except Exception:
                continue
            for obj in env.objects:
                if obj.type.name != "MonoBehaviour":
                    continue
                try:
                    tt = obj.read_typetree()
                except Exception:
                    continue
                nm = str(tt.get("m_Name", "") or "")
                if not nm:
                    continue
                sc = resolve_script_name(obj.assets_file, tt.get("m_Script"), ms_index)
                short = sc.rsplit(".", 1)[-1] if sc else ""

                if short == "FixedSunLightSystemData":
                    sunlight_fixed[nm] = {
                        "name": nm,
                        "sun_color": _col(tt.get("sunLightColor")),
                        "sun_intensity": round(float(tt.get("sunLightIntensity", 1.0)), 4),
                        "sun_rot": _vec3(tt.get("sunLightRotation")),
                        "sky_color": _col(tt.get("skyColor")),
                        "equator_color": _col(tt.get("equatorColor")),
                        "ground_color": _col(tt.get("groundColor")),
                        "shadows_color": _col(tt.get("shadowsColor")),
                        "shadow_strength": round(float(tt.get("shadowStrength", 0.6)), 4),
                        "acne_fade": bool(tt.get("isShadowsAcneFaded", False)),
                        "bg_color": _col(tt.get("cameraBackgroundColor")),
                        "fog_enabled": bool(tt.get("fogEnabled", False)),
                        "fog_dist": _vec2(tt.get("fogDistance")),
                        "fog_color": _col(tt.get("fogColor")),
                        "manual_fog_color": bool(tt.get("isManualFogColor", False)),
                        "enable_point_light": bool(tt.get("enablePointLight", False)),
                    }
                elif short == "SunLightSystemData":
                    slm = tt.get("sunLightMultiplier", 1.0)
                    sh_op = tt.get("shadowOpacity", 0.6)
                    sunlight_cycles[nm] = {
                        "name": nm,
                        "rot_x": _curve(tt.get("rotationX")),
                        "rot_y": _curve(tt.get("rotationY")),
                        "sun_mult": _curve(slm) if isinstance(slm, dict) else round(float(slm), 4),
                        "shadow_opacity": _curve(sh_op) if isinstance(sh_op, dict) else round(float(sh_op), 4),
                        "acne_fade": bool(tt.get("isShadowsAcneFaded", False)),
                        "fog_dist": _vec2(tt.get("fogDistance")),
                        "intensity": _curve(tt.get("sunIntensity")),
                        "states": [
                            _pptr_resolve(obj.assets_file, st)
                            for st in (tt.get("timeData") or tt.get("dayTimeLightDatas") or tt.get("states") or [])
                        ],
                    }
                elif "dayTime" in tt and "sunColor" in tt and "skyColor" in tt:
                    sunlight_states[nm] = {
                        "name": nm,
                        "day_time": int(tt.get("dayTime", 0)),
                        "sun_color": _col(tt.get("sunColor")),
                        "sky_color": _col(tt.get("skyColor")),
                        "equator_color": _col(tt.get("equatorColor")),
                        "ground_color": _col(tt.get("groundColor")),
                        "shadows_color": _col(tt.get("shadowsColor")),
                        "fog_dist": _vec2(tt.get("fogDistance")),
                        "fog_color": _col(tt.get("fogColor")),
                        "canon": f"{obj.assets_file.name}:{obj.path_id}",
                    }
                elif short == "CharacterGenerationBodypartResourcesAsset":
                    survivor_parts[nm] = {
                        "name": nm,
                        "mesh": _pptr_resolve(obj.assets_file, tt.get("MeshSingle")),
                        "mesh_add": _pptr_resolve(obj.assets_file, tt.get("MeshAdditive")),
                        "tex": _pptr_resolve(obj.assets_file, tt.get("Texture")),
                        "mask": _pptr_resolve(obj.assets_file, tt.get("TextureMask")),
                        "emission": _pptr_resolve(obj.assets_file, tt.get("TextureEmission")),
                        "scale": round(float(tt.get("Scale", 1.0)), 4),
                    }
                elif short == "WeaponGenerationWeaponAsset":
                    wid = str(tt.get("WeaponId", nm) or nm)
                    mods_out = []
                    for m in (tt.get("DefaultModules") or []):
                        if not isinstance(m, dict):
                            continue
                        sfxs = []
                        for sfx in (m.get("ModulesSfxs") or []):
                            if isinstance(sfx, dict):
                                sfxs.append({
                                    "id": str(sfx.get("SfxId", "")),
                                    "pos": _vec3(sfx.get("Position")),
                                    "rot": _vec3(sfx.get("Rotation")),
                                    "type": int(sfx.get("Type", 0)),
                                })
                        mods_out.append({
                            "id": str(m.get("ModuleId", "")),
                            "mesh": _pptr_resolve(obj.assets_file, m.get("Mesh")),
                            "mask": _pptr_resolve(obj.assets_file, m.get("TextureMask")),
                            "sfxs": sfxs,
                        })
                    weapon_assets[wid] = {
                        "name": nm,
                        "weapon_id": wid,
                        "skinned": bool(tt.get("IsSkinnedMeshRenderer", False)),
                        "modules": mods_out,
                    }
                elif bname in dog_bundles:
                    dog_parts[nm] = {
                        "name": nm,
                        "script": short,
                        "mesh": _pptr_resolve(obj.assets_file, tt.get("Mesh") or tt.get("mesh")),
                        "tex": _pptr_resolve(obj.assets_file, tt.get("Texture") or tt.get("texture")),
                    }
                elif bname in vehicle_bundles:
                    vehicle_configs[nm] = {
                        "name": nm,
                        "script": short,
                        "mesh": _pptr_resolve(obj.assets_file, tt.get("Mesh") or tt.get("mesh") or tt.get("BodyMesh")),
                        "tex": _pptr_resolve(obj.assets_file, tt.get("Texture") or tt.get("texture") or tt.get("BodyTexture")),
                    }

    # Resolve state canon refs inside sunlight_cycles -> state names
    canon_to_state = {v["canon"]: k for k, v in sunlight_states.items()}
    for cyc in sunlight_cycles.values():
        cyc["states"] = [canon_to_state.get(r, r) for r in cyc["states"] if r]

    sunlight_payload = {
        "fixed": sunlight_fixed,
        "cycles": sunlight_cycles,
        "states": sunlight_states,
    }

    # Rebuild packs/configs.ldoepak preserving all existing entries (i2_ru, base_data, badwords, etc.)
    cfg_path = PACKS_DIR / "configs.ldoepak"
    existing = _read_existing_lpk(cfg_path)
    so_keys = {
        "so/sunlight_presets": json.dumps(sunlight_payload, separators=(",", ":")).encode("utf-8"),
        "so/survivor_parts": json.dumps(survivor_parts, separators=(",", ":")).encode("utf-8"),
        "so/weapon_assets": json.dumps(weapon_assets, separators=(",", ":")).encode("utf-8"),
        "so/dog_parts": json.dumps(dog_parts, separators=(",", ":")).encode("utf-8"),
        "so/vehicle_configs": json.dumps(vehicle_configs, separators=(",", ":")).encode("utf-8"),
    }

    tmp_path = PACKS_DIR / "configs.ldoepak.new"
    w = lpk.LpkWriter(tmp_path, zstd_level=6)
    for k, raw, kind in existing:
        if k not in so_keys:
            w.add(k, raw, kind, compress=True, dedup=True)
    # Also ensure i2_en is present if available in decompile/
    i2_en_p = DECOMPILE_DIR / "i2_en.json"
    if i2_en_p.exists() and not any(k == "i2_en" for k, _, _ in existing):
        w.add("i2_en", i2_en_p.read_bytes(), lpk.KIND_CONFIG_JSON, compress=True, dedup=True)
    for k, blob in so_keys.items():
        w.add(k, blob, lpk.KIND_CONFIG_JSON, compress=True, dedup=True)
    st = w.close()
    lpk.verify_lpk(tmp_path)
    tmp_path.replace(cfg_path)

    idx_path = PACKS_DIR / "index.json"
    idx = json.loads(idx_path.read_text(encoding="utf-8"))
    idx["stats"]["configs"] = st
    idx["so_keys"] = sorted(so_keys.keys())
    idx_path.write_text(json.dumps(idx, separators=(",", ":")), encoding="utf-8")

    print(
        f"[SO DONE in {time.time() - t0:.1f}s] fixed_sun={len(sunlight_fixed)}, "
        f"sun_cycles={len(sunlight_cycles)}, sun_states={len(sunlight_states)}, "
        f"survivor_parts={len(survivor_parts)}, weapon_assets={len(weapon_assets)}, "
        f"dog_parts={len(dog_parts)}, vehicle_configs={len(vehicle_configs)} | "
        f"configs.ldoepak={st['pack_bytes']/1e6:.2f} MB ({st['entries']} entries)"
    )


if __name__ == "__main__":
    main()
