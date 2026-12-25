"""1-to-1 Unity RectTransform + UI Component tree extractor (v3: 100% MonoScript resolution,
exact H/V/Grid layouts, LayoutElement, ContentSizeFitter, AspectRatioFitter, I2.Loc.Localize,
UIFlippable, SpriteState, Filled/Sliced(ppu_mult)/Tiled Image, ScrollRect/Slider/Toggle refs,
Kefir StateGroup/State* UI state machines, AND serialized C# controller MonoBehaviour bindings).
"""
from __future__ import annotations

import math
from typing import Any

from monoscript_index import resolve_script_name

STANDARD_UI_SCRIPTS = {
    "CanvasScaler", "Image", "ImageWithRoundedCorners", "PolygonImage", "RawImage",
    "Text", "TextMeshProUGUI", "CustomText", "Localize", "Button",
    "GridLayoutGroup", "HorizontalLayoutGroup", "VerticalLayoutGroup",
    "LayoutElement", "ContentSizeFitter", "AspectRatioFitter",
    "ScrollRect", "Slider", "Toggle", "Scrollbar", "Mask", "RectMask2D",
    "UIFlippable", "Shadow", "Outline", "GraphicRaycaster", "EventSystem",
    "StateGroup", "StateGameObject", "StateImage", "StateGraphicColor",
    "StateCustomTextColor", "StateRectTransform", "CanvasRenderer",
}

SKIP_MB_FIELDS = {
    "m_GameObject", "m_Enabled", "m_Script", "m_Name", "m_EditorHideFlags",
    "m_EditorClassIdentifier", "m_Material", "m_RaycastPadding",
}


def _pptr_id(pptr: Any) -> tuple[int, int]:
    if pptr is None:
        return (0, 0)
    if isinstance(pptr, dict):
        return (int(pptr.get("m_FileID", 0) or 0), int(pptr.get("m_PathID", 0) or 0))
    return (
        int(getattr(pptr, "file_id", getattr(pptr, "m_FileID", 0)) or 0),
        int(getattr(pptr, "path_id", getattr(pptr, "m_PathID", 0)) or 0),
    )


def _is_pptr_dict(v: Any) -> bool:
    return isinstance(v, dict) and "m_FileID" in v and "m_PathID" in v and len(v) <= 3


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


def _extract_raw_mb_fields(sf: Any, sfn: str, tt: dict[str, Any]) -> dict[str, Any]:
    """Extracts raw serialized PPtrs, PPtr lists, and compact scalars from a custom C# MonoBehaviour."""
    out: dict[str, Any] = {}
    for k, v in tt.items():
        if k in SKIP_MB_FIELDS or k.startswith("m_"):
            continue
        if _is_pptr_dict(v):
            fid, pid = _pptr_id(v)
            if pid != 0:
                out[k] = ("pptr", sfn, sf, v)
        elif isinstance(v, list) and 0 < len(v) <= 64:
            if all(_is_pptr_dict(item) for item in v):
                non_zero = [item for item in v if _pptr_id(item)[1] != 0]
                if non_zero:
                    out[k] = ("pptr_list", sfn, sf, non_zero)
            elif all(isinstance(item, (bool, int, float, str)) for item in v) and len(v) <= 16:
                out[k] = ("scalar", v)
        elif isinstance(v, bool):
            out[k] = ("scalar", v)
        elif isinstance(v, (int, float)) and not isinstance(v, bool):
            if math.isfinite(float(v)):
                out[k] = ("scalar", round(float(v), 4) if isinstance(v, float) else int(v))
        elif isinstance(v, str) and 0 < len(v) <= 96:
            out[k] = ("scalar", v)
    return out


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
    asset_kinds: dict[tuple[str, int], str] = {}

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
            asset_kinds[k] = t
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

    def _pptr_to_go(sfn: str, pptr: Any) -> tuple[str, int] | None:
        fid, pid = _pptr_id(pptr)
        if fid != 0 or pid == 0:
            return None
        k = (sfn, pid)
        if k in gos:
            return k
        if k in comp_to_go:
            return comp_to_go[k]
        return None

    def build_node(
        rk: tuple[str, int],
        parent_path: str,
        go_pid_to_path: dict[tuple[str, int], str],
        state_comps_raw: dict[tuple[str, int], dict[str, Any]],
        state_groups_raw: list[tuple[str, dict[str, Any]]],
        raw_bindings: list[dict[str, Any]],
        pending_widget_refs: list[tuple[dict[str, Any], str, tuple[str, int]]],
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
                            "override_sorting": bool(getattr(cd, "m_OverrideSorting", False)),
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

                    # 2. Image (v3: includes ppu_mult for exact 9-slice border scaling!)
                    elif sc_short in ("Image", "ImageWithRoundedCorners", "PolygonImage") or ("m_Sprite" in tt and "m_Type" in tt and "m_Color" in tt):
                        img_d: dict[str, Any] = {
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
                        ppu_m = round(float(tt.get("m_PixelsPerUnitMultiplier", 1.0) or 1.0), 4)
                        if abs(ppu_m - 1.0) > 0.001:
                            img_d["ppu_mult"] = ppu_m
                        node["image"] = img_d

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
                            "start_corner": int(tt.get("m_StartCorner", 0)),
                            "start_axis": int(tt.get("m_StartAxis", 0)),
                        }

                    # 9. HorizontalLayoutGroup / VerticalLayoutGroup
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

                    # 11. ContentSizeFitter & AspectRatioFitter
                    elif sc_short == "ContentSizeFitter":
                        hf = int(tt.get("m_HorizontalFit", 0))
                        vf = int(tt.get("m_VerticalFit", 0))
                        if hf or vf:
                            node["size_fitter"] = {"h": hf, "v": vf}
                    elif sc_short == "AspectRatioFitter":
                        am = int(tt.get("m_AspectMode", 0))
                        if am > 0:
                            node["aspect_fitter"] = {"mode": am, "ratio": round(float(tt.get("m_AspectRatio", 1.0)), 4)}

                    # 12. ScrollRect (v3: with resolved viewport/content/scrollbar paths!)
                    elif sc_short == "ScrollRect" or ("m_Viewport" in tt and "m_Content" in tt):
                        sr_d: dict[str, Any] = {
                            "horizontal": bool(tt.get("m_Horizontal", False)),
                            "vertical": bool(tt.get("m_Vertical", True)),
                            "movement_type": int(tt.get("m_MovementType", 1)),
                        }
                        node["scroll_rect"] = sr_d
                        for src_k, dst_k in [("m_Viewport", "viewport"), ("m_Content", "content"), ("m_HorizontalScrollbar", "h_bar"), ("m_VerticalScrollbar", "v_bar")]:
                            tg = _pptr_to_go(sfn, tt.get(src_k))
                            if tg is not None:
                                pending_widget_refs.append((sr_d, dst_k, tg))

                    # 13. Slider (v3: with fill_rect & handle_rect!)
                    elif sc_short == "Slider" or ("m_Value" in tt and "m_MinValue" in tt and "m_MaxValue" in tt):
                        sl_d: dict[str, Any] = {
                            "min": float(tt.get("m_MinValue", 0.0)),
                            "max": float(tt.get("m_MaxValue", 1.0)),
                            "value": float(tt.get("m_Value", 0.0)),
                            "whole": bool(tt.get("m_WholeNumbers", False)),
                            "direction": int(tt.get("m_Direction", 0)),
                        }
                        node["slider"] = sl_d
                        for src_k, dst_k in [("m_FillRect", "fill_rect"), ("m_HandleRect", "handle_rect")]:
                            tg = _pptr_to_go(sfn, tt.get(src_k))
                            if tg is not None:
                                pending_widget_refs.append((sl_d, dst_k, tg))

                    # 13b. Toggle (v3)
                    elif sc_short == "Toggle" or ("m_IsOn" in tt and "graphic" in tt):
                        tg_d: dict[str, Any] = {
                            "is_on": bool(tt.get("m_IsOn", False)),
                            "interactable": bool(tt.get("m_Interactable", True)),
                        }
                        node["toggle"] = tg_d
                        g_go = _pptr_to_go(sfn, tt.get("graphic"))
                        if g_go is not None:
                            pending_widget_refs.append((tg_d, "graphic", g_go))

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

                    # 17. Kefir UI State Machine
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

                    # 18. Custom C# Controller MonoBehaviour -> extract serialized field bindings!
                    elif sc_short:
                        scripts_list.append(sc_short)
                        if sc_short not in STANDARD_UI_SCRIPTS:
                            mb_fields = _extract_raw_mb_fields(sf, sfn, tt)
                            if mb_fields:
                                raw_bindings.append({
                                    "script": sc_short,
                                    "node_path": node_path,
                                    "fields": mb_fields,
                                })

        if scripts_list:
            seen_s: set[str] = set()
            dedup_s = [s for s in scripts_list if not (s in seen_s or seen_s.add(s))]
            node["scripts"] = dedup_s

        children: list[dict[str, Any]] = []
        for ch_ref in getattr(rd, "m_Children", []) or []:
            cfid, cpid = _pptr_id(ch_ref)
            if cfid == 0 and (sfn, cpid) in rts:
                ch_n = build_node(
                    (sfn, cpid), node_path, go_pid_to_path,
                    state_comps_raw, state_groups_raw, raw_bindings,
                    pending_widget_refs, depth + 1,
                )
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
        raw_bindings: list[dict[str, Any]] = []
        pending_widget_refs: list[tuple[dict[str, Any], str, tuple[str, int]]] = []

        tree = build_node(
            rk, "", go_pid_to_path, state_comps_raw,
            state_groups_raw, raw_bindings, pending_widget_refs, 0,
        )
        if tree is None:
            continue
        if "children" not in tree and not any(k in tree for k in ("image", "text", "button", "canvas", "raw_image")):
            continue

        # Resolve deferred widget references (ScrollRect viewport/content, Slider fill/handle, Toggle graphic)
        for target_dict, field_key, go_key in pending_widget_refs:
            rp = go_pid_to_path.get(go_key, "")
            if rp:
                target_dict[field_key] = rp

        # Resolve Kefir StateGroups
        if state_groups_raw or state_comps_raw:
            resolved_groups: list[dict[str, Any]] = []
            for sfn, sg in state_groups_raw:
                elem_list: list[dict[str, Any]] = []
                for epid in sg["elem_pids"]:
                    ec = state_comps_raw.get((sfn, epid))
                    if ec is None:
                        continue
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

        # Resolve C# MonoBehaviour controller bindings!
        if raw_bindings:
            resolved_bindings: dict[str, dict[str, Any]] = {}
            script_counts: dict[str, int] = {}
            for rb in raw_bindings:
                sc = rb["script"]
                npath = rb["node_path"]
                fields_out: dict[str, Any] = {}
                for fname, raw_v in rb["fields"].items():
                    kind = raw_v[0]
                    if kind == "scalar":
                        fields_out[fname] = {"t": "scalar", "v": raw_v[1]}
                    elif kind == "pptr":
                        _, sfn, sf, pptr = raw_v
                        tg = _pptr_to_go(sfn, pptr)
                        if tg is not None and tg in go_pid_to_path:
                            fields_out[fname] = {"t": "node", "v": go_pid_to_path[tg]}
                        else:
                            rk_str = _resolve_ref_key(sf, pptr, local_names)
                            if rk_str:
                                fields_out[fname] = {"t": "asset", "v": rk_str}
                    elif kind == "pptr_list":
                        _, sfn, sf, plist = raw_v
                        node_paths: list[str] = []
                        asset_keys: list[str] = []
                        for pptr in plist:
                            tg = _pptr_to_go(sfn, pptr)
                            if tg is not None and tg in go_pid_to_path:
                                node_paths.append(go_pid_to_path[tg])
                            else:
                                rk_str = _resolve_ref_key(sf, pptr, local_names)
                                if rk_str:
                                    asset_keys.append(rk_str)
                        if node_paths:
                            fields_out[fname] = {"t": "node_list", "v": node_paths}
                        elif asset_keys:
                            fields_out[fname] = {"t": "asset_list", "v": asset_keys}
                if fields_out:
                    idx = script_counts.get(sc, 0)
                    script_counts[sc] = idx + 1
                    bkey = sc if idx == 0 else f"{npath}#{sc}"
                    resolved_bindings[bkey] = {"script": sc, "node": npath, "fields": fields_out}
            if resolved_bindings:
                tree["bindings"] = resolved_bindings

        base_nm = tree["name"]
        cnt = seen_names.get(base_nm, 0)
        seen_names[base_nm] = cnt + 1
        key = f"{bundle_name[:-7]}/{base_nm}" if cnt == 0 else f"{bundle_name[:-7]}/{base_nm}_{cnt}"
        out.append((key, tree))
    return out
