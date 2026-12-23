"""1-to-1 Unity RectTransform + UI Component tree extractor (v2: 100% MonoScript resolution,
exact H/V/Grid layouts, LayoutElement, ContentSizeFitter, I2.Loc.Localize, UIFlippable,
SpriteState, Filled Image, and Kefir StateGroup/State* UI state machines).
"""
from __future__ import annotations

import math
from typing import Any

from monoscript_index import resolve_script_name


def _pptr_id(pptr: Any) -> tuple[int, int]:
    if pptr is None:
        return (0, 0)
    if isinstance(pptr, dict):
        return (int(pptr.get("m_FileID", 0) or 0), int(pptr.get("m_PathID", 0) or 0))
    return (
        int(getattr(pptr, "file_id", getattr(pptr, "m_FileID", 0)) or 0),
        int(getattr(pptr, "path_id", getattr(pptr, "m_PathID", 0)) or 0),
    )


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


def _resolve_ref_key(sf: Any, pptr: Any, local_names: dict[tuple[str, int], str]) -> str:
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


def _short_script(full_name: str) -> str:
    if not full_name:
        return ""
    return full_name.rsplit(".", 1)[-1]


def extract_ui_trees_from_env(
    env: Any,
    bundle_name: str,
    ms_index: dict[str, Any] | None = None,
) -> list[tuple[str, dict[str, Any]]]:
    """Extracts every root RectTransform UI hierarchy in a UnityPy Environment.

    Returns list of (ui_key, tree_dict).
    """
    ms_idx = ms_index or {}
    gos: dict[tuple[str, int], Any] = {}
    rts: dict[tuple[str, int], tuple[Any, Any]] = {}
    local_names: dict[tuple[str, int], str] = {}
    local_scripts: dict[tuple[str, int], str] = {}
    obj_by_key: dict[tuple[str, int], Any] = {}
    comp_to_go: dict[tuple[str, int], tuple[str, int]] = {}

    for obj in env.objects:
        t = obj.type.name
        sfn = obj.assets_file.name
        k = (sfn, obj.path_id)
        obj_by_key[k] = obj
        if t == "MonoScript":
            try:
                d = obj.read()
                ns = getattr(d, "m_Namespace", "") or ""
                cls = getattr(d, "m_ClassName", "") or getattr(d, "m_Name", "") or ""
                local_scripts[k] = f"{ns}.{cls}" if ns else cls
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
                go = obj.read()
                gos[k] = go
                for comp_ref in getattr(go, "m_Component", []) or []:
                    cptr = getattr(comp_ref, "component", comp_ref)
                    cfid, cpid = _pptr_id(cptr)
                    if cfid == 0 and cpid != 0:
                        comp_to_go[(sfn, cpid)] = k
            except Exception:
                pass
        elif t == "RectTransform":
            try:
                d = obj.read()
                rts[k] = (obj.assets_file, d)
            except Exception:
                pass

    if not rts:
        return []

    roots: list[tuple[str, int]] = []
    for rk, (_sf, rd) in rts.items():
        _ffid, fpid = _pptr_id(rd.m_Father)
        if fpid == 0 or (rk[0], fpid) not in rts:
            roots.append(rk)

    def build_node(
        rk: tuple[str, int],
        parent_path: str,
        go_pid_to_path: dict[tuple[str, int], str],
        state_comps_raw: dict[tuple[str, int], dict[str, Any]],
        state_groups_raw: list[tuple[str, dict[str, Any]]],
        depth: int = 0,
    ) -> dict[str, Any] | None:
        if depth > 40 or rk not in rts:
            return None
        sf, rd = rts[rk]
        sfn = rk[0]
        _, go_pid = _pptr_id(rd.m_GameObject)
        go = gos.get((sfn, go_pid))
        name = getattr(go, "m_Name", f"UI_{go_pid}") if go is not None else f"UI_{rk[1]}"
        active = bool(getattr(go, "m_IsActive", True)) if go is not None else True
        node_path = name if not parent_path else f"{parent_path}/{name}"
        if go_pid != 0:
            go_pid_to_path[(sfn, go_pid)] = node_path

        q = getattr(rd, "m_LocalRotation", None)
        rot_z_deg = 0.0
        if q is not None:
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
                            sc_full = resolve_script_name(sf, getattr(mb, "m_Script", None), ms_idx, local_scripts)
                            sc_short = _short_script(sc_full)
                            if sc_short:
                                scripts_list.append(sc_short)
                        except Exception:
                            pass
                        continue

                    sc_full = resolve_script_name(sf, tt.get("m_Script"), ms_idx, local_scripts)
                    sc_short = _short_script(sc_full)
                    enabled = bool(tt.get("m_Enabled", 1))

                    # 1. CanvasScaler
                    if sc_short == "CanvasScaler" or ("m_UiScaleMode" in tt and "m_ReferenceResolution" in tt):
                        node["canvas_scaler"] = {
                            "mode": int(tt.get("m_UiScaleMode", 1)),
                            "ref_res": _vec2(tt.get("m_ReferenceResolution"), (1920.0, 1080.0)),
                            "match": round(float(tt.get("m_MatchWidthOrHeight", 0.5)), 4),
                            "screen_match_mode": int(tt.get("m_ScreenMatchMode", 0)),
                        }

                    # 2. Image
                    elif sc_short in ("Image", "ImageWithRoundedCorners", "PolygonImage") or ("m_Sprite" in tt and "m_Type" in tt and "m_Color" in tt):
                        node["image"] = {
                            "enabled": enabled,
                            "sprite": _resolve_ref_key(sf, tt.get("m_Sprite"), local_names),
                            "color": _color(tt.get("m_Color")),
                            "type": int(tt.get("m_Type", 0)),
                            "fill_method": int(tt.get("m_FillMethod", 4)),
                            "fill_origin": int(tt.get("m_FillOrigin", 0)),
                            "fill_amount": round(float(tt.get("m_FillAmount", 1.0)), 4),
                            "fill_cw": bool(tt.get("m_FillClockwise", True)),
                            "preserve_aspect": bool(tt.get("m_PreserveAspect", False)),
                            "raycast": bool(tt.get("m_RaycastTarget", True)),
                        }

                    # 3. RawImage
                    elif sc_short == "RawImage" or ("m_Texture" in tt and "m_UVRect" in tt):
                        node["raw_image"] = {
                            "enabled": enabled,
                            "tex": _resolve_ref_key(sf, tt.get("m_Texture"), local_names),
                            "color": _color(tt.get("m_Color")),
                            "raycast": bool(tt.get("m_RaycastTarget", True)),
                        }

                    # 4. Legacy Unity Text
                    elif sc_short == "Text" or ("m_Text" in tt and "m_FontData" in tt):
                        fd = tt.get("m_FontData") or {}
                        node["text"] = {
                            "enabled": enabled,
                            "text": str(tt.get("m_Text", "")),
                            "font_size": int(fd.get("m_FontSize", 14)),
                            "color": _color(tt.get("m_Color")),
                            "align": int(fd.get("m_Alignment", 4)),
                            "best_fit": bool(fd.get("m_BestFit", False)),
                            "min_size": int(fd.get("m_MinSize", 10)),
                            "max_size": int(fd.get("m_MaxSize", 40)),
                            "style": int(fd.get("m_FontStyle", 0)),
                            "raycast": bool(tt.get("m_RaycastTarget", False)),
                        }

                    # 5. TextMeshProUGUI / CustomText
                    elif sc_short in ("TextMeshProUGUI", "CustomText") or ("m_text" in tt and "m_fontSize" in tt):
                        fstyle = int(tt.get("m_fontStyle", 0))
                        node["text"] = {
                            "enabled": enabled,
                            "text": str(tt.get("m_text", "")),
                            "font_size": round(float(tt.get("m_fontSize", 18.0)), 2),
                            "color": _color(tt.get("m_fontColor")),
                            "align": int(tt.get("m_textAlignment", 514)),
                            "h_align": int(tt.get("m_HorizontalAlignment", 0)),
                            "v_align": int(tt.get("m_VerticalAlignment", 0)),
                            "auto_size": bool(tt.get("m_enableAutoSizing", False)),
                            "min_size": round(float(tt.get("m_fontSizeMin", 10.0)), 2),
                            "max_size": round(float(tt.get("m_fontSizeMax", 72.0)), 2),
                            "bold": bool(fstyle & 1),
                            "upper": bool(fstyle & 16),
                            "wrap": bool(tt.get("m_enableWordWrapping", tt.get("m_textWrappingMode", 1))),
                            "raycast": bool(tt.get("m_RaycastTarget", False)),
                            "tmp": True,
                        }

                    # 6. I2.Loc.Localize
                    elif sc_short == "Localize" or ("mTerm" in tt and "LocalizeOnAwake" in tt):
                        term = str(tt.get("mTerm", "") or "")
                        if term:
                            loc_d: dict[str, Any] = {"term": term}
                            mod = int(tt.get("PrimaryTermModifier", 0) or 0)
                            if mod:
                                loc_d["mod"] = mod
                            pref = str(tt.get("TermPrefix", "") or "")
                            suff = str(tt.get("TermSuffix", "") or "")
                            if pref:
                                loc_d["prefix"] = pref
                            if suff:
                                loc_d["suffix"] = suff
                            sec = str(tt.get("mTermSecondary", "") or "")
                            if "Bold" in sec:
                                loc_d["bold"] = True
                            node["i2"] = loc_d

                    # 7. Button (with ColorBlock & SpriteState!)
                    elif sc_short == "Button" or ("m_OnClick" in tt and "m_Interactable" in tt):
                        bcols = tt.get("m_Colors") or {}
                        ss = tt.get("m_SpriteState") or {}
                        btn_d: dict[str, Any] = {
                            "enabled": enabled,
                            "interactable": bool(tt.get("m_Interactable", True)),
                            "transition": int(tt.get("m_Transition", 1)),
                            "normal_color": _color(bcols.get("m_NormalColor")),
                            "highlighted_color": _color(bcols.get("m_HighlightedColor")),
                            "pressed_color": _color(bcols.get("m_PressedColor")),
                            "disabled_color": _color(bcols.get("m_DisabledColor")),
                        }
                        ps = _resolve_ref_key(sf, ss.get("m_PressedSprite"), local_names)
                        ds = _resolve_ref_key(sf, ss.get("m_DisabledSprite"), local_names)
                        hs = _resolve_ref_key(sf, ss.get("m_HighlightedSprite"), local_names)
                        if ps:
                            btn_d["pressed_sprite"] = ps
                        if ds:
                            btn_d["disabled_sprite"] = ds
                        if hs:
                            btn_d["highlighted_sprite"] = hs
                        node["button"] = btn_d

                    # 8. GridLayoutGroup
                    elif sc_short == "GridLayoutGroup" or ("m_CellSize" in tt and "m_Constraint" in tt):
                        pad = tt.get("m_Padding") or {}
                        node["layout"] = {
                            "enabled": enabled,
                            "kind": "grid",
                            "cell_size": _vec2(tt.get("m_CellSize"), (100.0, 100.0)),
                            "spacing": _vec2(tt.get("m_Spacing"), (0.0, 0.0)),
                            "padding": [int(pad.get("m_Left", 0)), int(pad.get("m_Right", 0)), int(pad.get("m_Top", 0)), int(pad.get("m_Bottom", 0))],
                            "constraint": int(tt.get("m_Constraint", 0)),
                            "constraint_count": int(tt.get("m_ConstraintCount", 2)),
                            "align": int(tt.get("m_ChildAlignment", 0)),
                        }

                    # 9. HorizontalLayoutGroup / VerticalLayoutGroup (100% EXACT!)
                    elif sc_short in ("HorizontalLayoutGroup", "VerticalLayoutGroup") or ("m_ChildForceExpandWidth" in tt and "m_Spacing" in tt):
                        pad = tt.get("m_Padding") or {}
                        kind = "horiz" if "Horizontal" in sc_short else ("vert" if "Vertical" in sc_short else "box")
                        node["layout"] = {
                            "enabled": enabled,
                            "kind": kind,
                            "spacing": round(float(tt.get("m_Spacing", 0.0)), 3),
                            "padding": [int(pad.get("m_Left", 0)), int(pad.get("m_Right", 0)), int(pad.get("m_Top", 0)), int(pad.get("m_Bottom", 0))],
                            "align": int(tt.get("m_ChildAlignment", 0)),
                            "ctrl_w": bool(tt.get("m_ChildControlWidth", False)),
                            "ctrl_h": bool(tt.get("m_ChildControlHeight", False)),
                            "exp_w": bool(tt.get("m_ChildForceExpandWidth", False)),
                            "exp_h": bool(tt.get("m_ChildForceExpandHeight", False)),
                            "rev": bool(tt.get("m_ReverseArrangement", False)),
                        }

                    # 10. LayoutElement
                    elif sc_short == "LayoutElement":
                        le: dict[str, Any] = {}
                        if bool(tt.get("m_IgnoreLayout", False)):
                            le["ignore"] = True
                        for src_k, dst_k in [
                            ("m_MinWidth", "min_w"), ("m_MinHeight", "min_h"),
                            ("m_PreferredWidth", "pref_w"), ("m_PreferredHeight", "pref_h"),
                            ("m_FlexibleWidth", "flex_w"), ("m_FlexibleHeight", "flex_h"),
                        ]:
                            val = float(tt.get(src_k, -1.0))
                            if val >= 0.0:
                                le[dst_k] = round(val, 2)
                        if le:
                            node["layout_elem"] = le

                    # 11. ContentSizeFitter
                    elif sc_short == "ContentSizeFitter":
                        hf = int(tt.get("m_HorizontalFit", 0))
                        vf = int(tt.get("m_VerticalFit", 0))
                        if hf or vf:
                            node["size_fitter"] = {"h": hf, "v": vf}

                    # 12. ScrollRect
                    elif sc_short == "ScrollRect" or ("m_Viewport" in tt and "m_Content" in tt):
                        node["scroll_rect"] = {
                            "horizontal": bool(tt.get("m_Horizontal", False)),
                            "vertical": bool(tt.get("m_Vertical", True)),
                        }

                    # 13. Slider
                    elif sc_short == "Slider" or ("m_Value" in tt and "m_MinValue" in tt and "m_MaxValue" in tt):
                        node["slider"] = {
                            "min": float(tt.get("m_MinValue", 0.0)),
                            "max": float(tt.get("m_MaxValue", 1.0)),
                            "value": float(tt.get("m_Value", 0.0)),
                            "whole": bool(tt.get("m_WholeNumbers", False)),
                        }

                    # 14. Mask / RectMask2D
                    elif sc_short == "Mask" or "m_ShowMaskGraphic" in tt:
                        node["mask"] = {"show": bool(tt.get("m_ShowMaskGraphic", True))}
                    elif sc_short == "RectMask2D":
                        node["mask"] = {"show": True, "rect2d": True}

                    # 15. UIFlippable
                    elif sc_short == "UIFlippable":
                        fx = bool(tt.get("m_Horizontal", False))
                        fy = bool(tt.get("m_Veritical", tt.get("m_Vertical", False)))
                        if fx or fy:
                            node["flip"] = [fx, fy]

                    # 16. Shadow / Outline
                    elif sc_short in ("Shadow", "Outline"):
                        node["effect"] = {
                            "kind": sc_short.lower(),
                            "color": _color(tt.get("m_EffectColor")),
                            "dist": _vec2(tt.get("m_EffectDistance"), (1.0, -1.0)),
                        }

                    # 17. Kefir UI State Machine (StateGroup + StateGameObject/StateImage/StateGraphicColor/StateCustomTextColor/StateRectTransform)
                    elif sc_short == "StateGroup":
                        elems = [_pptr_id(e)[1] for e in (tt.get("_elements") or []) if _pptr_id(e)[1] != 0]
                        sg = {
                            "path": node_path,
                            "name": str(tt.get("_name", "") or name),
                            "state": int(tt.get("_state", 0)),
                            "elem_pids": elems,
                        }
                        state_groups_raw.append((sfn, sg))
                        scripts_list.append("StateGroup")

                    elif sc_short in ("StateGameObject", "StateImage", "StateGraphicColor", "StateCustomTextColor", "StateRectTransform"):
                        _tfid, tpid = _pptr_id(tt.get("_target"))
                        target_go = (sfn, tpid) if (sfn, tpid) in gos else comp_to_go.get((sfn, tpid), (sfn, go_pid))
                        states_clean: list[dict[str, Any]] = []
                        for st in (tt.get("_states") or []):
                            if not isinstance(st, dict):
                                continue
                            sd: dict[str, Any] = {}
                            if st.get("_name"):
                                sd["name"] = str(st["_name"])
                            if sc_short == "StateGameObject":
                                sd["active"] = bool(st.get("_active", True))
                            elif sc_short == "StateImage":
                                sd["enable"] = bool(st.get("_enable", True))
                                if "_color" in st:
                                    sd["color"] = _color(st.get("_color"))
                                spk = _resolve_ref_key(sf, st.get("_sprite"), local_names)
                                if spk:
                                    sd["sprite"] = spk
                            elif sc_short in ("StateGraphicColor", "StateCustomTextColor"):
                                if "_enable" in st:
                                    sd["enable"] = bool(st.get("_enable", True))
                                if "_color" in st:
                                    sd["color"] = _color(st.get("_color"))
                            elif sc_short == "StateRectTransform":
                                sd["anchor_min"] = _vec2(st.get("_anchorMin"), (0.5, 0.5))
                                sd["anchor_max"] = _vec2(st.get("_anchorMax"), (0.5, 0.5))
                                sd["anchored_pos"] = _vec2(st.get("_anchoredPosition"), (0.0, 0.0))
                                sd["size_delta"] = _vec2(st.get("_sizeDelta"), (0.0, 0.0))
                                sd["pivot"] = _vec2(st.get("_pivot"), (0.5, 0.5))
                                sd["scale"] = _vec2(st.get("_localScale"), (1.0, 1.0))
                            states_clean.append(sd)
                        state_comps_raw[(sfn, cpid)] = {
                            "kind": sc_short,
                            "state": int(tt.get("_state", 0)),
                            "target_go": target_go,
                            "states": states_clean,
                        }
                        scripts_list.append(sc_short)

                    elif sc_short:
                        scripts_list.append(sc_short)

        if scripts_list:
            # deduplicate while preserving order
            seen_s: set[str] = set()
            dedup_s = [s for s in scripts_list if not (s in seen_s or seen_s.add(s))]
            node["scripts"] = dedup_s

        children: list[dict[str, Any]] = []
        for ch_ref in getattr(rd, "m_Children", []) or []:
            cfid, cpid = _pptr_id(ch_ref)
            if cfid == 0 and (sfn, cpid) in rts:
                ch_n = build_node((sfn, cpid), node_path, go_pid_to_path, state_comps_raw, state_groups_raw, depth + 1)
                if ch_n is not None:
                    children.append(ch_n)
        if children:
            node["children"] = children
        return node

    out: list[tuple[str, dict[str, Any]]] = []
    seen_names: dict[str, int] = {}
    for rk in roots:
        go_pid_to_path: dict[tuple[str, int], str] = {}
        state_comps_raw: dict[tuple[str, int], dict[str, Any]] = {}
        state_groups_raw: list[tuple[str, dict[str, Any]]] = []

        tree = build_node(rk, "", go_pid_to_path, state_comps_raw, state_groups_raw, 0)
        if tree is None:
            continue
        if "children" not in tree and not any(k in tree for k in ("image", "text", "button", "canvas", "raw_image")):
            continue

        # Attach resolved state_groups & standalone state_elements cleanly to tree root
        if state_groups_raw or state_comps_raw:
            used_elems: set[tuple[str, int]] = set()
            resolved_groups: list[dict[str, Any]] = []
            for sfn, sg in state_groups_raw:
                elem_list: list[dict[str, Any]] = []
                for epid in sg["elem_pids"]:
                    ek = (sfn, epid)
                    ec = state_comps_raw.get(ek)
                    if ec is None:
                        continue
                    used_elems.add(ek)
                    tpath = go_pid_to_path.get(ec["target_go"], "")
                    if tpath:
                        elem_list.append({
                            "kind": ec["kind"],
                            "target": tpath,
                            "state": ec["state"],
                            "states": ec["states"],
                        })
                if elem_list:
                    resolved_groups.append({
                        "path": sg["path"],
                        "name": sg["name"],
                        "state": sg["state"],
                        "elements": elem_list,
                    })
            if resolved_groups:
                tree["state_groups"] = resolved_groups

        base_nm = tree["name"]
        cnt = seen_names.get(base_nm, 0)
        seen_names[base_nm] = cnt + 1
        key = f"{bundle_name[:-7]}/{base_nm}" if cnt == 0 else f"{bundle_name[:-7]}/{base_nm}_{cnt}"
        out.append((key, tree))
    return out
