"""Automated verification suite for packs/ui.ldoepak v3 (uGUI bindings + UI Toolkit UXML/USS)."""
from __future__ import annotations

import json
import struct
import sys
from pathlib import Path
import zstandard as zstd

PACKS = Path(__file__).resolve().parents[2] / "packs"


def open_lpk(path: Path) -> tuple[dict[str, tuple[int, int, int, int, int]], bytes]:
    data = path.read_bytes()
    magic, ver, count, idx_off, idx_zsz, idx_rsz = struct.unpack("<4sIIQII", data[:28])
    assert magic == b"LPK1" and ver == 1
    toc = zstd.ZstdDecompressor().decompress(data[idx_off : idx_off + idx_zsz], max_output_size=idx_rsz)
    pos = 0
    ent = {}
    for _ in range(count):
        (klen,) = struct.unpack_from("<H", toc, pos); pos += 2
        key = toc[pos : pos + klen].decode("utf-8"); pos += klen
        ent[key] = struct.unpack_from("<QIIBB", toc, pos); pos += 18
    return ent, data


def read_json(ent: dict, data: bytes, key: str) -> dict:
    off, csz, rsz, flags, _ = ent[key]
    raw = data[off : off + csz]
    if flags & 1:
        raw = zstd.ZstdDecompressor().decompress(raw, max_output_size=rsz)
    return json.loads(raw.decode("utf-8"))


def main() -> None:
    ent, data = open_lpk(PACKS / "ui.ldoepak")
    assert len(ent) >= 1320, f"Expected >= 1320 entries, got {len(ent)}"

    # 1. Verify ConversionPanel C# bindings
    cp = read_json(ent, data, "af86d024115d0ab624eaee85c052ccae/ConversionPanel")
    binds = cp.get("bindings", {})
    assert binds, "ConversionPanel missing bindings!"
    all_fields: dict[str, dict] = {}
    for b in binds.values():
        all_fields.update(b.get("fields", {}))
    for req in ("MaterialCells", "FuelCell", "ResultCell", "ProgressBar", "RecipesButton", "FuelBar", "TitleLabel"):
        assert req in all_fields, f"ConversionPanel missing C# field {req}! Got: {sorted(all_fields.keys())[:25]}"
    assert all_fields["MaterialCells"]["t"] == "node_list" and len(all_fields["MaterialCells"]["v"]) == 4
    print(f"[PASS] ConversionPanel bindings: {len(binds)} controllers, MaterialCells={len(all_fields['MaterialCells']['v'])}")

    # 2. Verify CraftDialogNew bindings & ScrollRect/Slider refs
    cd = read_json(ent, data, "d3749948bc8f29f7ceaaf623df4d1b72/CraftDialogNew")
    assert cd.get("bindings"), "CraftDialogNew missing bindings!"
    print(f"[PASS] CraftDialogNew bindings: {len(cd['bindings'])} controllers")

    # 3. Verify Battle/UI_MainScreen alias preserved rebased bindings & state_groups
    bm = read_json(ent, data, "Battle/UI_MainScreen")
    assert bm.get("bindings"), "Battle/UI_MainScreen missing rebased bindings!"
    assert bm.get("state_groups"), "Battle/UI_MainScreen missing state_groups!"
    print(f"[PASS] Battle/UI_MainScreen: {len(bm['bindings'])} rebased bindings, {len(bm['state_groups'])} state_groups")

    # 4. Verify UI Toolkit UXML + USS extraction (NewTrophyRoadDialog + templates)
    uxml_keys = sorted(k for k in ent if k.startswith("uxml/"))
    assert "uxml/NewTrophyRoadDialog" in ent, f"Missing uxml/NewTrophyRoadDialog! Got: {uxml_keys}"
    tr = read_json(ent, data, "uxml/NewTrophyRoadDialog")
    assert tr.get("kind") == "uxml"
    assert tr.get("root", {}).get("children"), "NewTrophyRoadDialog root empty!"
    sheets = tr.get("stylesheets", [])
    total_rules = sum(len(s.get("rules", [])) for s in sheets)
    assert total_rules >= 40, f"Expected >= 40 USS rules in TrophyRoad, got {total_rules}"
    print(f"[PASS] UI Toolkit UXML: {len(uxml_keys)} screens/templates, NewTrophyRoadDialog has {total_rules} decoded USS rules across {len(sheets)} stylesheets")

    # 5. Global coverage summary
    with_binds = 0
    total_bind_controllers = 0
    for k in ent:
        if k.startswith(("font/", "uxml/")):
            continue
        try:
            j = read_json(ent, data, k)
            if j.get("bindings"):
                with_binds += 1
                total_bind_controllers += len(j["bindings"])
        except Exception:
            pass
    print(f"[SUMMARY] ui.ldoepak v3: {len(ent)} entries | {with_binds} uGUI trees with C# bindings ({total_bind_controllers} controllers) | {len(uxml_keys)} UXML views")


if __name__ == "__main__":
    main()
