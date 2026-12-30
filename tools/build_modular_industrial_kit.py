"""
Builds a complete, 100% original legal modular industrial building 3D kit in Blender 2.82,
bakes 2K Cycles PBR textures (Albedo with weathered concrete/rust/grime/edge-wear, Tangent Normal,
Unity URP MetallicSmoothness, and raytraced Ambient Occlusion) across 4 clean packed sheets,
exports individual modular FBX assets for Unity, and renders isometric Cycles beauty previews.

Usage:
  /Applications/Blender.app/Contents/MacOS/Blender -b --python tools/build_modular_industrial_kit.py
"""

import math
import os
import struct
import sys
import time
import zlib
import bpy
import bmesh
import numpy as np
from mathutils import Vector, Matrix, Euler


def write_rgba_png(filepath, rgba_float_hwc):
    """Fast stdlib PNG writer for HxWx4 float [0..1] array (top-down flip for Blender bottom-up buffers)."""
    h, w, _ = rgba_float_hwc.shape
    u8 = np.clip(rgba_float_hwc * 255.0 + 0.5, 0, 255).astype(np.uint8)
    u8 = np.flipud(u8)  # Blender image buffer row 0 is bottom; PNG row 0 is top
    raw = b"".join(b"\x00" + u8[y].tobytes() for y in range(h))

    def chunk(tag, data):
        return struct.pack("!I", len(data)) + tag + data + struct.pack("!I", zlib.crc32(tag + data) & 0xFFFFFFFF)

    ihdr = struct.pack("!IIBBBBB", w, h, 8, 6, 0, 0, 0)
    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", ihdr) + chunk(b"IDAT", zlib.compress(raw, 6)) + chunk(b"IEND", b"")
    with open(filepath, "wb") as f:
        f.write(png)

REPO_ROOT = "/Users/nik/Desktop/AI-Projects/ldoe"
OUT_KIT_DIR = os.path.join(REPO_ROOT, "unity_client/Assets/Resources/ArcDrones/ModularKit")
PREVIEW_DIR = "/Users/nik/.gemini/antigravity/brain/d6d717cb-4834-4892-a4d6-4eeebf6854af"

BAY = 2.40
WALL_H = 3.60
WALL_T = 0.42
TEX_RES = 2048

os.makedirs(OUT_KIT_DIR, exist_ok=True)


def clear_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = 'METRIC'
    scene.unit_settings.scale_length = 1.0


def setup_cycles(samples=8):
    scene = bpy.context.scene
    scene.render.engine = 'CYCLES'
    scene.cycles.device = 'CPU'
    scene.cycles.samples = samples
    scene.cycles.use_adaptive_sampling = False
    scene.cycles.max_bounces = 4
    scene.cycles.diffuse_bounces = 2
    scene.cycles.glossy_bounces = 2
    scene.cycles.transmission_bounces = 2
    scene.cycles.transparent_max_bounces = 2
    scene.cycles.ao_bounces = 2
    if scene.world is None:
        w = bpy.data.worlds.new("World")
        scene.world = w
    scene.world.light_settings.use_ambient_occlusion = True
    scene.world.light_settings.distance = 1.35


# ==============================================================================
# BMESH ARCHITECTURAL PRIMITIVE HELPERS
# ==============================================================================

def bm_box(bm, center, size, mat_idx=0, rot_euler=None, bevel=0.0, bevel_segs=1):
    """Create a box in bmesh, optionally beveled and rotated."""
    cx, cy, cz = center
    sx, sy, sz = size
    m = Matrix.Translation((cx, cy, cz))
    if rot_euler is not None:
        m = m @ Euler(rot_euler, 'XYZ').to_matrix().to_4x4()
    m = m @ Matrix.Diagonal((sx, sy, sz, 1.0))
    ret = bmesh.ops.create_cube(bm, size=1.0, matrix=m)
    verts = ret['verts']
    vset = set(verts)
    faces = [f for f in bm.faces if all(v in vset for v in f.verts)]
    for f in faces:
        f.material_index = mat_idx
        f.smooth = False
    if bevel > 0.0:
        edges = [e for e in bm.edges if e.verts[0] in vset and e.verts[1] in vset]
        b_ret = bmesh.ops.bevel(
            bm,
            geom=edges,
            offset=bevel,
            offset_type='OFFSET',
            segments=bevel_segs,
            profile=0.5,
            vertex_only=False,
            clamp_overlap=True,
            material=mat_idx,
        )
        for f in b_ret.get('faces', []):
            f.material_index = mat_idx
            f.smooth = bevel_segs > 1
    return verts


def bm_chamfer_prism(bm, center, sx, sy, sz, chamfer, mat_idx=0):
    """Vertical octagonal-chamfered concrete column/pilaster (no razor-sharp 90deg corners)."""
    cx, cy, cz = center
    hx, hy = sx * 0.5, sy * 0.5
    c = min(chamfer, hx * 0.45, hy * 0.45)
    pts2d = [
        (-hx + c, -hy), (hx - c, -hy),
        (hx, -hy + c), (hx, hy - c),
        (hx - c, hy), (-hx + c, hy),
        (-hx, hy - c), (-hx, -hy + c),
    ]
    z0 = cz - sz * 0.5
    z1 = cz + sz * 0.5
    bot = [bm.verts.new((cx + px, cy + py, z0)) for px, py in pts2d]
    top = [bm.verts.new((cx + px, cy + py, z1)) for px, py in pts2d]
    n = len(pts2d)
    f_bot = bm.faces.new(list(reversed(bot)))
    f_top = bm.faces.new(top)
    f_bot.material_index = mat_idx
    f_top.material_index = mat_idx
    for i in range(n):
        j = (i + 1) % n
        f = bm.faces.new([bot[i], bot[j], top[j], top[i]])
        f.material_index = mat_idx
        f.smooth = False


def bm_cylinder(bm, center, radius, depth, segments=10, mat_idx=0, rot_euler=None, smooth=True):
    m = Matrix.Translation(center)
    if rot_euler is not None:
        m = m @ Euler(rot_euler, 'XYZ').to_matrix().to_4x4()
    ret = bmesh.ops.create_cone(
        bm,
        cap_ends=True,
        cap_tris=False,
        segments=segments,
        diameter1=radius,
        diameter2=radius,
        depth=depth,
        matrix=m,
    )
    vset = set(ret['verts'])
    for f in bm.faces:
        if all(v in vset for v in f.verts):
            f.material_index = mat_idx
            f.smooth = smooth and (len(f.verts) == 4)


def bm_tapered_buttress(bm, x_center, y_dir, width, bot_depth, top_depth, z0, z1, mat_idx=0):
    """Tapered precast concrete buttress rib projecting along y_dir (+1 or -1)."""
    hw = width * 0.5
    y0 = 0.0
    yb = y_dir * bot_depth
    yt = y_dir * top_depth
    if y_dir > 0:
        pts_b = [(x_center - hw, y0, z0), (x_center + hw, y0, z0), (x_center + hw, yb, z0), (x_center - hw, yb, z0)]
        pts_t = [(x_center - hw, y0, z1), (x_center + hw, y0, z1), (x_center + hw, yt, z1), (x_center - hw, yt, z1)]
    else:
        pts_b = [(x_center - hw, yb, z0), (x_center + hw, yb, z0), (x_center + hw, y0, z0), (x_center - hw, y0, z0)]
        pts_t = [(x_center - hw, yt, z1), (x_center + hw, yt, z1), (x_center + hw, y0, z1), (x_center - hw, y0, z1)]
    vb = [bm.verts.new(p) for p in pts_b]
    vt = [bm.verts.new(p) for p in pts_t]
    bm.faces.new(list(reversed(vb))).material_index = mat_idx
    bm.faces.new(vt).material_index = mat_idx
    for i in range(4):
        j = (i + 1) % 4
        f = bm.faces.new([vb[i], vb[j], vt[j], vt[i]])
        f.material_index = mat_idx
        f.smooth = False


def bm_ibeam(bm, center, length, height, width, axis='X', mat_idx=0):
    """Real profiled steel I-beam (top flange, bottom flange, central web)."""
    cx, cy, cz = center
    flange_t = height * 0.16
    web_t = width * 0.22
    if axis == 'X':
        bm_box(bm, (cx, cy, cz + height * 0.5 - flange_t * 0.5), (length, width, flange_t), mat_idx)
        bm_box(bm, (cx, cy, cz - height * 0.5 + flange_t * 0.5), (length, width, flange_t), mat_idx)
        bm_box(bm, (cx, cy, cz), (length, web_t, height - flange_t * 1.9), mat_idx)
    elif axis == 'Y':
        bm_box(bm, (cx, cy, cz + height * 0.5 - flange_t * 0.5), (width, length, flange_t), mat_idx)
        bm_box(bm, (cx, cy, cz - height * 0.5 + flange_t * 0.5), (width, length, flange_t), mat_idx)
        bm_box(bm, (cx, cy, cz), (web_t, length, height - flange_t * 1.9), mat_idx)
    else:  # 'Z' vertical column I-beam
        bm_box(bm, (cx, cy + width * 0.5 - flange_t * 0.5, cz), (height, flange_t, length), mat_idx)
        bm_box(bm, (cx, cy - width * 0.5 + flange_t * 0.5, cz), (height, flange_t, length), mat_idx)
        bm_box(bm, (cx, cy, cz), (web_t, width - flange_t * 1.9, length), mat_idx)


def finalize_object(name, bm, materials):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name + "_Mesh")
    bm.to_mesh(mesh)
    bm.free()
    mesh.use_auto_smooth = True
    mesh.auto_smooth_angle = math.radians(38.0)
    for m in materials:
        mesh.materials.append(m)
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    return obj


# ==============================================================================
# PROCEDURAL 3D CYCLES PBR MATERIAL LIBRARY (ZERO UV SEAMS, BAKED TO 2K MAPS)
# Indices:
#   0 = ConcretePanel (main precast sunlit warm concrete, formwork, bottom grime)
#   1 = ConcreteTrim  (lighter dusty concrete sills, columns, copings, chipping)
#   2 = SteelWeathered (slate-gunmetal industrial steel + burnt rust pockets)
#   3 = MetalCorrugated (galvanized weathered standing-seam roof / canopy metal)
#   4 = IndustrialGlass (dusty dark blue-green wire-reinforced factory glass)
#   5 = PaintedAccent (chipped weathered muted ochre/olive industrial paint)
#   6 = LampGlow (warm muted amber frosted bulkhead glass)
# ==============================================================================

def create_procedural_materials():
    mats = []

    def new_mat(name):
        m = bpy.data.materials.new(name)
        m.use_nodes = True
        nt = m.node_tree
        nt.nodes.clear()
        out = nt.nodes.new('ShaderNodeOutputMaterial')
        out.location = (900, 0)
        bsdf = nt.nodes.new('ShaderNodeBsdfPrincipled')
        bsdf.location = (550, 0)
        nt.links.new(bsdf.outputs['BSDF'], out.inputs['Surface'])
        tc = nt.nodes.new('ShaderNodeTexCoord')
        tc.location = (-900, 0)
        sep = nt.nodes.new('ShaderNodeSeparateXYZ')
        sep.location = (-680, -280)
        nt.links.new(tc.outputs['Object'], sep.inputs['Vector'])
        ao = nt.nodes.new('ShaderNodeAmbientOcclusion')
        ao.samples = 6
        ao.inputs['Distance'].default_value = 0.75
        ao.location = (-450, 320)
        geom = nt.nodes.new('ShaderNodeNewGeometry')
        geom.location = (-680, 460)
        return m, nt, bsdf, tc, sep, ao, geom

    def build_concrete_mat(name, base_light, base_dark, grime_col, edge_col, scale_macro, bump_str, rough_lo, rough_hi):
        m, nt, bsdf, tc, sep, ao, geom = new_mat(name)

        # 3D Multi-scale concrete aggregate + weathering streaks (Object coords = zero UV seams)
        n_macro = nt.nodes.new('ShaderNodeTexNoise')
        n_macro.inputs['Scale'].default_value = scale_macro
        n_macro.inputs['Detail'].default_value = 8.0
        nt.links.new(tc.outputs['Object'], n_macro.inputs['Vector'])

        # Vertical rain streak noise (stretched Z)
        map_streak = nt.nodes.new('ShaderNodeMapping')
        map_streak.inputs['Scale'].default_value = (4.2, 4.2, 0.48)
        nt.links.new(tc.outputs['Object'], map_streak.inputs['Vector'])
        n_streak = nt.nodes.new('ShaderNodeTexNoise')
        n_streak.inputs['Scale'].default_value = 2.4
        n_streak.inputs['Detail'].default_value = 6.0
        nt.links.new(map_streak.outputs['Vector'], n_streak.inputs['Vector'])

        # Fine concrete grain & aggregate pores
        n_fine = nt.nodes.new('ShaderNodeTexNoise')
        n_fine.inputs['Scale'].default_value = 34.0
        n_fine.inputs['Detail'].default_value = 10.0
        nt.links.new(tc.outputs['Object'], n_fine.inputs['Vector'])

        # Subtle horizontal concrete formwork planks (rotate Z -> X for 2.82 Wave bands)
        map_fw = nt.nodes.new('ShaderNodeMapping')
        map_fw.inputs['Rotation'].default_value = (0.0, math.pi * 0.5, 0.0)
        nt.links.new(tc.outputs['Object'], map_fw.inputs['Vector'])
        wave_fw = nt.nodes.new('ShaderNodeTexWave')
        wave_fw.wave_type = 'BANDS'
        wave_fw.inputs['Scale'].default_value = 1.65
        wave_fw.inputs['Distortion'].default_value = 0.65
        wave_fw.inputs['Detail'].default_value = 3.0
        nt.links.new(map_fw.outputs['Vector'], wave_fw.inputs['Vector'])

        # Base concrete mottled color (stretch 2.82 noise [0.30..0.70] -> full contrast!)
        cr_macro = nt.nodes.new('ShaderNodeValToRGB')
        cr_macro.color_ramp.elements[0].position = 0.30
        cr_macro.color_ramp.elements[0].color = (0.0, 0.0, 0.0, 1.0)
        cr_macro.color_ramp.elements[1].position = 0.70
        cr_macro.color_ramp.elements[1].color = (1.0, 1.0, 1.0, 1.0)
        nt.links.new(n_macro.outputs['Fac'], cr_macro.inputs['Fac'])

        mix_base = nt.nodes.new('ShaderNodeMixRGB')
        mix_base.inputs['Color1'].default_value = base_dark
        mix_base.inputs['Color2'].default_value = base_light
        nt.links.new(cr_macro.outputs['Color'], mix_base.inputs['Fac'])

        # Concrete hairline cracks via 3D Voronoi DISTANCE_TO_EDGE
        vor_crack = nt.nodes.new('ShaderNodeTexVoronoi')
        vor_crack.feature = 'DISTANCE_TO_EDGE'
        vor_crack.inputs['Scale'].default_value = 2.8
        nt.links.new(tc.outputs['Object'], vor_crack.inputs['Vector'])

        cr_crack = nt.nodes.new('ShaderNodeValToRGB')
        cr_crack.color_ramp.elements[0].position = 0.008
        cr_crack.color_ramp.elements[0].color = (0.48, 0.46, 0.43, 1.0)
        cr_crack.color_ramp.elements[1].position = 0.045
        cr_crack.color_ramp.elements[1].color = (1.0, 1.0, 1.0, 1.0)
        nt.links.new(vor_crack.outputs['Distance'], cr_crack.inputs['Fac'])

        mul_crack = nt.nodes.new('ShaderNodeMixRGB')
        mul_crack.blend_type = 'MULTIPLY'
        mul_crack.inputs['Fac'].default_value = 0.65
        nt.links.new(mix_base.outputs['Color'], mul_crack.inputs['Color1'])
        nt.links.new(cr_crack.outputs['Color'], mul_crack.inputs['Color2'])

        # Mix subtle formwork bands
        cr_fw = nt.nodes.new('ShaderNodeValToRGB')
        cr_fw.color_ramp.elements[0].position = 0.0
        cr_fw.color_ramp.elements[0].color = (0.76, 0.74, 0.70, 1.0)
        cr_fw.color_ramp.elements[1].position = 0.16
        cr_fw.color_ramp.elements[1].color = (1.0, 1.0, 1.0, 1.0)
        nt.links.new(wave_fw.outputs['Fac'], cr_fw.inputs['Fac'])

        mul_fw = nt.nodes.new('ShaderNodeMixRGB')
        mul_fw.blend_type = 'MULTIPLY'
        mul_fw.inputs['Fac'].default_value = 0.75
        nt.links.new(mul_crack.outputs['Color'], mul_fw.inputs['Color1'])
        nt.links.new(cr_fw.outputs['Color'], mul_fw.inputs['Color2'])

        # Rain streaks darkening (stretched contrast)
        cr_str = nt.nodes.new('ShaderNodeValToRGB')
        cr_str.color_ramp.elements[0].position = 0.36
        cr_str.color_ramp.elements[0].color = (0.62, 0.59, 0.54, 1.0)
        cr_str.color_ramp.elements[1].position = 0.62
        cr_str.color_ramp.elements[1].color = (1.0, 1.0, 1.0, 1.0)
        nt.links.new(n_streak.outputs['Fac'], cr_str.inputs['Fac'])

        mul_str = nt.nodes.new('ShaderNodeMixRGB')
        mul_str.blend_type = 'MULTIPLY'
        mul_str.inputs['Fac'].default_value = 0.70
        nt.links.new(mul_fw.outputs['Color'], mul_str.inputs['Color1'])
        nt.links.new(cr_str.outputs['Color'], mul_str.inputs['Color2'])

        # Ground splash / bottom dirt gradient (z = 0.0 .. 0.85m)
        mr_z = nt.nodes.new('ShaderNodeMapRange')
        mr_z.inputs['From Min'].default_value = 0.0
        mr_z.inputs['From Max'].default_value = 0.85
        mr_z.inputs['To Min'].default_value = 0.68
        mr_z.inputs['To Max'].default_value = 0.0
        mr_z.clamp = True
        nt.links.new(sep.outputs['Z'], mr_z.inputs['Value'])

        mix_ground = nt.nodes.new('ShaderNodeMixRGB')
        mix_ground.inputs['Color2'].default_value = grime_col
        nt.links.new(mr_z.outputs['Result'], mix_ground.inputs['Fac'])
        nt.links.new(mul_str.outputs['Color'], mix_ground.inputs['Color1'])

        # Crevice AO dirt darkening baked straight into albedo
        cr_ao = nt.nodes.new('ShaderNodeValToRGB')
        cr_ao.color_ramp.elements[0].position = 0.22
        cr_ao.color_ramp.elements[0].color = (0.40, 0.37, 0.33, 1.0)
        cr_ao.color_ramp.elements[1].position = 0.90
        cr_ao.color_ramp.elements[1].color = (1.0, 1.0, 1.0, 1.0)
        nt.links.new(ao.outputs['AO'], cr_ao.inputs['Fac'])

        mul_ao = nt.nodes.new('ShaderNodeMixRGB')
        mul_ao.blend_type = 'MULTIPLY'
        mul_ao.inputs['Fac'].default_value = 0.82
        nt.links.new(mix_ground.outputs['Color'], mul_ao.inputs['Color1'])
        nt.links.new(cr_ao.outputs['Color'], mul_ao.inputs['Color2'])

        # Subtle pale chipped edge wear on beveled ridges (Pointiness)
        cr_edge = nt.nodes.new('ShaderNodeValToRGB')
        cr_edge.color_ramp.elements[0].position = 0.520
        cr_edge.color_ramp.elements[0].color = (0.0, 0.0, 0.0, 1.0)
        cr_edge.color_ramp.elements[1].position = 0.575
        cr_edge.color_ramp.elements[1].color = (0.55, 0.55, 0.55, 1.0)
        nt.links.new(geom.outputs['Pointiness'], cr_edge.inputs['Fac'])

        mix_edge = nt.nodes.new('ShaderNodeMixRGB')
        mix_edge.inputs['Color2'].default_value = edge_col
        nt.links.new(cr_edge.outputs['Color'], mix_edge.inputs['Fac'])
        nt.links.new(mul_ao.outputs['Color'], mix_edge.inputs['Color1'])
        nt.links.new(mix_edge.outputs['Color'], bsdf.inputs['Base Color'])

        # Roughness variation (0.76..0.93 — authentically matte dusty concrete!)
        mr_r = nt.nodes.new('ShaderNodeMapRange')
        mr_r.inputs['From Min'].default_value = 0.30
        mr_r.inputs['From Max'].default_value = 0.70
        mr_r.inputs['To Min'].default_value = rough_lo
        mr_r.inputs['To Max'].default_value = rough_hi
        mr_r.clamp = True
        nt.links.new(n_fine.outputs['Fac'], mr_r.inputs['Value'])
        nt.links.new(mr_r.outputs['Result'], bsdf.inputs['Roughness'])
        bsdf.inputs['Metallic'].default_value = 0.0

        # Procedural micro-bump + cracks + formwork seams -> Normal
        math_b = nt.nodes.new('ShaderNodeMath')
        math_b.operation = 'MULTIPLY_ADD'
        math_b.inputs[1].default_value = 0.65
        nt.links.new(n_fine.outputs['Fac'], math_b.inputs[0])
        nt.links.new(cr_crack.outputs['Color'], math_b.inputs[2])

        bump = nt.nodes.new('ShaderNodeBump')
        bump.inputs['Strength'].default_value = bump_str
        bump.inputs['Distance'].default_value = 0.018
        nt.links.new(math_b.outputs['Value'], bump.inputs['Height'])
        nt.links.new(bump.outputs['Normal'], bsdf.inputs['Normal'])
        return m

    # 0: Main Precast Concrete Panel (warm sunlit LDOE concrete palette, NOT flat cold grey!)
    mats.append(build_concrete_mat(
        "Mat_Mod_ConcretePanel",
        base_light=(0.35, 0.34, 0.30, 1.0),
        base_dark=(0.145, 0.14, 0.12, 1.0),
        grime_col=(0.085, 0.078, 0.065, 1.0),
        edge_col=(0.52, 0.50, 0.45, 1.0),
        scale_macro=1.65,
        bump_str=0.45,
        rough_lo=0.78,
        rough_hi=0.94,
    ))

    # 1: Lighter Cast Concrete Trim / Columns / Sills / Parapets
    mats.append(build_concrete_mat(
        "Mat_Mod_ConcreteTrim",
        base_light=(0.44, 0.42, 0.37, 1.0),
        base_dark=(0.20, 0.19, 0.165, 1.0),
        grime_col=(0.10, 0.092, 0.076, 1.0),
        edge_col=(0.60, 0.58, 0.52, 1.0),
        scale_macro=2.2,
        bump_str=0.35,
        rough_lo=0.74,
        rough_hi=0.90,
    ))

    # 2: Weathered Gunmetal / Olive-Slate Structural Steel + Burnt-Sienna Rust Pockets (NEVER pitch black!)
    m, nt, bsdf, tc, sep, ao, geom = new_mat("Mat_Mod_SteelWeathered")
    n_rust = nt.nodes.new('ShaderNodeTexNoise')
    n_rust.inputs['Scale'].default_value = 3.2
    n_rust.inputs['Detail'].default_value = 10.0
    nt.links.new(tc.outputs['Object'], n_rust.inputs['Vector'])

    n_grain = nt.nodes.new('ShaderNodeTexNoise')
    n_grain.inputs['Scale'].default_value = 28.0
    n_grain.inputs['Detail'].default_value = 8.0
    nt.links.new(tc.outputs['Object'], n_grain.inputs['Vector'])

    # Combine AO crevices + noise so rust gathers heavily in joints & bolts!
    inv_ao = nt.nodes.new('ShaderNodeMath')
    inv_ao.operation = 'SUBTRACT'
    inv_ao.inputs[0].default_value = 1.0
    nt.links.new(ao.outputs['AO'], inv_ao.inputs[1])

    rust_mix = nt.nodes.new('ShaderNodeMath')
    rust_mix.operation = 'ADD'
    nt.links.new(n_rust.outputs['Fac'], rust_mix.inputs[0])
    nt.links.new(inv_ao.outputs['Value'], rust_mix.inputs[1])

    cr_rust = nt.nodes.new('ShaderNodeValToRGB')
    cr_rust.color_ramp.elements[0].position = 0.62
    cr_rust.color_ramp.elements[0].color = (0.0, 0.0, 0.0, 1.0)
    cr_rust.color_ramp.elements[1].position = 0.92
    cr_rust.color_ramp.elements[1].color = (1.0, 1.0, 1.0, 1.0)
    nt.links.new(rust_mix.outputs['Value'], cr_rust.inputs['Fac'])

    # Base painted slate steel vs oxidized burnt rust
    steel_col = nt.nodes.new('ShaderNodeMixRGB')
    steel_col.inputs['Color1'].default_value = (0.095, 0.112, 0.115, 1.0)  # oxidized gunmetal-slate
    steel_col.inputs['Color2'].default_value = (0.175, 0.195, 0.192, 1.0)  # worn steel highlight
    nt.links.new(n_grain.outputs['Fac'], steel_col.inputs['Fac'])

    rust_col = nt.nodes.new('ShaderNodeMixRGB')
    rust_col.inputs['Color1'].default_value = (0.18, 0.075, 0.032, 1.0)    # deep iron oxide rust
    rust_col.inputs['Color2'].default_value = (0.31, 0.145, 0.055, 1.0)    # warm ochre rust
    nt.links.new(n_grain.outputs['Fac'], rust_col.inputs['Fac'])

    mix_sr = nt.nodes.new('ShaderNodeMixRGB')
    nt.links.new(cr_rust.outputs['Color'], mix_sr.inputs['Fac'])
    nt.links.new(steel_col.outputs['Color'], mix_sr.inputs['Color1'])
    nt.links.new(rust_col.outputs['Color'], mix_sr.inputs['Color2'])

    # Bright metallic edge wear along bolts & I-beam corners
    cr_edge = nt.nodes.new('ShaderNodeValToRGB')
    cr_edge.color_ramp.elements[0].position = 0.53
    cr_edge.color_ramp.elements[0].color = (0.0, 0.0, 0.0, 1.0)
    cr_edge.color_ramp.elements[1].position = 0.59
    cr_edge.color_ramp.elements[1].color = (0.65, 0.65, 0.65, 1.0)
    nt.links.new(geom.outputs['Pointiness'], cr_edge.inputs['Fac'])

    mix_edge = nt.nodes.new('ShaderNodeMixRGB')
    mix_edge.inputs['Color2'].default_value = (0.34, 0.36, 0.35, 1.0)
    nt.links.new(cr_edge.outputs['Color'], mix_edge.inputs['Fac'])
    nt.links.new(mix_sr.outputs['Color'], mix_edge.inputs['Color1'])

    # Crevice AO shadow
    mul_ao = nt.nodes.new('ShaderNodeMixRGB')
    mul_ao.blend_type = 'MULTIPLY'
    mul_ao.inputs['Fac'].default_value = 0.55
    nt.links.new(mix_edge.outputs['Color'], mul_ao.inputs['Color1'])
    nt.links.new(ao.outputs['AO'], mul_ao.inputs['Color2'])
    nt.links.new(mul_ao.outputs['Color'], bsdf.inputs['Base Color'])

    # Metallic: 0.62 on steel -> 0.08 on rust
    mr_met = nt.nodes.new('ShaderNodeMapRange')
    mr_met.inputs['From Min'].default_value = 0.0
    mr_met.inputs['From Max'].default_value = 1.0
    mr_met.inputs['To Min'].default_value = 0.62
    mr_met.inputs['To Max'].default_value = 0.08
    nt.links.new(cr_rust.outputs['Color'], mr_met.inputs['Value'])
    nt.links.new(mr_met.outputs['Result'], bsdf.inputs['Metallic'])

    # Roughness: 0.48 on steel -> 0.86 on rust
    mr_rgh = nt.nodes.new('ShaderNodeMapRange')
    mr_rgh.inputs['From Min'].default_value = 0.0
    mr_rgh.inputs['From Max'].default_value = 1.0
    mr_rgh.inputs['To Min'].default_value = 0.48
    mr_rgh.inputs['To Max'].default_value = 0.86
    nt.links.new(cr_rust.outputs['Color'], mr_rgh.inputs['Value'])
    nt.links.new(mr_rgh.outputs['Result'], bsdf.inputs['Roughness'])

    bump = nt.nodes.new('ShaderNodeBump')
    bump.inputs['Strength'].default_value = 0.28
    bump.inputs['Distance'].default_value = 0.008
    nt.links.new(n_grain.outputs['Fac'], bump.inputs['Height'])
    nt.links.new(bump.outputs['Normal'], bsdf.inputs['Normal'])
    mats.append(m)

    # 3: Corrugated Galvanized Roof & Canopy Sheet Metal (sun-bleached zinc + dust + rust seams)
    m, nt, bsdf, tc, sep, ao, geom = new_mat("Mat_Mod_MetalCorrugated")
    n_m = nt.nodes.new('ShaderNodeTexNoise')
    n_m.inputs['Scale'].default_value = 2.6
    n_m.inputs['Detail'].default_value = 9.0
    nt.links.new(tc.outputs['Object'], n_m.inputs['Vector'])

    n_f = nt.nodes.new('ShaderNodeTexNoise')
    n_f.inputs['Scale'].default_value = 22.0
    n_f.inputs['Detail'].default_value = 7.0
    nt.links.new(tc.outputs['Object'], n_f.inputs['Vector'])

    galv = nt.nodes.new('ShaderNodeMixRGB')
    galv.inputs['Color1'].default_value = (0.20, 0.22, 0.22, 1.0)
    galv.inputs['Color2'].default_value = (0.34, 0.35, 0.33, 1.0)
    nt.links.new(n_m.outputs['Fac'], galv.inputs['Fac'])

    inv_ao = nt.nodes.new('ShaderNodeMath')
    inv_ao.operation = 'SUBTRACT'
    inv_ao.inputs[0].default_value = 1.0
    nt.links.new(ao.outputs['AO'], inv_ao.inputs[1])

    r_add = nt.nodes.new('ShaderNodeMath')
    r_add.operation = 'ADD'
    nt.links.new(n_m.outputs['Fac'], r_add.inputs[0])
    nt.links.new(inv_ao.outputs['Value'], r_add.inputs[1])

    cr_r = nt.nodes.new('ShaderNodeValToRGB')
    cr_r.color_ramp.elements[0].position = 0.72
    cr_r.color_ramp.elements[0].color = (0.0, 0.0, 0.0, 1.0)
    cr_r.color_ramp.elements[1].position = 1.05
    cr_r.color_ramp.elements[1].color = (0.85, 0.85, 0.85, 1.0)
    nt.links.new(r_add.outputs['Value'], cr_r.inputs['Fac'])

    mix_r = nt.nodes.new('ShaderNodeMixRGB')
    mix_r.inputs['Color2'].default_value = (0.24, 0.11, 0.045, 1.0)
    nt.links.new(cr_r.outputs['Color'], mix_r.inputs['Fac'])
    nt.links.new(galv.outputs['Color'], mix_r.inputs['Color1'])

    mul_ao = nt.nodes.new('ShaderNodeMixRGB')
    mul_ao.blend_type = 'MULTIPLY'
    mul_ao.inputs['Fac'].default_value = 0.65
    nt.links.new(mix_r.outputs['Color'], mul_ao.inputs['Color1'])
    nt.links.new(ao.outputs['AO'], mul_ao.inputs['Color2'])
    nt.links.new(mul_ao.outputs['Color'], bsdf.inputs['Base Color'])

    bsdf.inputs['Metallic'].default_value = 0.45
    bsdf.inputs['Roughness'].default_value = 0.58

    bump = nt.nodes.new('ShaderNodeBump')
    bump.inputs['Strength'].default_value = 0.22
    bump.inputs['Distance'].default_value = 0.008
    nt.links.new(n_f.outputs['Fac'], bump.inputs['Height'])
    nt.links.new(bump.outputs['Normal'], bsdf.inputs['Normal'])
    mats.append(m)

    # 4: Dusty Wire-Reinforced Industrial Factory Glass
    m, nt, bsdf, tc, sep, ao, geom = new_mat("Mat_Mod_IndustrialGlass")
    n_dust = nt.nodes.new('ShaderNodeTexNoise')
    n_dust.inputs['Scale'].default_value = 5.0
    n_dust.inputs['Detail'].default_value = 6.0
    nt.links.new(tc.outputs['Object'], n_dust.inputs['Vector'])

    mix_g = nt.nodes.new('ShaderNodeMixRGB')
    mix_g.inputs['Color1'].default_value = (0.065, 0.115, 0.125, 1.0)  # deep dusty teal-blue glass
    mix_g.inputs['Color2'].default_value = (0.18, 0.21, 0.19, 1.0)     # grime/dust haze
    nt.links.new(n_dust.outputs['Fac'], mix_g.inputs['Fac'])

    mul_ao = nt.nodes.new('ShaderNodeMixRGB')
    mul_ao.blend_type = 'MULTIPLY'
    mul_ao.inputs['Fac'].default_value = 0.65
    nt.links.new(mix_g.outputs['Color'], mul_ao.inputs['Color1'])
    nt.links.new(ao.outputs['AO'], mul_ao.inputs['Color2'])
    nt.links.new(mul_ao.outputs['Color'], bsdf.inputs['Base Color'])

    bsdf.inputs['Metallic'].default_value = 0.18
    bsdf.inputs['Roughness'].default_value = 0.24
    mats.append(m)

    # 5: Chipped Weathered Industrial Ochre / Olive-Drab Enamel Accent (doors, stripes, crates, electrical box)
    m, nt, bsdf, tc, sep, ao, geom = new_mat("Mat_Mod_PaintedAccent")
    n_chip = nt.nodes.new('ShaderNodeTexNoise')
    n_chip.inputs['Scale'].default_value = 6.5
    n_chip.inputs['Detail'].default_value = 10.0
    nt.links.new(tc.outputs['Object'], n_chip.inputs['Vector'])

    cr_chip = nt.nodes.new('ShaderNodeValToRGB')
    cr_chip.color_ramp.elements[0].position = 0.44
    cr_chip.color_ramp.elements[0].color = (0.0, 0.0, 0.0, 1.0)
    cr_chip.color_ramp.elements[1].position = 0.56
    cr_chip.color_ramp.elements[1].color = (1.0, 1.0, 1.0, 1.0)
    nt.links.new(n_chip.outputs['Fac'], cr_chip.inputs['Fac'])

    mix_p = nt.nodes.new('ShaderNodeMixRGB')
    mix_p.inputs['Color1'].default_value = (0.16, 0.10, 0.055, 1.0)   # chipped rust primer
    mix_p.inputs['Color2'].default_value = (0.44, 0.30, 0.085, 1.0)   # faded industrial ochre
    nt.links.new(cr_chip.outputs['Color'], mix_p.inputs['Fac'])

    mul_ao = nt.nodes.new('ShaderNodeMixRGB')
    mul_ao.blend_type = 'MULTIPLY'
    mul_ao.inputs['Fac'].default_value = 0.70
    nt.links.new(mix_p.outputs['Color'], mul_ao.inputs['Color1'])
    nt.links.new(ao.outputs['AO'], mul_ao.inputs['Color2'])
    nt.links.new(mul_ao.outputs['Color'], bsdf.inputs['Base Color'])

    bsdf.inputs['Metallic'].default_value = 0.15
    bsdf.inputs['Roughness'].default_value = 0.68
    bump = nt.nodes.new('ShaderNodeBump')
    bump.inputs['Strength'].default_value = 0.20
    bump.inputs['Distance'].default_value = 0.006
    nt.links.new(n_chip.outputs['Fac'], bump.inputs['Height'])
    nt.links.new(bump.outputs['Normal'], bsdf.inputs['Normal'])
    mats.append(m)

    # 6: Warm Muted Amber Bulkhead Lamp Glass
    m, nt, bsdf, tc, sep, ao, geom = new_mat("Mat_Mod_LampGlow")
    bsdf.inputs['Base Color'].default_value = (0.95, 0.74, 0.34, 1.0)
    bsdf.inputs['Roughness'].default_value = 0.25
    bsdf.inputs['Metallic'].default_value = 0.0
    mats.append(m)

    return mats


# ==============================================================================
# MODULAR ARCHITECTURAL KIT BUILDERS (13 CLEAN MODULES ON 2.40m x 3.60m GRID)
# ==============================================================================

def build_wall_common_base_and_top(bm, width=BAY):
    """Shared stepped plinth + interior dado + top concrete ring-beam so all walls align seamlessly."""
    # Stepped foundation plinth (outer drip ledge + concrete skirt)
    bm_box(bm, (0.0, 0.0, 0.21), (width, WALL_T + 0.12, 0.42), mat_idx=1, bevel=0.025, bevel_segs=1)
    # Recessed lower drainage weep slots on outer plinth face
    for sx in (-0.72, 0.72):
        bm_box(bm, (sx, -(WALL_T * 0.5 + 0.062), 0.14), (0.28, 0.02, 0.07), mat_idx=2)
    # Top precast ring-beam lintel cap
    bm_box(bm, (0.0, 0.0, WALL_H - 0.13), (width, WALL_T + 0.06, 0.26), mat_idx=1, bevel=0.02, bevel_segs=1)
    # Interior concrete dado molding rail at z = 1.16m
    bm_box(bm, (0.0, WALL_T * 0.5 + 0.025, 1.16), (width - 0.04, 0.05, 0.07), mat_idx=1, bevel=0.01)


def build_mod_wall_solid(mats):
    bm = bmesh.new()
    build_wall_common_base_and_top(bm, BAY)

    # Core structural wall recessed core
    bm_box(bm, (0.0, 0.0, 1.88), (BAY, WALL_T - 0.08, 2.94), mat_idx=0)

    # Exterior coffered precast concrete panels (2 vertical bays separated by deep joint groove)
    for side in (-1.0, 1.0):
        px = side * 0.585
        # Outer raised frame ribs around coffer
        bm_box(bm, (px, -(WALL_T * 0.5 - 0.01), 0.56), (1.13, 0.06, 0.24), mat_idx=0, bevel=0.012)
        bm_box(bm, (px, -(WALL_T * 0.5 - 0.01), 2.54), (1.13, 0.06, 0.22), mat_idx=0, bevel=0.012)
        bm_box(bm, (px, -(WALL_T * 0.5 - 0.01), 3.24), (1.13, 0.06, 0.20), mat_idx=0, bevel=0.012)
        bm_box(bm, (px - 0.505, -(WALL_T * 0.5 - 0.01), 1.88), (0.12, 0.06, 2.86), mat_idx=0, bevel=0.012)
        bm_box(bm, (px + 0.505, -(WALL_T * 0.5 - 0.01), 1.88), (0.12, 0.06, 2.86), mat_idx=0, bevel=0.012)
        # Concrete tie-rod steel bosses inside coffer
        for tx in (px - 0.30, px + 0.30):
            for tz in (1.02, 2.08):
                bm_cylinder(bm, (tx, -(WALL_T * 0.5 - 0.03), tz), 0.032, 0.028, segments=8, mat_idx=2, rot_euler=(math.pi * 0.5, 0, 0))

    # Exterior horizontal concrete string-course belt molding
    bm_box(bm, (0.0, -(WALL_T * 0.5 + 0.025), 2.66), (BAY, 0.07, 0.11), mat_idx=1, bevel=0.015)

    # Interior lower steel-framed dado backing + weathered conduit run & junction box
    bm_box(bm, (0.0, WALL_T * 0.5 - 0.01, 0.78), (BAY - 0.04, 0.05, 0.72), mat_idx=0)
    bm_box(bm, (0.0, WALL_T * 0.5 - 0.01, 2.26), (BAY - 0.04, 0.05, 2.12), mat_idx=0)
    # Horizontal galvanized conduit pipe along interior upper wall
    bm_cylinder(bm, (0.0, WALL_T * 0.5 + 0.045, 2.48), 0.024, BAY - 0.02, segments=8, mat_idx=2, rot_euler=(0, math.pi * 0.5, 0))
    bm_cylinder(bm, (0.0, WALL_T * 0.5 + 0.045, 2.38), 0.018, BAY - 0.02, segments=8, mat_idx=2, rot_euler=(0, math.pi * 0.5, 0))
    for cx in (-0.82, 0.0, 0.82):
        bm_box(bm, (cx, WALL_T * 0.5 + 0.038, 2.43), (0.06, 0.06, 0.16), mat_idx=2)
    # Junction box with warning accent stripe
    bm_box(bm, (0.42, WALL_T * 0.5 + 0.065, 2.42), (0.24, 0.11, 0.28), mat_idx=2, bevel=0.01)
    bm_box(bm, (0.42, WALL_T * 0.5 + 0.122, 2.42), (0.14, 0.01, 0.08), mat_idx=5)

    return finalize_object("Mod_Wall_Solid", bm, mats)


def build_mod_wall_window(mats):
    bm = bmesh.new()
    build_wall_common_base_and_top(bm, BAY)

    win_w = 1.62
    win_z0 = 1.42
    win_z1 = 2.82
    side_w = (BAY - win_w) * 0.5  # 0.39m

    # Lower concrete apron below window
    bm_box(bm, (0.0, 0.0, 0.90), (BAY, WALL_T, 0.96), mat_idx=0, bevel=0.012)
    # Recessed decorative coffer on lower exterior apron
    bm_box(bm, (0.0, -(WALL_T * 0.5 + 0.01), 0.90), (1.76, 0.04, 0.62), mat_idx=1, bevel=0.012)
    bm_box(bm, (0.0, -(WALL_T * 0.5 + 0.025), 0.90), (1.56, 0.02, 0.44), mat_idx=0)

    # Left and Right concrete piers flanking window
    for side in (-1.0, 1.0):
        px = side * (win_w * 0.5 + side_w * 0.5)
        bm_box(bm, (px, 0.0, (win_z0 + win_z1) * 0.5), (side_w, WALL_T, win_z1 - win_z0), mat_idx=0, bevel=0.012)

    # Upper concrete spandrel above window
    bm_box(bm, (0.0, 0.0, (win_z1 + (WALL_H - 0.26)) * 0.5), (BAY, WALL_T, (WALL_H - 0.26) - win_z1), mat_idx=0, bevel=0.012)

    # Heavy overhanging concrete sloped window sill & lintel
    bm_box(bm, (0.0, -0.04, win_z0 - 0.05), (win_w + 0.28, WALL_T + 0.16, 0.13), mat_idx=1, bevel=0.018)
    bm_box(bm, (0.0, -0.03, win_z1 + 0.08), (win_w + 0.34, WALL_T + 0.12, 0.17), mat_idx=1, bevel=0.018)
    # Steel L-angle lintel trim underneath concrete header
    bm_box(bm, (0.0, -(WALL_T * 0.5 + 0.01), win_z1 - 0.01), (win_w + 0.18, 0.06, 0.06), mat_idx=2)

    # Deeply recessed industrial steel window frame (sits near y = 0 inside 0.42m wall!)
    ft = 0.055
    fd = 0.12
    # Outer steel perimeter frame
    bm_box(bm, (0.0, 0.0, win_z0 + ft * 0.5), (win_w, fd, ft), mat_idx=2)
    bm_box(bm, (0.0, 0.0, win_z1 - ft * 0.5), (win_w, fd, ft), mat_idx=2)
    bm_box(bm, (-win_w * 0.5 + ft * 0.5, 0.0, (win_z0 + win_z1) * 0.5), (ft, fd, win_z1 - win_z0), mat_idx=2)
    bm_box(bm, (win_w * 0.5 - ft * 0.5, 0.0, (win_z0 + win_z1) * 0.5), (ft, fd, win_z1 - win_z0), mat_idx=2)

    # 3x2 Steel Mullion Grid
    for mx in (-win_w / 6.0, win_w / 6.0):
        bm_box(bm, (mx, 0.0, (win_z0 + win_z1) * 0.5), (0.042, 0.085, win_z1 - win_z0 - ft), mat_idx=2)
    bm_box(bm, (0.0, 0.0, (win_z0 + win_z1) * 0.5), (win_w - ft, 0.085, 0.045), mat_idx=2)

    # Wire-reinforced dusty industrial glass panes (leave top-right pane partially broken/open for realism!)
    pane_w = (win_w - ft * 2.0) / 3.0 - 0.015
    pane_h = (win_z1 - win_z0 - ft * 2.0) / 2.0 - 0.015
    for ix, px in enumerate((-win_w / 3.0, 0.0, win_w / 3.0)):
        for iz, pz in enumerate((win_z0 + 0.36, win_z1 - 0.36)):
            if ix == 2 and iz == 1:
                # Broken jagged shard in corner of upper-right pane
                bm_box(bm, (px - 0.14, 0.0, pz - 0.14), (pane_w * 0.42, 0.018, pane_h * 0.45), mat_idx=4, rot_euler=(0, 0.22, 0))
            else:
                bm_box(bm, (px, 0.0, pz), (pane_w, 0.018, pane_h), mat_idx=4)

    # Exterior rusted steel security bars recessed in front of glass
    for bx in (-0.54, -0.18, 0.18, 0.54):
        bm_cylinder(bm, (bx, -0.12, (win_z0 + win_z1) * 0.5), 0.014, win_z1 - win_z0 + 0.04, segments=8, mat_idx=2)
    bm_box(bm, (0.0, -0.12, (win_z0 + win_z1) * 0.5), (win_w + 0.04, 0.024, 0.036), mat_idx=2)

    # Interior horizontal conduit running below window sill
    bm_cylinder(bm, (0.0, WALL_T * 0.5 + 0.04, 1.05), 0.022, BAY - 0.02, segments=8, mat_idx=2, rot_euler=(0, math.pi * 0.5, 0))

    return finalize_object("Mod_Wall_Window", bm, mats)


def build_mod_wall_door_portal(mats):
    bm = bmesh.new()
    door_w = 2.04  # Clear walk-in opening width
    door_h = 2.54  # Clear walk-in opening height
    side_w = (BAY - door_w) * 0.5  # 0.18m concrete cheeks inside bay

    # Top concrete ring-beam & header spandrel above doorway
    bm_box(bm, (0.0, 0.0, WALL_H - 0.13), (BAY, WALL_T + 0.06, 0.26), mat_idx=1, bevel=0.02)
    bm_box(bm, (0.0, 0.0, (door_h + 0.18 + WALL_H - 0.26) * 0.5), (BAY, WALL_T, (WALL_H - 0.26) - (door_h + 0.18)), mat_idx=0, bevel=0.012)

    # Concrete cheek piers + plinth shoes on left & right of doorway
    for side in (-1.0, 1.0):
        px = side * (door_w * 0.5 + side_w * 0.5)
        bm_box(bm, (px, 0.0, 0.21), (side_w + 0.02, WALL_T + 0.12, 0.42), mat_idx=1, bevel=0.018)
        bm_box(bm, (px, 0.0, door_h * 0.5 + 0.10), (side_w, WALL_T, door_h + 0.20), mat_idx=0, bevel=0.012)

    # Stepped concrete entry threshold slab + beveled ramps + steel tread sill plate
    bm_box(bm, (0.0, -0.14, 0.03), (door_w + 0.36, 0.96, 0.06), mat_idx=1, bevel=0.018)
    bm_box(bm, (0.0, 0.0, 0.065), (door_w + 0.04, WALL_T + 0.10, 0.02), mat_idx=2)
    # Tread ribs on steel sill
    for ry in (-0.16, -0.06, 0.04, 0.14):
        bm_box(bm, (0.0, ry, 0.078), (door_w - 0.06, 0.018, 0.008), mat_idx=2)

    # Heavy Steel H-Beam Door Frame (Jambs + Overhead Bolted Lintel)
    bm_ibeam(bm, (0.0, 0.0, door_h + 0.10), door_w + 0.34, 0.20, WALL_T + 0.12, axis='X', mat_idx=2)
    for side in (-1.0, 1.0):
        jx = side * (door_w * 0.5 + 0.03)
        bm_box(bm, (jx, 0.0, door_h * 0.5), (0.08, WALL_T + 0.09, door_h), mat_idx=2, bevel=0.01)
        # Bolted corner gusset plates at lintel-jamb joint
        bm_box(bm, (side * (door_w * 0.5 - 0.08), -(WALL_T * 0.5 + 0.05), door_h - 0.08), (0.24, 0.03, 0.24), mat_idx=2)
        # Hex bolt heads on lintel
        for bx in (side * 0.88, side * 1.04):
            bm_cylinder(bm, (bx, -(WALL_T * 0.5 + 0.065), door_h + 0.10), 0.022, 0.03, segments=6, mat_idx=2, rot_euler=(math.pi * 0.5, 0, 0))

    # Recessed industrial louver vent + faded industrial accent stripe on header spandrel
    bm_box(bm, (0.0, -(WALL_T * 0.5 + 0.015), 3.06), (1.36, 0.06, 0.32), mat_idx=2, bevel=0.01)
    for lz in (2.96, 3.03, 3.10, 3.17):
        bm_box(bm, (0.0, -(WALL_T * 0.5 + 0.038), lz), (1.24, 0.04, 0.028), mat_idx=3, rot_euler=(0.35, 0, 0))
    bm_box(bm, (0.0, -(WALL_T * 0.5 + 0.012), 2.83), (1.50, 0.02, 0.07), mat_idx=5)

    # Angled Corrugated Steel Rain Canopy projecting outward over entrance (y = -0.21..-1.12m)
    canopy_w = door_w + 0.38
    canopy_d = 0.92
    canopy_tilt = -0.17  # slopes gently downward toward -Y
    canopy_cy = -(WALL_T * 0.5 + canopy_d * 0.5 - 0.04)
    canopy_cz = 2.74
    # Steel perimeter canopy frame
    bm_box(bm, (0.0, canopy_cy, canopy_cz - 0.03), (canopy_w, canopy_d, 0.05), mat_idx=2, rot_euler=(canopy_tilt, 0, 0))
    # Real 3D corrugated canopy sheet ribs (11 ridges)
    n_ribs = 11
    for i in range(n_ribs):
        rx = -canopy_w * 0.46 + (canopy_w * 0.92) * (i / (n_ribs - 1))
        bm_box(bm, (rx, canopy_cy, canopy_cz + 0.018), (0.085, canopy_d + 0.04, 0.045), mat_idx=3, rot_euler=(canopy_tilt, 0, 0))
    # Diagonal tubular steel canopy support struts
    for side in (-1.0, 1.0):
        sx = side * (door_w * 0.5 + 0.06)
        bm_cylinder(bm, (sx, -(WALL_T * 0.5 + 0.40), 2.42), 0.026, 0.86, segments=8, mat_idx=2, rot_euler=(0.82, 0, 0))
        bm_box(bm, (sx, -(WALL_T * 0.5 + 0.03), 2.12), (0.10, 0.06, 0.16), mat_idx=2)

    # Industrial Caged Bulkhead Wall Lamp tucked under canopy above doorway
    bm_box(bm, (0.0, -(WALL_T * 0.5 + 0.05), 2.66), (0.28, 0.08, 0.14), mat_idx=2, bevel=0.01)
    bm_box(bm, (0.0, -(WALL_T * 0.5 + 0.11), 2.66), (0.22, 0.08, 0.09), mat_idx=6, bevel=0.02)
    for gx in (-0.09, 0.0, 0.09):
        bm_box(bm, (gx, -(WALL_T * 0.5 + 0.145), 2.66), (0.016, 0.035, 0.12), mat_idx=2)

    # Armored Double-Wing Steel Blast Doors swung WIDE OPEN (124 deg outward!) so walk-in path is 100% clear!
    leaf_w = 0.94
    leaf_h = 2.42
    leaf_t = 0.075
    for side in (-1.0, 1.0):
        hinge_x = side * (door_w * 0.5 + 0.05)
        hinge_y = -(WALL_T * 0.5 + 0.04)
        # Swing outward and back toward the wall face (angle = 132 deg outward from closed)
        swing = side * math.radians(132.0)  # right leaf opens to +X/-Y, left leaf opens to -X/-Y
        # Direction vector along leaf from hinge
        dir_x = -side * math.cos(math.radians(132.0))
        dir_y = -math.sin(math.radians(132.0))
        # Actually compute exact center: closed leaf points inward (-side, 0). Rotating outward by 125deg:
        # Left hinge (side=-1): closed dir = (+1, 0). Rotate CW (around Z by -128deg): (+cos(-128), sin(-128)) = (-0.616, -0.788)
        # Right hinge (side=+1): closed dir = (-1, 0). Rotate CCW (around Z by +128deg): (-cos(128), -sin(128)) = (+0.616, -0.788)
        open_deg = 112.0
        ca = math.cos(math.radians(open_deg))
        sa = math.sin(math.radians(open_deg))
        lx_dir = -side * ca  # positive for right, negative for left -> swings cleanly OUT of doorway!
        ly_dir = -sa         # projects outward (-Y)
        yaw = math.atan2(ly_dir, lx_dir)

        cx = hinge_x + lx_dir * (leaf_w * 0.5 + 0.03)
        cy = hinge_y + ly_dir * (leaf_w * 0.5 + 0.03)
        cz = 0.08 + leaf_h * 0.5

        # Main armored door leaf
        bm_box(bm, (cx, cy, cz), (leaf_w, leaf_t, leaf_h), mat_idx=2, rot_euler=(0, 0, yaw), bevel=0.01)
        # 3 Horizontal steel stiffening ribs on both sides
        for rz in (0.48, 1.30, 2.10):
            bm_box(bm, (cx, cy, rz), (leaf_w - 0.10, leaf_t + 0.035, 0.085), mat_idx=2, rot_euler=(0, 0, yaw))
        # Chipped caution accent band near lower door face
        bm_box(bm, (cx, cy, 0.72), (leaf_w - 0.14, leaf_t + 0.016, 0.14), mat_idx=5, rot_euler=(0, 0, yaw))
        # 3 Heavy cylindrical barrel hinges at jamb
        for hz in (0.42, 1.28, 2.14):
            bm_cylinder(bm, (hinge_x, hinge_y, hz), 0.036, 0.14, segments=8, mat_idx=2)
        # Steel lever handle near far edge of leaf
        hx = hinge_x + lx_dir * (leaf_w - 0.12)
        hy = hinge_y + ly_dir * (leaf_w - 0.12)
        bm_box(bm, (hx, hy, 1.12), (0.14, 0.14, 0.05), mat_idx=3, rot_euler=(0, 0, yaw))

    return finalize_object("Mod_Wall_DoorPortal", bm, mats)


def build_mod_column_corner(mats):
    bm = bmesh.new()
    col_w = 0.56
    col_h = WALL_H + 0.24  # 3.84m (rises slightly into parapet line for strong corner silhouette)

    # Stepped concrete footing shoe
    bm_chamfer_prism(bm, (0.0, 0.0, 0.23), col_w + 0.14, col_w + 0.14, 0.46, 0.07, mat_idx=1)
    # Bolted steel base collar + 8 hex anchor bolts
    bm_box(bm, (0.0, 0.0, 0.06), (col_w + 0.20, col_w + 0.20, 0.12), mat_idx=2, bevel=0.015)
    for bx in (-0.32, 0.32):
        for by in (-0.32, 0.32):
            bm_cylinder(bm, (bx, by, 0.14), 0.026, 0.04, segments=6, mat_idx=2)

    # Main chamfered octagonal concrete column shaft
    bm_chamfer_prism(bm, (0.0, 0.0, col_h * 0.5), col_w, col_w, col_h, 0.065, mat_idx=1)

    # Two bolted steel seismic tie-straps wrapping the shaft
    for sz in (1.32, 2.72):
        bm_box(bm, (0.0, 0.0, sz), (col_w + 0.06, col_w + 0.06, 0.14), mat_idx=2, bevel=0.012)
        for sx in (-col_w * 0.5 - 0.032, col_w * 0.5 + 0.032):
            bm_cylinder(bm, (sx, 0.0, sz), 0.022, 0.03, segments=6, mat_idx=2, rot_euler=(0, math.pi * 0.5, 0))
        for sy in (-col_w * 0.5 - 0.032, col_w * 0.5 + 0.032):
            bm_cylinder(bm, (0.0, sy, sz), 0.022, 0.03, segments=6, mat_idx=2, rot_euler=(math.pi * 0.5, 0, 0))

    # Top concrete corbel capital + weathered steel cap plate
    bm_chamfer_prism(bm, (0.0, 0.0, col_h - 0.16), col_w + 0.12, col_w + 0.12, 0.28, 0.06, mat_idx=1)
    bm_box(bm, (0.0, 0.0, col_h + 0.015), (col_w + 0.16, col_w + 0.16, 0.05), mat_idx=3, bevel=0.01)

    return finalize_object("Mod_Column_Corner", bm, mats)


def build_mod_column_mid(mats):
    bm = bmesh.new()
    pw = 0.28
    pd = WALL_T + 0.14  # 0.56m protrudes slightly past wall faces to frame every bay cleanly
    ph = WALL_H + 0.06

    bm_chamfer_prism(bm, (0.0, 0.0, 0.23), pw + 0.10, pd + 0.08, 0.46, 0.04, mat_idx=1)
    bm_chamfer_prism(bm, (0.0, 0.0, ph * 0.5), pw, pd, ph, 0.04, mat_idx=1)
    for sz in (1.32, 2.72):
        bm_box(bm, (0.0, 0.0, sz), (pw + 0.04, pd + 0.05, 0.11), mat_idx=2, bevel=0.01)
    bm_chamfer_prism(bm, (0.0, 0.0, ph - 0.13), pw + 0.08, pd + 0.08, 0.24, 0.04, mat_idx=1)

    return finalize_object("Mod_Column_Mid", bm, mats)


def build_mod_floor_tile(mats):
    bm = bmesh.new()
    # 2x2 beveled concrete interior floor bay (2.40 x 2.40m, top at z=0.065m)
    sub = BAY * 0.5 - 0.016
    for sx in (-BAY * 0.25, BAY * 0.25):
        for sy in (-BAY * 0.25, BAY * 0.25):
            bm_box(bm, (sx, sy, 0.032), (sub, sub, 0.064), mat_idx=0, bevel=0.012)
    # Dark recessed expansion joint bed underneath
    bm_box(bm, (0.0, 0.0, 0.022), (BAY, BAY, 0.044), mat_idx=2)
    # Small recessed steel floor drain grate near center
    bm_box(bm, (0.0, 0.0, 0.061), (0.34, 0.34, 0.014), mat_idx=2)
    for gx in (-0.11, -0.055, 0.0, 0.055, 0.11):
        bm_box(bm, (gx, 0.0, 0.068), (0.022, 0.28, 0.008), mat_idx=3)
    return finalize_object("Mod_Floor_Tile", bm, mats)


def build_mod_roof_parapet(mats):
    bm = bmesh.new()
    # Mounts on top of walls (local z=0 corresponds to y=3.60m in Unity)
    # Concrete beveled parapet wall
    bm_box(bm, (0.0, 0.0, 0.22), (BAY + 0.04, WALL_T + 0.08, 0.44), mat_idx=1, bevel=0.02)
    # Overhanging galvanized sheet-metal flashing coping cap (sloped top!)
    bm_box(bm, (0.0, 0.0, 0.47), (BAY + 0.08, WALL_T + 0.18, 0.085), mat_idx=3, bevel=0.015)
    # Crimped flashing seam clamps
    for sx in (-0.80, 0.0, 0.80):
        bm_box(bm, (sx, 0.0, 0.515), (0.05, WALL_T + 0.20, 0.03), mat_idx=2)
    # Exterior rain scupper slot
    bm_box(bm, (0.0, -(WALL_T * 0.5 + 0.05), 0.12), (0.26, 0.06, 0.10), mat_idx=2)
    return finalize_object("Mod_Roof_Parapet", bm, mats)


def build_mod_roof_panel(mats):
    bm = bmesh.new()
    # Underside steel I-beam structural roof rafters
    for rx in (-0.80, 0.80):
        bm_ibeam(bm, (rx, 0.0, 0.08), BAY, 0.16, 0.12, axis='Y', mat_idx=2)
    bm_box(bm, (0.0, 0.0, 0.18), (BAY, BAY, 0.06), mat_idx=2)
    # Real 3D standing-seam corrugated galvanized metal deck (10 ribs across 2.40m)
    n_ribs = 10
    rib_spacing = BAY / n_ribs
    for i in range(n_ribs):
        rx = -BAY * 0.5 + rib_spacing * (i + 0.5)
        # Flat pan + raised trapezoidal standing-seam rib
        bm_box(bm, (rx, 0.0, 0.225), (rib_spacing - 0.02, BAY, 0.03), mat_idx=3)
        bm_box(bm, (rx - rib_spacing * 0.46, 0.0, 0.265), (0.055, BAY, 0.06), mat_idx=3, bevel=0.008)
    # Transverse lap seam + bolted flashing strip
    bm_box(bm, (0.0, 0.0, 0.285), (BAY, 0.08, 0.03), mat_idx=2)
    return finalize_object("Mod_Roof_Panel", bm, mats)


def build_mod_roof_skylight(mats):
    bm = bmesh.new()
    sw, sd = 4.20, 2.05
    # Concrete/steel raised curb base
    bm_box(bm, (0.0, 0.0, 0.16), (sw, sd, 0.32), mat_idx=1, bevel=0.02)
    bm_box(bm, (0.0, 0.0, 0.34), (sw + 0.08, sd + 0.08, 0.06), mat_idx=2)
    # Gable glazed roof skylight (2 angled slopes meeting at ridge z = 0.82m)
    slope_w = sd * 0.54
    pitch = math.radians(24.0)
    for side in (-1.0, 1.0):
        # Dusty reinforced glass roof panes
        bm_box(bm, (0.0, side * 0.50, 0.57), (sw - 0.18, slope_w, 0.03), mat_idx=4, rot_euler=(-side * pitch, 0, 0))
        # 6 pitched steel mullion rafters per slope
        for i in range(6):
            mx = -sw * 0.47 + (sw * 0.94) * (i / 5.0)
            bm_box(bm, (mx, side * 0.50, 0.59), (0.06, slope_w + 0.06, 0.075), mat_idx=2, rot_euler=(-side * pitch, 0, 0))
        # Horizontal purlin bar
        bm_box(bm, (0.0, side * 0.50, 0.59), (sw - 0.08, 0.05, 0.06), mat_idx=2, rot_euler=(-side * pitch, 0, 0))
    # Steel gable end-caps (left & right)
    for side in (-1.0, 1.0):
        ex = side * (sw * 0.5 - 0.04)
        bm_box(bm, (ex, 0.0, 0.48), (0.08, sd - 0.12, 0.24), mat_idx=3)
        bm_box(bm, (ex, 0.0, 0.68), (0.08, sd * 0.52, 0.22), mat_idx=3)
    # Galvanized ridge cap beam
    bm_box(bm, (0.0, 0.0, 0.82), (sw + 0.10, 0.16, 0.09), mat_idx=3, bevel=0.015)
    return finalize_object("Mod_Roof_Skylight", bm, mats)


def build_mod_roof_hvac(mats):
    bm = bmesh.new()
    # Twin steel I-beam sleeper skids
    for sy in (-0.54, 0.54):
        bm_ibeam(bm, (-0.35, sy, 0.08), 1.95, 0.14, 0.12, axis='X', mat_idx=2)

    # Main Industrial Chiller Housing
    bm_box(bm, (-0.55, 0.0, 0.62), (1.42, 1.18, 0.94), mat_idx=3, bevel=0.025)
    # Dark structural corner angle posts on HVAC unit
    for sx in (-1.24, 0.14):
        for sy in (-0.57, 0.57):
            bm_box(bm, (sx, sy, 0.62), (0.08, 0.08, 0.98), mat_idx=2)
    # Angled intake louvers on front (-Y) and back (+Y)
    for side in (-1.0, 1.0):
        bm_box(bm, (-0.55, side * 0.60, 0.62), (1.06, 0.05, 0.68), mat_idx=2)
        for i in range(7):
            lz = 0.34 + i * 0.095
            bm_box(bm, (-0.55, side * 0.625, lz), (0.98, 0.05, 0.028), mat_idx=3, rot_euler=(side * 0.42, 0, 0))
    # Side electrical service door with accent plaque
    bm_box(bm, (-1.28, 0.0, 0.62), (0.04, 0.72, 0.72), mat_idx=2, bevel=0.01)
    bm_box(bm, (-1.305, 0.16, 0.74), (0.015, 0.22, 0.12), mat_idx=5)

    # Top Cylindrical Exhaust Fan Shroud + Protective Grille + 4 Fan Blades
    bm_cylinder(bm, (-0.55, 0.0, 1.18), 0.44, 0.24, segments=16, mat_idx=2)
    bm_cylinder(bm, (-0.55, 0.0, 1.17), 0.38, 0.25, segments=16, mat_idx=0)  # recessed dark interior
    bm_cylinder(bm, (-0.55, 0.0, 1.19), 0.09, 0.16, segments=10, mat_idx=2)
    for k in range(4):
        ang = k * math.pi * 0.5 + 0.3
        bx = -0.55 + math.cos(ang) * 0.21
        by = math.sin(ang) * 0.21
        bm_box(bm, (bx, by, 1.18), (0.28, 0.085, 0.02), mat_idx=3, rot_euler=(0.35, 0.0, ang))
    # Protective cross-bars on fan shroud
    bm_box(bm, (-0.55, 0.0, 1.30), (0.86, 0.025, 0.025), mat_idx=2)
    bm_box(bm, (-0.55, 0.0, 1.30), (0.025, 0.86, 0.025), mat_idx=2)

    # Galvanized Sheet-Metal Air Duct with bolted flange rings + 90deg drop elbow into roof
    bm_box(bm, (0.58, 0.0, 0.58), (0.96, 0.46, 0.42), mat_idx=3, bevel=0.015)
    for fx in (0.22, 0.62, 0.98):
        bm_box(bm, (fx, 0.0, 0.58), (0.045, 0.54, 0.50), mat_idx=2)
    # 90-degree vertical drop trunk into roof deck + concrete curb collar
    bm_box(bm, (1.16, 0.0, 0.38), (0.46, 0.46, 0.72), mat_idx=3, bevel=0.015)
    bm_box(bm, (1.16, 0.0, 0.07), (0.62, 0.62, 0.14), mat_idx=1, bevel=0.015)

    # Separate Roof Access Hatch beside HVAC (local x = 0.7, y = -1.25)
    hx, hy = 0.75, -1.25
    bm_box(bm, (hx, hy, 0.14), (1.12, 1.12, 0.28), mat_idx=1, bevel=0.02)
    bm_box(bm, (hx, hy, 0.31), (1.20, 1.20, 0.08), mat_idx=2, bevel=0.015)
    bm_box(bm, (hx, hy, 0.355), (0.96, 0.96, 0.02), mat_idx=3)
    bm_box(bm, (hx + 0.38, hy, 0.38), (0.14, 0.36, 0.05), mat_idx=5)  # caution latch bar
    for hy_off in (-0.36, 0.36):
        bm_cylinder(bm, (hx - 0.59, hy + hy_off, 0.31), 0.032, 0.14, segments=8, mat_idx=2, rot_euler=(math.pi * 0.5, 0, 0))

    return finalize_object("Mod_Roof_HVAC", bm, mats)


def build_mod_exterior_ladder(mats):
    bm = bmesh.new()
    lw = 0.52
    lh = WALL_H + 0.95  # climbs up over the parapet with gooseneck grab handles!
    for side in (-1.0, 1.0):
        rx = side * (lw * 0.5)
        bm_cylinder(bm, (rx, 0.0, lh * 0.5), 0.024, lh, segments=8, mat_idx=2)
        # Top gooseneck return over parapet
        bm_cylinder(bm, (rx, 0.24, lh - 0.02), 0.024, 0.48, segments=8, mat_idx=2, rot_euler=(math.pi * 0.5, 0, 0))
    # 13 round ladder rungs
    for i in range(13):
        rz = 0.32 + i * 0.31
        bm_cylinder(bm, (0.0, 0.0, rz), 0.016, lw, segments=8, mat_idx=3, rot_euler=(0, math.pi * 0.5, 0))
    # 4 Wall-standoff bolted brackets
    for bz in (0.65, 1.65, 2.65, 3.55):
        for side in (-1.0, 1.0):
            bm_box(bm, (side * lw * 0.5, 0.11, bz), (0.05, 0.22, 0.05), mat_idx=2)
            bm_box(bm, (side * lw * 0.5, 0.21, bz), (0.11, 0.03, 0.14), mat_idx=2)
    return finalize_object("Mod_Exterior_Ladder", bm, mats)


def build_mod_interior_workbench(mats):
    bm = bmesh.new()
    # Concrete workshop equipment pad (replaces ugly black box in NW interior corner!)
    bm_box(bm, (0.0, 0.0, 0.06), (2.10, 1.15, 0.12), mat_idx=1, bevel=0.018)

    # Heavy Welded Steel Industrial Workbench (left-center)
    wb_x = -0.32
    wb_w, wb_d, wb_h = 1.38, 0.78, 0.92
    # 4 Steel Legs
    for lx in (wb_x - wb_w * 0.45, wb_x + wb_w * 0.45):
        for ly in (-wb_d * 0.42, wb_d * 0.42):
            bm_box(bm, (lx, ly, 0.12 + wb_h * 0.5), (0.07, 0.07, wb_h), mat_idx=2)
    # Lower storage shelf + side cross braces
    bm_box(bm, (wb_x, 0.0, 0.34), (wb_w - 0.06, wb_d - 0.08, 0.04), mat_idx=3)
    # Heavy bolted steel worktop + rear backsplash lip
    bm_box(bm, (wb_x, 0.0, 0.12 + wb_h), (wb_w + 0.04, wb_d + 0.04, 0.075), mat_idx=2, bevel=0.012)
    bm_box(bm, (wb_x, wb_d * 0.48, 0.12 + wb_h + 0.09), (wb_w + 0.04, 0.04, 0.16), mat_idx=2)
    # Bench vise & steel toolbox on tabletop
    bm_box(bm, (wb_x - 0.42, -0.22, 0.12 + wb_h + 0.11), (0.20, 0.16, 0.15), mat_idx=5, bevel=0.01)
    bm_box(bm, (wb_x + 0.30, 0.06, 0.12 + wb_h + 0.13), (0.44, 0.24, 0.19), mat_idx=5, bevel=0.012)
    bm_box(bm, (wb_x + 0.30, 0.06, 0.12 + wb_h + 0.24), (0.22, 0.04, 0.04), mat_idx=2)
    # Rugged industrial parts crate on lower shelf
    bm_box(bm, (wb_x - 0.18, 0.0, 0.54), (0.56, 0.42, 0.34), mat_idx=5, bevel=0.015)
    bm_box(bm, (wb_x - 0.18, 0.0, 0.54), (0.60, 0.46, 0.06), mat_idx=2)

    # Heavy Industrial Breaker Cabinet / Aux Generator Unit on right side of plinth
    gx = 0.68
    bm_box(bm, (gx, 0.04, 0.12 + 0.64), (0.64, 0.58, 1.28), mat_idx=3, bevel=0.02)
    bm_box(bm, (gx, -0.26, 0.12 + 0.64), (0.54, 0.04, 1.12), mat_idx=2, bevel=0.01)
    bm_box(bm, (gx, -0.285, 0.12 + 0.92), (0.32, 0.02, 0.18), mat_idx=5)  # caution warning plaque
    # Twin vertical steel conduit risers from cabinet
    for cx in (gx - 0.14, gx + 0.14):
        bm_cylinder(bm, (cx, 0.22, 0.12 + 1.56), 0.026, 0.62, segments=8, mat_idx=2)

    return finalize_object("Mod_Interior_Workbench", bm, mats)


def build_mod_blast_wall_section(mats):
    """Matching 5.80m x 3.80m precast industrial T-wall concrete cover barrier (NO Lego cubes!)."""
    bm = bmesh.new()
    W = 5.80
    H = 3.80
    T = 0.52

    # Wide Precast T-Wall Jersey Barrier Base Footing (chamfered toe curbs both sides!)
    bm_box(bm, (0.0, 0.0, 0.16), (W + 0.16, 1.02, 0.32), mat_idx=1, bevel=0.04)
    bm_box(bm, (0.0, 0.0, 0.40), (W + 0.06, 0.78, 0.24), mat_idx=1, bevel=0.03)

    # Main Precast Concrete Wall Core (3 coffered bays across 5.80m!)
    bm_box(bm, (0.0, 0.0, 2.02), (W, T - 0.08, 3.16), mat_idx=0)
    bay_centers = (-1.86, 0.0, 1.86)
    for bx in bay_centers:
        for side in (-1.0, 1.0):
            # Recessed panel framing ribs
            y_rib = side * (T * 0.5 - 0.01)
            bm_box(bm, (bx, y_rib, 0.68), (1.72, 0.06, 0.24), mat_idx=0, bevel=0.012)
            bm_box(bm, (bx, y_rib, 2.68), (1.72, 0.06, 0.20), mat_idx=0, bevel=0.012)
            bm_box(bm, (bx, y_rib, 3.44), (1.72, 0.06, 0.22), mat_idx=0, bevel=0.012)
            for tx in (bx - 0.45, bx + 0.45):
                for tz in (1.28, 2.20):
                    bm_cylinder(bm, (tx, side * (T * 0.5 - 0.03), tz), 0.034, 0.03, segments=8, mat_idx=2, rot_euler=(math.pi * 0.5, 0, 0))

    # 4 Tapered Precast Reinforced Concrete Buttress Ribs (authentic military T-wall silhouette!)
    buttress_x = (-2.74, -0.92, 0.92, 2.74)
    for bx in buttress_x:
        bm_chamfer_prism(bm, (bx, 0.0, 1.94), 0.34, T + 0.14, 3.56, 0.04, mat_idx=1)
        bm_tapered_buttress(bm, bx, +1.0, 0.26, 0.48, 0.26, 0.32, 3.56, mat_idx=1)
        bm_tapered_buttress(bm, bx, -1.0, 0.26, 0.48, 0.26, 0.32, 3.56, mat_idx=1)
        # Vertical bolted steel splice plate along rib face
        bm_box(bm, (bx, 0.0, 1.92), (0.14, T + 0.38, 0.18), mat_idx=2, bevel=0.01)

    # Top Beveled Concrete Coping Cap (shortened slightly on right corner for exposed rebar chip!)
    bm_box(bm, (-0.18, 0.0, H - 0.12), (W - 0.24, T + 0.18, 0.24), mat_idx=1, bevel=0.025)
    # 3 Exposed Bent Rusted Rebar Stubs sticking out of chipped upper-right concrete corner
    for k, (rx, ry, rz, tilt) in enumerate([(2.72, -0.08, H - 0.04, 0.18), (2.82, 0.06, H - 0.06, -0.24), (2.64, 0.10, H - 0.02, 0.32)]):
        bm_cylinder(bm, (rx, ry, rz + 0.16), 0.018, 0.42, segments=6, mat_idx=2, rot_euler=(tilt, 0.28, 0))

    # 4 Steel Crane Lifting Loops mounted along top coping
    for lx in (-2.05, -0.68, 0.68, 2.05):
        bm_cylinder(bm, (lx - 0.08, 0.0, H + 0.08), 0.022, 0.18, segments=6, mat_idx=2)
        bm_cylinder(bm, (lx + 0.08, 0.0, H + 0.08), 0.022, 0.18, segments=6, mat_idx=2)
        bm_cylinder(bm, (lx, 0.0, H + 0.16), 0.022, 0.18, segments=6, mat_idx=2, rot_euler=(0, math.pi * 0.5, 0))

    # Horizontal Weathered Steel I-Beam Guard / Reinforcement Rail on both sides
    for side in (-1.0, 1.0):
        bm_ibeam(bm, (0.0, side * (T * 0.5 + 0.10), 2.86), W - 0.14, 0.16, 0.12, axis='X', mat_idx=2)
        # Worn caution stencil band near base
        bm_box(bm, (0.0, side * (T * 0.5 + 0.02), 0.58), (W - 0.36, 0.025, 0.11), mat_idx=5)

    return finalize_object("Mod_BlastWall_Section", bm, mats)


# ==============================================================================
# CLEAN UV PACKING + 2K CYCLES PBR BAKING PIPELINE
# ==============================================================================

def smart_unwrap_group(objs, island_margin=0.018):
    """Jointly smart-project a group of modular objects onto a single clean [0,1] UV sheet
    at uniform world-space texel density with zero overlapping islands!"""
    bpy.ops.object.select_all(action='DESELECT')
    for obj in objs:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.smart_project(
        angle_limit=math.radians(62.0),
        island_margin=island_margin,
        user_area_weight=0.0,
        use_aspect=True,
        stretch_to_bounds=False,
    )
    bpy.ops.object.mode_set(mode='OBJECT')
    bpy.ops.object.select_all(action='DESELECT')


def prepare_bake_image_node(materials, image):
    """Ensure every material on the objects has an active Image Texture node pointing to `image`."""
    for m in materials:
        nt = m.node_tree
        node = nt.nodes.get("__BAKE_TARGET__")
        if node is None:
            node = nt.nodes.new('ShaderNodeTexImage')
            node.name = "__BAKE_TARGET__"
            node.location = (900, -350)
        node.image = image
        for n in nt.nodes:
            n.select = False
        node.select = True
        nt.nodes.active = node


def save_image_png(img, filepath, is_data=False):
    scene = bpy.context.scene
    scene.render.image_settings.file_format = 'PNG'
    scene.render.image_settings.color_mode = 'RGBA'
    scene.render.image_settings.color_depth = '8'
    if is_data:
        img.colorspace_settings.name = 'Non-Color'
    img.filepath_raw = filepath
    img.save_render(filepath) if False else img.save()


def bake_sheet_pbr(sheet_name, objs, all_mats, res=TEX_RES):
    """Bake 4 crisp 2K textures for a modular sheet:
      - {sheet_name}_Albedo.png (sRGB)
      - {sheet_name}_Normal.png (Tangent-space Linear)
      - {sheet_name}_MetallicSmoothness.png (Linear RGBA: R=Metallic, A=Smoothness=1-Roughness)
      - {sheet_name}_AO.png (Linear raytraced Cycles Ambient Occlusion)
    """
    t0 = time.time()
    print(f"[BAKE] === Starting sheet '{sheet_name}' ({len(objs)} modules, {res}x{res}) ===")

    # Place objects far apart during baking so they don't cast false AO onto each other!
    orig_locs = [obj.location.copy() for obj in objs]
    for i, obj in enumerate(objs):
        obj.location = Vector((i * 18.0, 0.0, 0.0))
        obj.hide_render = False
        obj.hide_viewport = False

    # Hide everything else from Cycles raytracing
    obj_set = set(objs)
    for o in bpy.data.objects:
        if o not in obj_set and o.type == 'MESH':
            o.hide_render = True

    smart_unwrap_group(objs, island_margin=0.014)

    # Select all objects in sheet for multi-object bake to shared image
    bpy.ops.object.select_all(action='DESELECT')
    for obj in objs:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]

    scene = bpy.context.scene
    scene.render.bake.margin = 12
    scene.render.bake.use_clear = True
    scene.render.bake.use_selected_to_active = False

    # 1. ALBEDO (DIFFUSE COLOR ONLY — evaluates 3D procedural concrete/rust/AO/pointiness!)
    img_alb = bpy.data.images.new(f"{sheet_name}_Albedo", width=res, height=res, alpha=False)
    img_alb.colorspace_settings.name = 'sRGB'
    prepare_bake_image_node(all_mats, img_alb)
    scene.cycles.samples = 4
    scene.render.bake.use_pass_direct = False
    scene.render.bake.use_pass_indirect = False
    scene.render.bake.use_pass_color = True
    bpy.ops.object.bake(type='DIFFUSE')
    alb_path = os.path.join(OUT_KIT_DIR, f"{sheet_name}_Albedo.png")
    img_alb.filepath_raw = alb_path
    img_alb.file_format = 'PNG'
    img_alb.save()
    print(f"  -> Albedo baked ({time.time() - t0:.1f}s)")

    # 2. RAYTRACED CYCLES AO
    t1 = time.time()
    img_ao = bpy.data.images.new(f"{sheet_name}_AO", width=res, height=res, alpha=False)
    img_ao.colorspace_settings.name = 'Non-Color'
    prepare_bake_image_node(all_mats, img_ao)
    scene.cycles.samples = 10
    bpy.ops.object.bake(type='AO')
    ao_path = os.path.join(OUT_KIT_DIR, f"{sheet_name}_AO.png")
    img_ao.filepath_raw = ao_path
    img_ao.file_format = 'PNG'
    img_ao.save()
    print(f"  -> AO baked ({time.time() - t1:.1f}s)")

    # 3. TANGENT-SPACE NORMAL MAP
    t2 = time.time()
    img_nrm = bpy.data.images.new(f"{sheet_name}_Normal", width=res, height=res, alpha=False)
    img_nrm.colorspace_settings.name = 'Non-Color'
    prepare_bake_image_node(all_mats, img_nrm)
    scene.cycles.samples = 1
    scene.render.bake.normal_space = 'TANGENT'
    bpy.ops.object.bake(type='NORMAL')
    nrm_path = os.path.join(OUT_KIT_DIR, f"{sheet_name}_Normal.png")
    img_nrm.filepath_raw = nrm_path
    img_nrm.file_format = 'PNG'
    img_nrm.save()
    print(f"  -> Normal baked ({time.time() - t2:.1f}s)")

    # 4. ROUGHNESS + METALLIC -> Combined Unity URP MetallicGlossMap (R=Metallic, A=1-Roughness)
    t3 = time.time()
    img_rgh = bpy.data.images.new(f"{sheet_name}_Rough", width=res, height=res, alpha=False)
    img_rgh.colorspace_settings.name = 'Non-Color'
    prepare_bake_image_node(all_mats, img_rgh)
    scene.cycles.samples = 1
    bpy.ops.object.bake(type='ROUGHNESS')
    rgh_px = np.array(img_rgh.pixels[:], dtype=np.float32).reshape((res, res, 4))

    # Temporarily route Metallic input into Emission to bake Metallic via EMIT pass!
    saved_links = []
    for m in all_mats:
        nt = m.node_tree
        bsdf = next((n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED'), None)
        out = next((n for n in nt.nodes if n.type == 'OUTPUT_MATERIAL'), None)
        if bsdf is None or out is None:
            continue
        em = nt.nodes.new('ShaderNodeEmission')
        em.name = "__TEMP_MET_EMIT__"
        met_in = bsdf.inputs['Metallic']
        if met_in.is_linked:
            src_sock = met_in.links[0].from_socket
            nt.links.new(src_sock, em.inputs['Color'])
        else:
            v = met_in.default_value
            em.inputs['Color'].default_value = (v, v, v, 1.0)
        # Re-link output to emission
        old_link = out.inputs['Surface'].links[0].from_socket
        nt.links.new(em.outputs['Emission'], out.inputs['Surface'])
        saved_links.append((nt, out, old_link, em))

    img_met = bpy.data.images.new(f"{sheet_name}_Met", width=res, height=res, alpha=False)
    img_met.colorspace_settings.name = 'Non-Color'
    prepare_bake_image_node(all_mats, img_met)
    scene.cycles.samples = 1
    bpy.ops.object.bake(type='EMIT')
    met_px = np.array(img_met.pixels[:], dtype=np.float32).reshape((res, res, 4))

    # Restore shader outputs
    for nt, out, old_link, em in saved_links:
        nt.links.new(old_link, out.inputs['Surface'])
        nt.nodes.remove(em)

    # Pack Unity URP MetallicGlossMap: R=Metallic, G=Metallic, B=Metallic, A=Smoothness (1 - Roughness)
    ms_px = np.empty((res, res, 4), dtype=np.float32)
    m_val = np.clip(met_px[:, :, 0], 0.0, 1.0)
    s_val = np.clip(1.0 - rgh_px[:, :, 0], 0.04, 0.92)
    ms_px[:, :, 0] = m_val
    ms_px[:, :, 1] = m_val
    ms_px[:, :, 2] = m_val
    ms_px[:, :, 3] = s_val

    ms_path = os.path.join(OUT_KIT_DIR, f"{sheet_name}_MetallicSmoothness.png")
    write_rgba_png(ms_path, ms_px)
    print(f"  -> MetallicSmoothness baked ({time.time() - t3:.1f}s)")

    # Assign a single unified baked material slot per exported module so Unity gets 1 draw call per module!
    baked_mat = bpy.data.materials.new(f"Mat_{sheet_name}")
    baked_mat.use_nodes = True
    bnt = baked_mat.node_tree
    bsdf_b = bnt.nodes.get("Principled BSDF")
    t_alb = bnt.nodes.new('ShaderNodeTexImage')
    t_alb.image = img_alb
    bnt.links.new(t_alb.outputs['Color'], bsdf_b.inputs['Base Color'])

    # Restore original positions & unhide
    for i, obj in enumerate(objs):
        obj.location = orig_locs[i]
    for o in bpy.data.objects:
        if o.type == 'MESH':
            o.hide_render = False

    # Export each module cleanly to individual FBX at origin (0,0,0) with single baked material slot!
    for obj in objs:
        orig_mats = list(obj.data.materials)
        obj.data.materials.clear()
        obj.data.materials.append(baked_mat)

        saved_loc = obj.location.copy()
        obj.location = Vector((0.0, 0.0, 0.0))
        bpy.ops.object.select_all(action='DESELECT')
        obj.select_set(True)
        bpy.context.view_layer.objects.active = obj

        fbx_path = os.path.join(OUT_KIT_DIR, f"{obj.name}.fbx")
        bpy.ops.export_scene.fbx(
            filepath=fbx_path,
            use_selection=True,
            object_types={'MESH'},
            apply_unit_scale=True,
            global_scale=1.0,
            apply_scale_options='FBX_SCALE_ALL',
            axis_forward='-Z',
            axis_up='Y',
            use_mesh_modifiers=True,
            mesh_smooth_type='FACE',
            use_tspace=True,
            bake_space_transform=True,
            path_mode='AUTO',
            embed_textures=False,
        )
        obj.location = saved_loc
        # Restore procedural materials for Blender preview render
        obj.data.materials.clear()
        for om in orig_mats:
            obj.data.materials.append(om)
        print(f"  -> Exported {obj.name}.fbx ({len(obj.data.polygons)} polys)")

    # Free temporary images to keep RAM clean
    for im in (img_rgh, img_met):
        bpy.data.images.remove(im)


# ==============================================================================
# ASSEMBLE FULL 4x3 MODULAR BUILDING IN BLENDER FOR CYCLES BEAUTY PREVIEW
# ==============================================================================

def render_modular_building_preview(modules):
    """Assemble the exact 4x3 (9.6m x 7.2m) modular building + 1 blast wall in Blender
    and render both Exterior Isometric and Interior Cutaway beauty previews!"""
    print("[PREVIEW] Assembling 4x3 modular industrial building for Cycles preview...")
    col_prev = bpy.data.collections.new("PreviewAssembly")
    bpy.context.scene.collection.children.link(col_prev)

    # Hide source template modules from render
    for obj in modules.values():
        obj.hide_render = True

    def place(mod_name, loc, rot_z_deg=0.0, parent_list=None):
        src = modules[mod_name]
        dup = src.copy()
        dup.data = src.data
        dup.location = Vector(loc)
        dup.rotation_euler = Euler((0.0, 0.0, math.radians(rot_z_deg)), 'XYZ')
        dup.hide_render = False
        col_prev.objects.link(dup)
        if parent_list is not None:
            parent_list.append(dup)
        return dup

    # Grid: 4 bays in X (-3.6, -1.2, +1.2, +3.6 -> total 9.6m), 3 bays in Y (-2.4, 0.0, +2.4 -> total 7.2m)
    bx_list = [-3.6, -1.2, 1.2, 3.6]
    by_list = [-2.4, 0.0, 2.4]
    hx, hy = 4.8, 3.6

    # Floor tiles (4 x 3)
    for bx in bx_list:
        for by in by_list:
            place("Mod_Floor_Tile", (bx, by, 0.0))

    # South facade (y = -hy, facing -Y) -> rot_z = 0
    south_bays = ["Mod_Wall_Window", "Mod_Wall_DoorPortal", "Mod_Wall_Window", "Mod_Wall_Solid"]
    for bx, mname in zip(bx_list, south_bays):
        place(mname, (bx, -hy, 0.0), 0.0)

    # North facade (y = +hy, facing +Y) -> rot_z = 180
    north_bays = ["Mod_Wall_Solid", "Mod_Wall_Window", "Mod_Wall_Window", "Mod_Wall_Solid"]
    for bx, mname in zip(bx_list, north_bays):
        place(mname, (bx, hy, 0.0), 180.0)

    # East facade (x = +hx, facing +X) -> rot_z = +90 (since -Y rotated +90 around Z becomes +X)
    east_bays = ["Mod_Wall_Solid", "Mod_Wall_DoorPortal", "Mod_Wall_Window"]
    for by, mname in zip(by_list, east_bays):
        place(mname, (hx, by, 0.0), 90.0)

    # West facade (x = -hx, facing -X) -> rot_z = -90 (since -Y rotated -90 around Z becomes -X)
    west_bays = ["Mod_Wall_Window", "Mod_Wall_Solid", "Mod_Wall_Solid"]
    for by, mname in zip(by_list, west_bays):
        place(mname, (-hx, by, 0.0), -90.0)

    # 4 Corner Columns
    for cx in (-hx, hx):
        for cy in (-hy, hy):
            place("Mod_Column_Corner", (cx, cy, 0.0))

    # Mid bay pilasters along all 4 walls
    for mx in (-2.4, 0.0, 2.4):
        place("Mod_Column_Mid", (mx, -hy, 0.0), 0.0)
        place("Mod_Column_Mid", (mx, hy, 0.0), 180.0)
    for my in (-1.2, 1.2):
        place("Mod_Column_Mid", (hx, my, 0.0), 90.0)
        place("Mod_Column_Mid", (-hx, my, 0.0), -90.0)

    # Exterior access ladder on East wall South bay
    place("Mod_Exterior_Ladder", (hx + WALL_T * 0.5 + 0.21, -2.4, 0.0), 90.0)

    # Interior NW workbench + breaker cabinet assembly
    place("Mod_Interior_Workbench", (-2.6, 2.35, 0.06), 0.0)

    # Roof assembly (can be hidden for interior cutaway preview!)
    roof_objs = []
    for bx in bx_list:
        for by in by_list:
            place("Mod_Roof_Panel", (bx, by, WALL_H), 0.0, roof_objs)
    for bx in bx_list:
        place("Mod_Roof_Parapet", (bx, -hy, WALL_H), 0.0, roof_objs)
        place("Mod_Roof_Parapet", (bx, hy, WALL_H), 180.0, roof_objs)
    for by in by_list:
        place("Mod_Roof_Parapet", (hx, by, WALL_H), 90.0, roof_objs)
        place("Mod_Roof_Parapet", (-hx, by, WALL_H), -90.0, roof_objs)
    place("Mod_Roof_Skylight", (1.2, 0.0, WALL_H + 0.26), 0.0, roof_objs)
    place("Mod_Roof_HVAC", (-2.2, 1.35, WALL_H + 0.26), 0.0, roof_objs)

    # Place a matching modular T-wall blast barrier nearby in foreground/right
    place("Mod_BlastWall_Section", (5.8, -6.2, 0.0), 22.0)

    # Ground yard plane for clean preview lighting
    bpy.ops.mesh.primitive_plane_add(size=45.0, location=(0.0, 0.0, -0.005))
    gnd = bpy.context.active_object
    gnd.data.materials.append(modules["Mod_Floor_Tile"].data.materials[0])

    # Warm LDOE-style directional sun + soft cool sky light
    sun_data = bpy.data.lights.new("Sun", type='SUN')
    sun_data.energy = 3.6
    sun_data.color = (1.0, 0.94, 0.84)
    sun_data.angle = math.radians(2.5)
    sun = bpy.data.objects.new("Sun", sun_data)
    sun.rotation_euler = Euler((math.radians(48), math.radians(15), math.radians(-38)), 'XYZ')
    bpy.context.collection.objects.link(sun)

    scene = bpy.context.scene
    scene.world.use_nodes = True
    bg = scene.world.node_tree.nodes.get("Background")
    if bg:
        bg.inputs['Color'].default_value = (0.38, 0.44, 0.50, 1.0)
        bg.inputs['Strength'].default_value = 0.75

    cam_data = bpy.data.cameras.new("PreviewCam")
    cam_data.lens = 42.0
    cam = bpy.data.objects.new("PreviewCam", cam_data)
    bpy.context.collection.objects.link(cam)
    scene.camera = cam

    def aim_camera(pos, target):
        cam.location = Vector(pos)
        direction = Vector(target) - cam.location
        cam.rotation_euler = direction.to_track_quat('-Z', 'Y').to_euler()

    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    scene.render.image_settings.file_format = 'PNG'
    scene.cycles.samples = 24
    scene.view_settings.view_transform = 'Filmic'
    scene.view_settings.look = 'None'

    # Render 1: Exterior Isometric 3/4 (showing South + East entrances, windows, roof skylight/HVAC, blast wall!)
    aim_camera((12.8, -13.2, 11.4), (0.8, -0.4, 1.5))
    scene.render.filepath = os.path.join(PREVIEW_DIR, "modular_kit_preview_exterior.png")
    bpy.ops.render.render(write_still=True)

    # Render 2: Interior Cutaway (RoofGroup hidden, close view of floor tiles, workbench, windows, doorways!)
    for ro in roof_objs:
        ro.hide_render = True
    aim_camera((9.2, -9.8, 9.8), (-0.4, 0.4, 1.1))
    scene.render.filepath = os.path.join(PREVIEW_DIR, "modular_kit_preview_interior.png")
    bpy.ops.render.render(write_still=True)

    print("[PREVIEW] Saved exterior & interior Cycles beauty previews!")


def main():
    t_start = time.time()
    clear_scene()
    setup_cycles(samples=8)
    mats = create_procedural_materials()

    print("[BUILD] Generating 13 modular industrial architectural meshes...")
    modules = {
        "Mod_Wall_Solid": build_mod_wall_solid(mats),
        "Mod_Wall_Window": build_mod_wall_window(mats),
        "Mod_Wall_DoorPortal": build_mod_wall_door_portal(mats),
        "Mod_Column_Corner": build_mod_column_corner(mats),
        "Mod_Column_Mid": build_mod_column_mid(mats),
        "Mod_Floor_Tile": build_mod_floor_tile(mats),
        "Mod_Roof_Parapet": build_mod_roof_parapet(mats),
        "Mod_Roof_Panel": build_mod_roof_panel(mats),
        "Mod_Roof_Skylight": build_mod_roof_skylight(mats),
        "Mod_Roof_HVAC": build_mod_roof_hvac(mats),
        "Mod_Exterior_Ladder": build_mod_exterior_ladder(mats),
        "Mod_Interior_Workbench": build_mod_interior_workbench(mats),
        "Mod_BlastWall_Section": build_mod_blast_wall_section(mats),
    }

    total_polys = sum(len(o.data.polygons) for o in modules.values())
    print(f"[BUILD] Created {len(modules)} modular meshes, total {total_polys} polygons.")

    # Bake 4 crisp 2K PBR texture sheets + export individual Unity FBX assets
    bake_sheet_pbr(
        "KitSheet_Walls",
        [modules["Mod_Wall_Solid"], modules["Mod_Wall_Window"], modules["Mod_Wall_DoorPortal"]],
        mats,
        res=TEX_RES,
    )
    bake_sheet_pbr(
        "KitSheet_Structure",
        [modules["Mod_Column_Corner"], modules["Mod_Column_Mid"], modules["Mod_Floor_Tile"], modules["Mod_Roof_Parapet"]],
        mats,
        res=TEX_RES,
    )
    bake_sheet_pbr(
        "KitSheet_RoofProps",
        [modules["Mod_Roof_Panel"], modules["Mod_Roof_Skylight"], modules["Mod_Roof_HVAC"], modules["Mod_Exterior_Ladder"]],
        mats,
        res=TEX_RES,
    )
    bake_sheet_pbr(
        "KitSheet_TacticalInterior",
        [modules["Mod_BlastWall_Section"], modules["Mod_Interior_Workbench"]],
        mats,
        res=TEX_RES,
    )

    # Render Cycles beauty previews before opening Unity
    render_modular_building_preview(modules)

    print(f"[DONE] Modular industrial building kit complete in {time.time() - t_start:.1f}s -> {OUT_KIT_DIR}")


if __name__ == "__main__":
    main()
