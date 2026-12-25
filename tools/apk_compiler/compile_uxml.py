"""Extracts all Unity 6 UI Toolkit (VisualTreeAsset .uxml + StyleSheet .uss) screens from APK.

Decodes UnityEngine.UIElements.StyleSheets.StylePropertyId, StyleValueType, StyleValueKeyword,
SerializeReference m_VisualTree graphs, TemplateAsset inclusions, and Sprite/Texture asset refs
into compact JSON trees stored in packs/ui.ldoepak under `uxml/<Name>`.
"""
from __future__ import annotations

import json
import zipfile
from pathlib import Path
from typing import Any

# Exact Unity 6000.3.29f1 UnityEngine.UIElements.StyleSheets.StylePropertyId
STYLE_PROP_ID: dict[int, str] = {
    131072: "align-content",
    131073: "align-items",
    131074: "align-self",
    262144: "all",
    131075: "aspect-ratio",
    458752: "background-color",
    458753: "background-image",
    262145: "background-position",
    458754: "background-position-x",
    458755: "background-position-y",
    458756: "background-repeat",
    458757: "background-size",
    458758: "border-bottom-color",
    458759: "border-bottom-left-radius",
    458760: "border-bottom-right-radius",
    131076: "border-bottom-width",
    262146: "border-color",
    458761: "border-left-color",
    131077: "border-left-width",
    262147: "border-radius",
    458762: "border-right-color",
    131078: "border-right-width",
    458763: "border-top-color",
    458764: "border-top-left-radius",
    458765: "border-top-right-radius",
    131079: "border-top-width",
    262148: "border-width",
    131080: "bottom",
    65536: "color",
    196608: "cursor",
    131081: "display",
    458766: "filter",
    262149: "flex",
    131082: "flex-basis",
    131083: "flex-direction",
    131084: "flex-grow",
    131085: "flex-shrink",
    131086: "flex-wrap",
    65537: "font-size",
    131087: "height",
    131088: "justify-content",
    131089: "left",
    65538: "letter-spacing",
    262150: "margin",
    131090: "margin-bottom",
    131091: "margin-left",
    131092: "margin-right",
    131093: "margin-top",
    131094: "max-height",
    131095: "max-width",
    131096: "min-height",
    131097: "min-width",
    458767: "opacity",
    458768: "overflow",
    262151: "padding",
    131098: "padding-bottom",
    131099: "padding-left",
    131100: "padding-right",
    131101: "padding-top",
    131102: "position",
    131103: "right",
    327680: "rotate",
    327681: "scale",
    196609: "text-overflow",
    65539: "text-shadow",
    131104: "top",
    327682: "transform-origin",
    327683: "translate",
    196610: "-unity-background-image-tint-color",
    262153: "-unity-background-scale-mode",
    65541: "-unity-font",
    65542: "-unity-font-definition",
    65543: "-unity-font-style",
    196612: "-unity-slice-bottom",
    196613: "-unity-slice-left",
    196614: "-unity-slice-right",
    196615: "-unity-slice-scale",
    196616: "-unity-slice-top",
    196617: "-unity-slice-type",
    65546: "-unity-text-align",
    65549: "-unity-text-outline-color",
    65550: "-unity-text-outline-width",
    65551: "visibility",
    65552: "white-space",
    131105: "width",
    65553: "word-spacing",
}

STYLE_KEYWORDS: dict[int, str] = {
    0: "inherit",
    1: "initial",
    2: "auto",
    3: "unset",
    4: "true",
    5: "false",
    6: "none",
    7: "cover",
    8: "contain",
}

DIM_UNITS: dict[int, str] = {
    0: "",
    1: "px",
    2: "%",
    3: "deg",
    4: "grad",
    5: "rad",
    6: "turn",
}


def _resolve_pptr(sf: Any, pptr: Any) -> str:
    if not isinstance(pptr, dict):
        return ""
    fid = int(pptr.get("m_FileID", 0) or 0)
    pid = int(pptr.get("m_PathID", 0) or 0)
    if pid == 0:
        return ""
    if fid == 0:
        return f"{sf.name}:{pid}"
    exts = getattr(sf, "externals", [])
    if fid - 1 < len(exts):
        return f"{exts[fid - 1].path.split('/')[-1]}:{pid}"
    return ""


def _decode_style_value(sf: Any, ss: dict[str, Any], vh: dict[str, Any]) -> Any:
    vt = int(vh.get("m_ValueType", 0))
    vi = int(vh.get("valueIndex", 0))
    if vt == 1:  # Keyword
        return {"kw": STYLE_KEYWORDS.get(vi, str(vi))}
    if vt == 2:  # Float
        flts = ss.get("floats", [])
        return round(float(flts[vi]), 4) if 0 <= vi < len(flts) else 0.0
    if vt == 3:  # Dimension
        dims = ss.get("dimensions", [])
        if 0 <= vi < len(dims):
            d = dims[vi]
            return {"v": round(float(d.get("value", 0.0)), 4), "u": DIM_UNITS.get(int(d.get("unit", 1)), "px")}
        return {"v": 0.0, "u": "px"}
    if vt == 4:  # Color
        cols = ss.get("colors", [])
        if 0 <= vi < len(cols):
            c = cols[vi]
            return [round(float(c.get("r", 1)), 4), round(float(c.get("g", 1)), 4), round(float(c.get("b", 1)), 4), round(float(c.get("a", 1)), 4)]
        return [1.0, 1.0, 1.0, 1.0]
    if vt in (5, 7, 8, 9):  # ResourcePath, Enum, Variable, String
        strs = ss.get("strings", [])
        return str(strs[vi]) if 0 <= vi < len(strs) else ""
    if vt == 6:  # AssetReference
        assets = ss.get("assets", [])
        if 0 <= vi < len(assets):
            return {"asset": _resolve_pptr(sf, assets[vi])}
        return {"asset": ""}
    return None


def decode_stylesheet(sf: Any, tt: dict[str, Any]) -> dict[str, Any]:
    rules_out: list[dict[str, Any]] = []
    for r in tt.get("m_Rules", []) or []:
        props: dict[str, Any] = {}
        for p in r.get("m_Properties", []) or []:
            pid = int(p.get("m_Id", 0))
            pname = STYLE_PROP_ID.get(pid) or str(p.get("m_CustomName", "") or f"prop_{pid}")
            vals = [_decode_style_value(sf, tt, vh) for vh in (p.get("m_Values", []) or [])]
            if not vals:
                continue
            props[pname] = vals[0] if len(vals) == 1 else vals
        sels_out: list[dict[str, Any]] = []
        for cs in r.get("m_ComplexSelectors", []) or []:
            chain: list[dict[str, Any]] = []
            for sel in cs.get("m_Selectors", []) or []:
                parts = []
                for pt in sel.get("m_Parts", []) or []:
                    # StyleSelectorType: 1=Wildcard, 2=Type, 3=Class, 4=PseudoClass, 5=RecursivePseudoClass, 6=ID
                    parts.append({"t": int(pt.get("m_Type", 0)), "v": str(pt.get("m_Value", ""))})
                chain.append({"rel": int(sel.get("m_PreviousRelationship", 0)), "parts": parts})
            sels_out.append({"spec": int(cs.get("m_Specificity", 0)), "chain": chain})
        rules_out.append({"selectors": sels_out, "props": props})
    return {"name": str(tt.get("m_Name", "")), "rules": rules_out}


def decode_vta(sf: Any, tt: dict[str, Any], sheets_by_pid: dict[int, dict[str, Any]]) -> dict[str, Any]:
    name = str(tt.get("m_Name", "UxmlView"))
    ref_map: dict[int, dict[str, Any]] = {}
    for r in (tt.get("references", {}) or {}).get("RefIds", []) or []:
        rid = int(r.get("rid", -2))
        if rid >= 0:
            ref_map[rid] = r

    # Inline stylesheet rules indexed by m_RuleIndex
    inline_pid = int((tt.get("inlineSheet") or {}).get("m_PathID", 0) or 0)
    inline_rules = (sheets_by_pid.get(inline_pid, {}) or {}).get("rules", [])

    # Map uxmlAssetId -> serialized data dict (name, text, etc.)
    sdata_by_id: dict[int, dict[str, Any]] = {}
    for r in ref_map.values():
        cls = str((r.get("type") or {}).get("class", ""))
        d = r.get("data") or {}
        if "UxmlSerializedData" in cls and "uxmlAssetId" in d:
            sdata_by_id[int(d["uxmlAssetId"])] = d

    # Resolve m_AssetEntries by path -> canonical sprite/tex key
    asset_entries: dict[str, str] = {}
    for ae in tt.get("m_AssetEntries", []) or []:
        ap = str(ae.get("m_Path", ""))
        ak = _resolve_pptr(sf, ae.get("m_AssetReference"))
        if ap and ak:
            asset_entries[ap] = ak

    # Map alias -> template name
    usings: dict[str, str] = {}
    for u in tt.get("m_Usings", []) or []:
        al = str(u.get("alias", ""))
        if al:
            usings[al] = al

    def build_elem(rid: int, depth: int = 0) -> dict[str, Any] | None:
        if depth > 40 or rid not in ref_map:
            return None
        r = ref_map[rid]
        cls_name = str((r.get("type") or {}).get("class", ""))
        d = r.get("data") or {}
        if cls_name not in ("VisualElementAsset", "TemplateAsset"):
            return None
        full_type = str(d.get("m_FullTypeName", "UnityEngine.UIElements.VisualElement"))
        short_type = full_type.rsplit(".", 1)[-1]
        ve_id = int(d.get("m_Id", 0))
        sd = sdata_by_id.get(ve_id, {})

        props: dict[str, str] = {}
        for p in d.get("m_Properties", []) or []:
            if isinstance(p, dict) and p.get("name"):
                props[str(p["name"])] = str(p.get("value", ""))

        el_name = str(props.get("name", "") or sd.get("name", "") or short_type)
        classes: list[str] = list(d.get("m_Classes", []) or [])
        if props.get("class"):
            for c in props["class"].split():
                if c and c not in classes:
                    classes.append(c)

        node: dict[str, Any] = {
            "type": short_type,
            "name": el_name,
        }
        if classes:
            node["classes"] = classes
        if props.get("text") or sd.get("text"):
            node["text"] = str(props.get("text", "") or sd.get("text", ""))
        if cls_name == "TemplateAsset":
            tpl = str(d.get("m_TemplateAlias", "") or props.get("template", ""))
            if tpl:
                node["template"] = usings.get(tpl, tpl)
        if props.get("source") and props["source"] in asset_entries:
            node["source_asset"] = asset_entries[props["source"]]

        ridx = int(d.get("m_RuleIndex", -1))
        if 0 <= ridx < len(inline_rules):
            ip = inline_rules[ridx].get("props", {})
            if ip:
                node["inline_style"] = ip

        children = []
        for ch_ref in d.get("m_Children", []) or []:
            ch_rid = int(ch_ref.get("rid", -2))
            ch_n = build_elem(ch_rid, depth + 1)
            if ch_n is not None:
                children.append(ch_n)
        if children:
            node["children"] = children
        return node

    root_rid = int((tt.get("m_VisualTree") or {}).get("rid", -2))
    root_node = build_elem(root_rid, 0)
    if root_node is None:
        return {}
    return {
        "kind": "uxml",
        "name": name,
        "root": root_node,
        "usings": sorted(usings.keys()),
        "assets": asset_entries,
    }


def extract_all_uxml(apk_path: Path, bundle_containers_path: Path) -> list[tuple[str, str, bytes]]:
    """Extracts every UI Toolkit VisualTreeAsset + paired StyleSheet from APK."""
    import UnityPy
    UnityPy.config.FALLBACK_UNITY_VERSION = "6000.3.29f1"

    bc = json.loads(bundle_containers_path.read_text(encoding="utf-8"))
    uxml_bundles: dict[str, list[str]] = {}
    uss_bundles: dict[str, list[str]] = {}
    for asset_path, bname in bc.items():
        al = asset_path.lower()
        if al.endswith(".uxml"):
            uxml_bundles.setdefault(bname, []).append(asset_path)
        elif al.endswith(".uss"):
            uss_bundles.setdefault(bname, []).append(asset_path)

    all_sheets_by_name: dict[str, dict[str, Any]] = {}
    out: list[tuple[str, str, bytes]] = []

    with zipfile.ZipFile(apk_path, "r") as zf:
        entry_by_bname = {n.split("/")[-1]: n for n in zf.namelist() if n.endswith(".bundle")}

        # Pass 1: decode standalone StyleSheet bundles (.uss)
        for bname in sorted(uss_bundles.keys()):
            ent = entry_by_bname.get(bname)
            if not ent:
                continue
            env = UnityPy.load(zf.read(ent))
            for o in env.objects:
                if o.type.name != "MonoBehaviour":
                    continue
                try:
                    tt = o.read_typetree()
                except Exception:
                    continue
                if "m_Rules" in tt and len(tt.get("m_Rules") or []) > 0:
                    ds = decode_stylesheet(o.assets_file, tt)
                    if ds["name"]:
                        all_sheets_by_name[ds["name"]] = ds

        # Pass 2: decode all VisualTreeAsset bundles (.uxml) and attach matching + embedded StyleSheets
        for bname in sorted(uxml_bundles.keys()):
            ent = entry_by_bname.get(bname)
            if not ent:
                continue
            env = UnityPy.load(zf.read(ent))
            local_sheets_by_pid: dict[int, dict[str, Any]] = {}
            local_named_sheets: list[dict[str, Any]] = []
            vtas: list[tuple[Any, dict[str, Any]]] = []
            for o in env.objects:
                if o.type.name != "MonoBehaviour":
                    continue
                try:
                    tt = o.read_typetree()
                except Exception:
                    continue
                if "m_Rules" in tt:
                    ds = decode_stylesheet(o.assets_file, tt)
                    local_sheets_by_pid[o.path_id] = ds
                    if ds["name"] and ds["name"] != "inlineStyle" and ds["rules"]:
                        local_named_sheets.append(ds)
                elif "m_VisualTree" in tt and "references" in tt:
                    vtas.append((o.assets_file, tt))

            # Match standalone .uss by folder/name stem
            matched_sheets: list[dict[str, Any]] = list(local_named_sheets)
            seen_s = {s["name"] for s in matched_sheets}
            for ap in uxml_bundles[bname]:
                folder = Path(ap).parent.name.lower()
                stem = Path(ap).stem.lower()
                for sn, sd in all_sheets_by_name.items():
                    snl = sn.lower()
                    if sn not in seen_s and (snl == stem or snl == folder or folder in snl or snl in stem):
                        matched_sheets.append(sd)
                        seen_s.add(sn)

            for sf, tt in vtas:
                vta_doc = decode_vta(sf, tt, local_sheets_by_pid)
                if not vta_doc:
                    continue
                vta_doc["stylesheets"] = matched_sheets
                nm = vta_doc["name"]
                key = f"uxml/{nm}"
                out.append((key, nm, json.dumps(vta_doc, separators=(",", ":")).encode("utf-8")))

    return out
