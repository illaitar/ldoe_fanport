"""1-to-1 Unity RectTransform + UI Component tree extractor for pixel-accurate Godot UI reconstruction."""
from __future__ import annotations

from typing import Any


def _pptr_id(pptr: Any) -> tuple[int, int]:
    if pptr is None:
        return (0, 0)
    if isinstance(pptr, dict):
        return (int(pptr.get("m_FileID", 0)), int(pptr.get("m_PathID", 0)))
    return (int(getattr(pptr, "file_id", getattr(pptr, "m_FileID", 0)) or 0),
            int(getattr(pptr, "path_id", getattr(pptr, "m_PathID", 0)) or 0))


def _vec2(v: Any, default: tuple[float, float] = (0.0, 0.0)) -> list[float]:
    if v is None:
        return [default[0], default[1]]
    if isinstance(v, dict):
        return [round(float(v.get("x", default[0])), 4), round(float(v.get("y", default[1])), 4)]
    return [round(float(getattr(v, "x", default[0])), 4), round(float(getattr(v, "y", default[1])), 4)]


def _color(v: Any) -> list[float]:
    if v is None:
        return [1.0, 1.0, 1.0, 1.0]
    if isinstance(v, dict):
        return [
            round(float(v.get("r", 1.0)), 4),
            round(float(v.get("g", 1.0)), 4),
            round(float(v.get("b", 1.0)), 4),
            round(float(v.get("a", 1.0)), 4),
        ]
    return [
        round(float(getattr(v, "r", 1.0)), 4),
        round(float(getattr(v, "g", 1.0)), 4),
        round(float(getattr(v, "b", 1.0)), 4),
        round(float(getattr(v, "a", 1.0)), 4),
    ]


def _resolve_ref_key(sf: Any, pptr: Any, local_names: dict[tuple[str, int], str], cab_map: dict[str, str]) -> str:
    fid, pid = _pptr_id(pptr)
    if pid == 0:
        return ""
    if fid == 0:
        sf_name = sf.name
    else:
        exts = getattr(sf, "externals", [])
        if fid - 1 >= len(exts):
            return ""
        sf_name = exts[fid - 1].path.split("/")[-1]
    known = local_names.get((sf_name, pid))
    if known:
        return known
    return f"{sf_name}:{pid}"


def extract_ui_trees_from_env(
    env: Any,
    bundle_name: str,
    cab_map: dict[str, str],
) -> list[tuple[str, dict[str, Any]]]:
    """Extracts every root RectTransform UI hierarchy in a UnityPy Environment.

    Returns list of (ui_key, tree_dict).
    """
    gos: dict[tuple[str, int], Any] = {}
    rts: dict[tuple[str, int], tuple[Any, Any]] = {}  # (sf_name, pid) -> (sf, rt_data)
    go_to_rt: dict[tuple[str, int], tuple[str, int]] = {}
    go_comps: dict[tuple[str, int], list[tuple[Any, Any]]] = {}  # go_key -> [(obj, typetree_or_data)]
    local_names: dict[tuple[str, int], str] = {}
    scripts: dict[tuple[str, int], str] = {}

    for obj in env.objects:
        t = obj.type.name
        sfn = obj.assets_file.name
        k = (sfn, obj.path_id)
        if t == "MonoScript":
            try:
                d = obj.read()
                scripts[k] = getattr(d, "m_ClassName", "") or getattr(d, "m_Name", "")
            except Exception:
                pass
        elif t in ("Sprite", "Texture2D", "Font"):
            try:
                d = obj.read()
                nm = getattr(d, "m_Name", "") or ""
                if nm:
                    local_names[k] = f"{sfn}:{obj.path_id}"
            except Exception:
                pass
        elif t == "GameObject":
            try:
                gos[k] = obj.read()
            except Exception:
                pass
        elif t == "RectTransform":
            try:
                d = obj.read()
                rts[k] = (obj.assets_file, d)
                _, go_pid = _pptr_id(d.m_GameObject)
                if go_pid != 0:
                    go_to_rt[(sfn, go_pid)] = k
            except Exception:
                pass
        elif t in ("Canvas", "CanvasGroup", "MonoBehaviour"):
            go_comps.setdefault((sfn, 0), [])  # placeholder; resolved via GameObject.m_Component below

    if not rts:
        return []

    # Map all components by (sf_name, path_id)
    obj_by_key: dict[tuple[str, int], Any] = {(o.assets_file.name, o.path_id): o for o in env.objects}

    # Find root RectTransforms (those whose m_Father is 0 or not a RectTransform)
    roots: list[tuple[str, int]] = []
    for rk, (sf, rd) in rts.items():
        ffid, fpid = _pptr_id(rd.m_Father)
        if fpid == 0 or (rk[0], fpid) not in rts:
            roots.append(rk)

    def build_node(rk: tuple[str, int], depth: int = 0) -> dict[str, Any] | None:
        if depth > 36 or rk not in rts:
            return None
        sf, rd = rts[rk]
        sfn = rk[0]
        _, go_pid = _pptr_id(rd.m_GameObject)
        go = gos.get((sfn, go_pid))
        name = getattr(go, "m_Name", f"UI_{go_pid}") if go is not None else f"UI_{rk[1]}"
        active = bool(getattr(go, "m_IsActive", True)) if go is not None else True

        q = getattr(rd, "m_LocalRotation", None)
        rot_z_deg = 0.0
        if q is not None:
            import math
            qz = float(getattr(q, "z", 0.0))
            qw = float(getattr(q, "w", 1.0))
            rot_z_deg = round(math.degrees(2.0 * math.atan2(qz, qw)), 2)

        node: dict[str, Any] = {
            "name": name,
            "active": active,
            "anchor_min": _vec2(getattr(rd, "m_AnchorMin", None), (0.5, 0.5)),
            "anchor_max": _vec2(getattr(rd, "m_AnchorMax", None), (0.5, 0.5)),
            "anchored_pos": _vec2(getattr(rd, "m_AnchoredPosition", None), (0.0, 0.0)),
            "size_delta": _vec2(getattr(rd, "m_SizeDelta", None), (0.0, 0.0)),
            "pivot": _vec2(getattr(rd, "m_Pivot", None), (0.5, 0.5)),
            "scale": _vec2(getattr(rd, "m_LocalScale", None), (1.0, 1.0)),
        }
        if abs(rot_z_deg) > 0.01:
            node["rot_z"] = rot_z_deg

        # Inspect components on this GameObject
        scripts_list: list[str] = []
        if go is not None:
            for comp_ref in getattr(go, "m_Component", []) or []:
                cptr = getattr(comp_ref, "component", comp_ref)
                cfid, cpid = _pptr_id(cptr)
                if cfid != 0 or cpid == 0:
                    continue
                cobj = obj_by_key.get((sfn, cpid))
                if cobj is None:
                    continue
                ct = cobj.type.name
                if ct == "Canvas":
                    try:
                        cd = cobj.read()
                        node["canvas"] = {
                            "render_mode": int(getattr(cd, "m_RenderMode", 0)),
                            "sort_order": int(getattr(cd, "m_SortingOrder", 0)),
                        }
                    except Exception:
                        pass
                elif ct == "CanvasGroup":
                    try:
                        cg = cobj.read()
                        node["canvas_group"] = {
                            "alpha": round(float(getattr(cg, "m_Alpha", 1.0)), 4),
                            "interactable": bool(getattr(cg, "m_Interactable", True)),
                            "blocks_raycasts": bool(getattr(cg, "m_BlocksRaycasts", True)),
                        }
                    except Exception:
                        pass
                elif ct == "MonoBehaviour":
                    try:
                        tt = cobj.read_typetree()
                    except Exception:
                        try:
                            mb = cobj.read()
                            sfid, spid = _pptr_id(getattr(mb, "m_Script", None))
                            if sfid == 0 and (sfn, spid) in scripts:
                                scripts_list.append(scripts[(sfn, spid)])
                        except Exception:
                            pass
                        continue
                    # Identify MonoScript class
                    sc_ref = tt.get("m_Script")
                    sfid, spid = _pptr_id(sc_ref)
                    sc_name = ""
                    if sfid == 0 and (sfn, spid) in scripts:
                        sc_name = scripts[(sfn, spid)]
                    elif sc_ref is not None:
                        sc_name = f"ext:{sfid}:{spid}"

                    # Detect well-known Unity UI components directly from serialized TypeTree fields!
                    if "m_UiScaleMode" in tt and "m_ReferenceResolution" in tt:
                        node["canvas_scaler"] = {
                            "mode": int(tt.get("m_UiScaleMode", 1)),
                            "ref_res": _vec2(tt.get("m_ReferenceResolution"), (1920.0, 1080.0)),
                            "match": round(float(tt.get("m_MatchWidthOrHeight", 0.5)), 4),
                            "screen_match_mode": int(tt.get("m_ScreenMatchMode", 0)),
                        }
                    elif "m_Sprite" in tt and "m_Type" in tt and "m_Color" in tt:
                        node["image"] = {
                            "sprite": _resolve_ref_key(sf, tt.get("m_Sprite"), local_names, cab_map),
                            "color": _color(tt.get("m_Color")),
                            "type": int(tt.get("m_Type", 0)),
                            "fill_method": int(tt.get("m_FillMethod", 4)),
                            "fill_origin": int(tt.get("m_FillOrigin", 0)),
                            "fill_amount": round(float(tt.get("m_FillAmount", 1.0)), 4),
                            "preserve_aspect": bool(tt.get("m_PreserveAspect", False)),
                            "raycast": bool(tt.get("m_RaycastTarget", True)),
                        }
                    elif "m_Texture" in tt and "m_UVRect" in tt:
                        node["raw_image"] = {
                            "tex": _resolve_ref_key(sf, tt.get("m_Texture"), local_names, cab_map),
                            "color": _color(tt.get("m_Color")),
                            "raycast": bool(tt.get("m_RaycastTarget", True)),
                        }
                    elif "m_Text" in tt and "m_FontData" in tt:
                        fd = tt.get("m_FontData") or {}
                        node["text"] = {
                            "text": str(tt.get("m_Text", "")),
                            "font_size": int(fd.get("m_FontSize", 14)),
                            "color": _color(tt.get("m_Color")),
                            "align": int(fd.get("m_Alignment", 4)),
                            "best_fit": bool(fd.get("m_BestFit", False)),
                            "min_size": int(fd.get("m_MinSize", 10)),
                            "max_size": int(fd.get("m_MaxSize", 40)),
                            "raycast": bool(tt.get("m_RaycastTarget", False)),
                        }
                    elif "m_text" in tt and "m_fontSize" in tt:
                        node["text"] = {
                            "text": str(tt.get("m_text", "")),
                            "font_size": round(float(tt.get("m_fontSize", 18.0)), 2),
                            "color": _color(tt.get("m_fontColor")),
                            "align": int(tt.get("m_textAlignment", 514)),
                            "h_align": int(tt.get("m_HorizontalAlignment", 0)),
                            "v_align": int(tt.get("m_VerticalAlignment", 0)),
                            "auto_size": bool(tt.get("m_enableAutoSizing", False)),
                            "raycast": bool(tt.get("m_RaycastTarget", False)),
                            "tmp": True,
                        }
                    elif "m_OnClick" in tt and "m_Interactable" in tt:
                        bcols = tt.get("m_Colors") or {}
                        node["button"] = {
                            "interactable": bool(tt.get("m_Interactable", True)),
                            "transition": int(tt.get("m_Transition", 1)),
                            "normal_color": _color(bcols.get("m_NormalColor")),
                            "pressed_color": _color(bcols.get("m_PressedColor")),
                            "disabled_color": _color(bcols.get("m_DisabledColor")),
                        }
                    elif "m_CellSize" in tt and "m_Constraint" in tt:
                        pad = tt.get("m_Padding") or {}
                        node["layout"] = {
                            "kind": "grid",
                            "cell_size": _vec2(tt.get("m_CellSize"), (100.0, 100.0)),
                            "spacing": _vec2(tt.get("m_Spacing"), (0.0, 0.0)),
                            "padding": [int(pad.get("m_Left", 0)), int(pad.get("m_Right", 0)), int(pad.get("m_Top", 0)), int(pad.get("m_Bottom", 0))],
                            "constraint": int(tt.get("m_Constraint", 0)),
                            "constraint_count": int(tt.get("m_ConstraintCount", 2)),
                            "align": int(tt.get("m_ChildAlignment", 0)),
                        }
                    elif "m_ChildForceExpandWidth" in tt and "m_Spacing" in tt:
                        pad = tt.get("m_Padding") or {}
                        kind = "horiz" if "Horizontal" in sc_name else ("vert" if "Vertical" in sc_name else "box")
                        node["layout"] = {
                            "kind": kind,
                            "spacing": round(float(tt.get("m_Spacing", 0.0)), 3),
                            "padding": [int(pad.get("m_Left", 0)), int(pad.get("m_Right", 0)), int(pad.get("m_Top", 0)), int(pad.get("m_Bottom", 0))],
                            "align": int(tt.get("m_ChildAlignment", 0)),
                        }
                    elif "m_Viewport" in tt and "m_Content" in tt:
                        node["scroll_rect"] = {
                            "horizontal": bool(tt.get("m_Horizontal", False)),
                            "vertical": bool(tt.get("m_Vertical", True)),
                        }
                    elif "m_Value" in tt and "m_MinValue" in tt and "m_MaxValue" in tt:
                        node["slider"] = {
                            "min": float(tt.get("m_MinValue", 0.0)),
                            "max": float(tt.get("m_MaxValue", 1.0)),
                            "value": float(tt.get("m_Value", 0.0)),
                            "whole": bool(tt.get("m_WholeNumbers", False)),
                        }
                    elif "m_ShowMaskGraphic" in tt:
                        node["mask"] = {"show": bool(tt.get("m_ShowMaskGraphic", True))}
                    elif sc_name and not sc_name.startswith("ext:"):
                        scripts_list.append(sc_name)

        if scripts_list:
            node["scripts"] = scripts_list

        children: list[dict[str, Any]] = []
        for ch_ref in getattr(rd, "m_Children", []) or []:
            cfid, cpid = _pptr_id(ch_ref)
            if cfid == 0 and (sfn, cpid) in rts:
                ch_n = build_node((sfn, cpid), depth + 1)
                if ch_n is not None:
                    children.append(ch_n)
        if children:
            node["children"] = children
        return node

    out: list[tuple[str, dict[str, Any]]] = []
    seen_names: dict[str, int] = {}
    for rk in roots:
        tree = build_node(rk, 0)
        if tree is None:
            continue
        # Only keep meaningful UI trees (either has children or has Image/Text/Button/Canvas)
        if "children" not in tree and not any(k in tree for k in ("image", "text", "button", "canvas", "raw_image")):
            continue
        base_nm = tree["name"]
        cnt = seen_names.get(base_nm, 0)
        seen_names[base_nm] = cnt + 1
        key = f"{bundle_name[:-7]}/{base_nm}" if cnt == 0 else f"{bundle_name[:-7]}/{base_nm}_{cnt}"
        out.append((key, tree))
    return out
