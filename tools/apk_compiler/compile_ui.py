"""Fast parallel UI + Font compiler v2 scanning all APK bundles -> packs/ui.ldoepak.

Uses decompile/monoscript_index.json for 100% MonoScript resolution (H/V/Grid layouts,
LayoutElement, ContentSizeFitter, I2.Loc.Localize, StateGroup/State*, Button SpriteState)
and exports clean direct aliases for core Battle.unity, Inventory.unity & Start.unity sub-trees.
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
PACKS_DIR = ROOT / "packs"

sys.path.insert(0, str(Path(__file__).resolve().parent))
import lpk
from monoscript_index import load_monoscript_index, resolve_apk_path
from unity_ui import extract_ui_trees_from_env
from compile_uxml import extract_all_uxml

_ZF: zipfile.ZipFile | None = None
_MS_INDEX: dict[str, Any] = {}

# Direct canonical aliases to sub-trees inside composite Unity scene bundles
SCENE_SUBTREE_ALIASES: dict[str, dict[str, list[str]]] = {
    # Battle.unity
    "d82e083dcd2f150c48feef53c18402d5.bundle": {
        "Battle/UI_MainScreen": ["UICanvas", "UI_MainScreen_selector", "UI_MainScreen"],
        "Battle/UI_PCMainScreen": ["UICanvas", "UI_MainScreen_selector", "UI_PCMainScreen"],
        "Battle/ContainerDialog": ["UICanvas", "ContainerDialog"],
        "Battle/UI_BuilderMenu": ["UICanvas", "UI_BuilderMenu"],
        "Battle/BuilderButtons": ["UICanvas", "BuilderButtons"],
        "Battle/FollowStats": ["UICanvas", "FollowStats"],
        "Battle/DeathDialog": ["UIOverlayCanvas", "DeathDialog"],
        "Battle/DamageVignette": ["UIOverlayCanvas", "DamageVignette"],
        "Battle/RadiationVignette": ["UIOverlayCanvas", "RadiationVignette"],
        "Battle/Vignette": ["UIOverlayCanvas", "Vignette"],
        "Battle/TaskTips": ["UIOverlayCanvas", "TaskTipsViewContainer"],
    },
    # Inventory.unity + Start.unity + Shop.unity + DialogsSubScene.unity
    "c53ee04a40b6d42aa22965d7bd0c636d.bundle": {
        "Inventory/UICanvas": ["UICanvas"],
        "Inventory/LootDialog": ["LootDialog"],
        "Inventory/AcidBathDialog": ["AcidBathDialog"],
        "Inventory/StatsDialog": ["StatsDialog"],
        "Inventory/RepairDialog": ["RepairDialog"],
        "Inventory/DogPanel": ["DogPanel"],
        "Inventory/CookingDialog": ["CookingDialog"],
        "Inventory/DragboxStorageDialog": ["DragboxStorageDialog"],
        "Start/LoadingScreen": ["LoadingScreenSwitchCharacters"],
    },
    # GlobalMap.unity
    "5629894bce37aef2955b694fc6deaa43.bundle": {
        "GlobalMap/UICanvas": ["UICanvas"],
        "GlobalMap/UIOverlayCanvas": ["UIOverlayCanvas"],
    },
}


def _find_subtree(tree: dict[str, Any], path_parts: list[str]) -> dict[str, Any] | None:
    if tree.get("name") != path_parts[0]:
        return None
    cur = tree
    for part in path_parts[1:]:
        found = None
        for ch in cur.get("children", []):
            if ch.get("name") == part:
                found = ch
                break
        if found is None:
            return None
        cur = found
    return cur


def _count_nodes(n: dict[str, Any]) -> int:
    return 1 + sum(_count_nodes(c) for c in n.get("children", []))


def _rebase_state_groups(parent_tree: dict[str, Any], prefix: str, sub: dict[str, Any]) -> None:
    sgs = parent_tree.get("state_groups")
    if not sgs:
        return
    p_slash = prefix + "/"
    sub_name = sub.get("name", "")
    kept: list[dict[str, Any]] = []
    for sg in sgs:
        sg_path = sg.get("path", "")
        if sg_path == prefix or sg_path.startswith(p_slash):
            new_elems = []
            for e in sg.get("elements", []):
                tp = e.get("target", "")
                if tp == prefix:
                    ntp = sub_name
                elif tp.startswith(p_slash):
                    ntp = sub_name + "/" + tp[len(p_slash):]
                else:
                    continue
                ne = dict(e)
                ne["target"] = ntp
                new_elems.append(ne)
            if new_elems:
                nsg = dict(sg)
                nsg["path"] = sub_name if sg_path == prefix else (sub_name + "/" + sg_path[len(p_slash):])
                nsg["elements"] = new_elems
                kept.append(nsg)
    if kept:
        sub["state_groups"] = kept


def _rebase_path(path: str, prefix: str, sub_name: str) -> str:
    p_slash = prefix + "/"
    if path == prefix:
        return sub_name
    if path.startswith(p_slash):
        return sub_name + "/" + path[len(p_slash):]
    return ""


def _rebase_bindings(parent_tree: dict[str, Any], prefix: str, sub: dict[str, Any]) -> None:
    binds = parent_tree.get("bindings")
    if not isinstance(binds, dict):
        return
    sub_name = sub.get("name", "")
    kept: dict[str, Any] = {}
    for bk, bv in binds.items():
        new_node = _rebase_path(str(bv.get("node", "")), prefix, sub_name)
        if not new_node:
            continue
        new_fields: dict[str, Any] = {}
        for fk, fv in (bv.get("fields", {}) or {}).items():
            ft = fv.get("t", "")
            if ft == "node":
                rp = _rebase_path(str(fv.get("v", "")), prefix, sub_name)
                if rp:
                    new_fields[fk] = {"t": "node", "v": rp}
            elif ft == "node_list":
                rps = [rp for p in (fv.get("v") or []) if (rp := _rebase_path(str(p), prefix, sub_name))]
                if rps:
                    new_fields[fk] = {"t": "node_list", "v": rps}
            else:
                new_fields[fk] = fv
        if new_fields:
            nk = bk if "#" not in bk else f"{new_node}#{bv.get('script', '')}"
            kept[nk] = {"script": bv.get("script", ""), "node": new_node, "fields": new_fields}
    if kept:
        sub["bindings"] = kept


def _rebase_widget_refs(node: dict[str, Any], prefix: str, sub_name: str) -> None:
    for comp_k, ref_keys in [
        ("scroll_rect", ("viewport", "content", "h_bar", "v_bar")),
        ("slider", ("fill_rect", "handle_rect")),
        ("toggle", ("graphic",)),
    ]:
        comp = node.get(comp_k)
        if isinstance(comp, dict):
            for rk in ref_keys:
                if rk in comp:
                    rp = _rebase_path(str(comp[rk]), prefix, sub_name)
                    if rp:
                        comp[rk] = rp
                    else:
                        del comp[rk]
    for ch in node.get("children", []) or []:
        _rebase_widget_refs(ch, prefix, sub_name)


def _init_w(apk: str) -> None:
    global _ZF, _MS_INDEX
    import warnings as _w
    _w.filterwarnings("ignore")
    import UnityPy
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"
    _ZF = zipfile.ZipFile(apk, "r")
    _MS_INDEX = load_monoscript_index()


def _scan(entry: str) -> tuple[list[tuple[str, str, bytes]], list[tuple[str, str, bytes]], dict[str, int]]:
    import UnityPy
    assert _ZF is not None
    uis: list[tuple[str, str, bytes]] = []
    fonts: list[tuple[str, str, bytes]] = []
    metrics = {"nodes": 0, "scripts": 0, "horiz": 0, "vert": 0, "grid": 0, "box": 0, "i2": 0, "sgs": 0}
    try:
        env = UnityPy.load(_ZF.read(entry))
    except Exception:
        return uis, fonts, metrics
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
        trees = extract_ui_trees_from_env(env, bname, _MS_INDEX)

        def tally(n: dict[str, Any]) -> None:
            metrics["nodes"] += 1
            if "scripts" in n:
                metrics["scripts"] += 1
            if "layout" in n:
                k = n["layout"].get("kind", "box")
                if k in metrics:
                    metrics[k] += 1
            if "i2" in n:
                metrics["i2"] += 1
            for c in n.get("children", []):
                tally(c)

        for uk, tree in trees:
            tally(tree)
            metrics["sgs"] += len(tree.get("state_groups", []))
            uis.append((uk, tree["name"], json.dumps(tree, separators=(",", ":")).encode("utf-8")))

        # Export canonical aliases (pick largest matching tree when bundle has multiple scenes!)
        aliases = SCENE_SUBTREE_ALIASES.get(bname)
        if aliases:
            for alias_key, path_parts in aliases.items():
                best_sub: dict[str, Any] | None = None
                best_cnt = -1
                best_parent: dict[str, Any] | None = None
                for _uk, tree in trees:
                    sub = _find_subtree(tree, path_parts)
                    if sub is not None:
                        c = _count_nodes(sub)
                        if c > best_cnt:
                            best_cnt = c
                            best_sub = sub
                            best_parent = tree
                if best_sub is not None and best_parent is not None:
                    sub_copy = json.loads(json.dumps(best_sub))
                    if "canvas_scaler" not in sub_copy and "canvas_scaler" in best_parent:
                        sub_copy["canvas_scaler"] = best_parent["canvas_scaler"]
                    prefix_s = "/".join(path_parts)
                    _rebase_state_groups(best_parent, prefix_s, sub_copy)
                    _rebase_bindings(best_parent, prefix_s, sub_copy)
                    _rebase_widget_refs(sub_copy, prefix_s, sub_copy.get("name", ""))
                    uis.append((alias_key, alias_key, json.dumps(sub_copy, separators=(",", ":")).encode("utf-8")))

    return uis, fonts, metrics


def main() -> None:
    t0 = time.time()
    apk_path = resolve_apk_path()
    # Ensure MonoScript index exists before spawning workers
    load_monoscript_index()
    with zipfile.ZipFile(apk_path, "r") as z:
        entries = sorted(n for n in z.namelist() if n.startswith("assets/aa/Android/") and n.endswith(".bundle"))
    w_ui = lpk.LpkWriter(PACKS_DIR / "ui.ldoepak", zstd_level=6)
    idx_path = PACKS_DIR / "index.json"
    index = json.loads(idx_path.read_text(encoding="utf-8"))
    ui_by_name: dict[str, list[str]] = {}
    font_by_name: dict[str, str] = {}
    totals = {"nodes": 0, "scripts": 0, "horiz": 0, "vert": 0, "grid": 0, "box": 0, "i2": 0, "sgs": 0}
    aliases_written: list[str] = []

    with concurrent.futures.ProcessPoolExecutor(max_workers=8, initializer=_init_w, initargs=(str(apk_path),)) as pool:
        for start in range(0, len(entries), 128):
            for uis, fonts, m in pool.map(_scan, entries[start : start + 128]):
                for k in totals:
                    totals[k] += m[k]
                for uk, nm, blob in uis:
                    w_ui.add(uk, blob, lpk.KIND_UI_JSON, compress=True, dedup=True)
                    ui_by_name.setdefault(nm, []).append(uk)
                    if uk.startswith(("Battle/", "Inventory/", "Start/", "GlobalMap/")):
                        aliases_written.append(uk)
                for canon, nm, blob in fonts:
                    w_ui.add("font/" + canon, blob, lpk.KIND_FONT, compress=True, dedup=True)
                    if nm and nm not in font_by_name:
                        font_by_name[nm] = "font/" + canon

    # Append all Unity 6 UI Toolkit (.uxml + .uss) screens under `uxml/<Name>`
    bc_path = ROOT / "decompile" / "bundle_containers.json"
    uxml_cnt = 0
    if bc_path.exists():
        for uk, nm, blob in extract_all_uxml(apk_path, bc_path):
            w_ui.add(uk, blob, lpk.KIND_UI_JSON, compress=True, dedup=True)
            ui_by_name.setdefault(nm, []).append(uk)
            ui_by_name.setdefault(uk, []).append(uk)
            uxml_cnt += 1

    st = w_ui.close()
    index["ui_by_name"] = ui_by_name
    index["font_by_name"] = font_by_name
    index["stats"]["ui"] = st
    idx_path.write_text(json.dumps(index, separators=(",", ":")), encoding="utf-8")
    print(f"[UI v3 DONE] {st['entries']} entries ({st['pack_bytes']/1e6:.2f} MB, uxml={uxml_cnt}) in {time.time() - t0:.1f}s")
    print(f"  Metrics: {json.dumps(totals)}")
    print(f"  Scene aliases ({len(aliases_written)}): {sorted(aliases_written)}")


if __name__ == "__main__":
    main()
