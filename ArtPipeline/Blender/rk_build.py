# Rust rocks for the world generation (F67). Every model = a few convex blobs fused by a voxel remesh, rounded,
# lumpy, with thin strata eroded on the sides (sedimentary rock), baked from a detailed high-poly.
# <Model> (empty root) > Body (single textured material M_<Model>)
#                      > Collider (simplified mesh, becomes an invisible MeshCollider in Unity : ModelImportSetup)
# Kits : one Unity folder per family (Rock_Small/, Rock_Medium/, Rock_Large/, Rock_Arch/...), one texture set per model.
# Pipeline (see Instructions/Pipeline 3D/09 - Textures, "Rochers") :
#   1. shape : convex blobs -> voxel remesh -> smooth -> large noise along the normal -> voxel remesh (no fold)
#   2. high-poly (~220 k vertices) : + strata grooves, per-layer recess, pits, fine grain
#   3. game mesh : the shape remeshed for the triangle budget, shrinkwrapped onto the high-poly, smart UV
#   4. Cycles node material on the high-poly, baked to BaseColor / Normal / MetallicSmoothness
# Sizes : "unit" is the size of the features (m) ; 1 = the validated medium rock. Everything that shapes the rock
# (voxels, lumps, pits, cavities) scales with it ; the colour noises stay absolute so every rock shares one material.
import bpy, bmesh, math, os
import numpy as np
from mathutils import Vector, Matrix, noise as mn

PROJ = r"F:/Users/Richard/Documents/Richard/Dev/Jeux/Projets Unity/Space Survival"

def srgb(h): return np.array([int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)])
ROCK, ROCK_L, ROCK_D = srgb("#b5562d"), srgb("#c98b5a"), srgb("#7e3a20")
DUST = srgb("#c99a72")

GIANT = dict(tex=2048, hp_verts=600000, lo_k=1.2, uv_margin=0.01)   # lo_k : the voxel remesh gives ~1.5x the aimed triangles
SMALL = dict(kind="boulder", unit=0.3, strata=0.05, sink=0.05, tris=600, tex=1024)
MEDIUM = dict(kind="boulder", unit=1.0, strata=0.11, sink=0.18, tris=3800, tex=2048)
LARGE = dict(kind="boulder", unit=2.0, strata=0.20, sink=0.40, tris=7000, tex=2048, extra=2, smooth=2, lump=0.7)
MODELS = {
    "Rock_Small_01":  dict(SMALL, seed=101, size=(0.72, 0.58, 0.48), points=16),
    "Rock_Small_02":  dict(SMALL, seed=102, size=(0.95, 0.55, 0.40), points=14),
    "Rock_Small_03":  dict(SMALL, seed=103, size=(0.62, 0.58, 0.55), points=18),
    "Rock_Small_04":  dict(SMALL, seed=104, size=(1.10, 0.80, 0.32), points=14, smooth=3),
    # the validated rock (seed 33), the other two picked from a board of seeds
    "Rock_Medium_01": dict(MEDIUM, seed=33, size=(2.3, 1.8, 1.7), points=18, hp_voxel=0.008, lo_voxel=0.07),
    "Rock_Medium_02": dict(MEDIUM, seed=12, size=(2.6, 1.6, 1.3), points=18),
    "Rock_Medium_03": dict(MEDIUM, seed=58, size=(2.1, 1.9, 1.9), points=16),
    "Rock_Large_01":  dict(LARGE, seed=201, size=(5.0, 4.0, 3.2), points=14),
    "Rock_Large_02":  dict(LARGE, seed=202, size=(6.2, 3.4, 2.6), points=14),
    "Rock_Large_03":  dict(LARGE, seed=203, size=(4.2, 4.0, 4.4), points=13),
    # arch = a rock fin pierced by an opening (boolean), not a bent tube
    "Rock_Arch_01":   dict(kind="arch", seed=301, unit=1.2, strata=0.16, sink=0.4, tris=9000, tex=2048, lump=0.8,
                           span=3.2, height=4.4, beam=1.3, leg=1.6, depth=2.0, smooth=6),
    "Rock_Arch_02":   dict(kind="arch", seed=302, unit=1.6, strata=0.22, sink=0.5, tris=12000, tex=2048, lump=0.8,
                           span=6.5, height=7.0, beam=1.9, leg=2.4, depth=2.8, smooth=6),
    # cols : (x, y, height, foot radius, neck radius, cap radius)
    "Rock_Hoodoo_01": dict(kind="hoodoo", seed=401, unit=0.8, strata=0.14, sink=0.3, tris=5000, tex=2048,
                           cols=[(0.0, 0.0, 4.2, 1.25, 0.6, 1.05)], mound=(2.8, 2.6, 0.9)),
    "Rock_Hoodoo_02": dict(kind="hoodoo", seed=402, unit=0.8, strata=0.14, sink=0.3, tris=7000, tex=2048,
                           cols=[(-0.8, 0.1, 5.2, 1.3, 0.62, 1.1), (1.0, -0.2, 3.4, 1.1, 0.52, 0.9)], mound=(3.6, 2.4, 1.1)),
    "Rock_Balanced_01": dict(kind="balanced", seed=501, unit=1.0, strata=0.13, sink=0.3, tris=6000, tex=2048,
                             pedestal=(2.3, 1.2, 0.6), top=(1.5, 1.1, 1.0)),
    "Rock_Spire_01":  dict(kind="spire", seed=601, unit=0.9, strata=0.16, sink=0.4, tris=6000, tex=2048,
                           height=7.5, base=1.5, tip=0.55, lean=(0.25, 0.1)),
    "Rock_Scree_01":  dict(kind="scree", seed=701, unit=0.45, strata=0.07, sink=0.15, tris=9000, tex=2048, smooth=2,
                           foot=(4.0, 3.0), mound=1.3, blocks=55, lump=0.6),
    "Rock_Slab_01":   dict(kind="slab", seed=801, unit=0.7, strata=0.07, sink=0.3, tris=5000, tex=2048, smooth=3,
                           foot=(4.8, 3.4), thick=0.45, top=0.18, pieces=6, gap=0.07, lump=0.5),
    "Rock_Outcrop_01": dict(kind="outcrop", seed=901, unit=1.1, strata=0.12, sink=0.9, tris=8000, tex=2048,
                            length=6.5, width=3.2, layers=4, dip=22.0),
    # ---- giants (cliff dressing). Origin = ground at the front foot, front = -Y (Unity +Z), buried by "sink".
    # cliff pieces : a wall of chunky blocks (planar faces), deep enough to be pushed into the slope
    "Rock_Cliff_01":  dict(GIANT, kind="cliff", seed=1001, unit=3.5, strata=0.5, sink=2.0, tris=18000,
                           width=20, height=15, depth=8, cols=6, smooth=5, lump=1.2),
    "Rock_Cliff_02":  dict(GIANT, kind="cliff", seed=1002, unit=3.5, strata=0.5, sink=2.0, tris=18000,
                           width=26, height=11, depth=8, cols=8, smooth=5, lump=1.2),
    "Rock_Cliff_03":  dict(GIANT, kind="cliff", seed=1003, unit=3.5, strata=0.5, sink=2.0, tris=18000,
                           width=18, height=17, depth=10, cols=6, bend=80.0, smooth=5, lump=1.2),     # rounded end of a plateau tongue
    "Rock_Giant_01":  dict(GIANT, kind="boulder", seed=1101, unit=3.0, strata=0.4, sink=1.2, tris=14000,
                           size=(13, 10, 8.5), points=14, extra=2, smooth=2, lump=0.7),
    "Rock_Giant_02":  dict(GIANT, kind="boulder", seed=1102, unit=3.0, strata=0.4, sink=1.2, tris=14000,
                           size=(18, 11.5, 9), points=14, extra=2, smooth=2, lump=0.7),
    "Rock_Giant_03":  dict(GIANT, kind="boulder", seed=1103, unit=3.0, strata=0.4, sink=1.2, tris=14000,
                           size=(11, 10.5, 13), points=13, extra=2, smooth=2, lump=0.7),
    # buttes and mesa : flat-topped towers of stacked layers on a talus skirt ; cols = (x, y, height, foot r, top r)
    "Rock_Butte_01":  dict(GIANT, kind="butte", seed=1201, unit=4.0, strata=0.6, sink=2.0, tris=20000, step=3.2,
                           cols=[(0, 0, 24, 9.0, 7.5)], talus=(26, 24, 5), smooth=6, lump=1.2),
    "Rock_Butte_02":  dict(GIANT, kind="butte", seed=1202, unit=4.0, strata=0.6, sink=2.0, tris=20000, step=3.0,
                           cols=[(0, 0, 30, 8.0, 6.0)], talus=(24, 22, 6), smooth=6, lump=1.2),
    "Rock_Mesa_01":   dict(GIANT, kind="butte", seed=1203, unit=4.0, strata=0.6, sink=2.0, tris=20000, step=3.0,
                           cols=[(-7, 0, 18, 10.0, 9.0), (6, 1.5, 17, 9.5, 8.5), (16, -1, 15, 7.0, 6.0)], talus=(44, 26, 4), smooth=6, lump=1.2),
    # overhangs : a hard top layer sticking out over a hollow carved under it (rock shelter)
    "Rock_Ledge_01":  dict(GIANT, kind="ledge", seed=1301, unit=2.5, strata=0.35, sink=1.0, tris=16000,
                           width=14, height=7, depth=6, cap=1.6, over=3.0, hollow=2.5, smooth=5, lump=1.2),
    # ---- cliff kit (Instructions/Génération du terrain, 2026-11-24) : large fractured blocks, interesting from every
    # side ("6-sided"), rotated on the 3 axes and half sunk into the slopes by the generation. No strata in the model
    # (bands=False : the strata come from a world-space shader), no baked dust (rotation), origin at the centre.
    "Rock_Block_01":  dict(GIANT, kind="block", seed=1404, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=20000, size=(12.0, 9.0, 8.0), layers=(4, 6), chips=0, smooth=1, lump=0.35, pits=0.25),
    # cliff massif : pillars that stand out and gullies that recede, several metres deep, on a back mass that goes into
    # the slope ; shared beds (the same layers in every pillar), ledges sticking out. Origin = ground at the front of the
    # back mass, front = -Y (Unity +Z), buried by "sink". Never a flat wall.
    "Rock_Massif_01": dict(GIANT, kind="massif", seed=1501, unit=3.5, strata=0.0, bands=False, sink=2.0, tris=24000,
                           width=24.0, height=20.0, depth=12.0, pillars=3, smooth=1, lump=0.35, pits=0.25),
    # cliff face : one tall near-vertical face (no steps), columns between vertical joints standing out or receding,
    # deep clefts, shared beds with ledge lines, slight batter, uneven skyline. Origin = ground at the foot, front = -Y.
    "Rock_Face_01":   dict(GIANT, kind="face", seed=1701, unit=3.5, strata=0.0, bands=False, sink=2.0, tris=30000,
                           hp_verts=800000, width=30.0, height=26.0, depth=9.0, batter=0.06, smooth=1, lump=0.35, pits=0.25),
    # chalk cliff chunk (Normandy) : mega-asset of the cliff kit, assembled by the generation (rotated, scaled 0.5-3,
    # overlapping, half sunk in the heightmap cliff). Large flat fracture faces, vertical flutes, origin at the centre.
    "Rock_Chalk_01":  dict(GIANT, kind="chalk", seed=1801, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=18000, size=(12.0, 9.0, 15.0), smooth=1, lump=0.25, pits=0.12, flutes=0.03),
    # large face : one tall flat front (-Y) over the whole piece, the step mass behind it, few oblique breaks
    "Rock_Chalk_02":  dict(GIANT, kind="chalk", seed=1802, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=20000, size=(16.0, 8.0, 20.0), smooth=1, lump=0.25, pits=0.12, flutes=0.03,
                           variant=dict(fixed=[((0, -1, 0.03), 0.85)], obliques=(1, 3), second="back")),
    # corner : two flat faces (-Y and -X) meeting on a vertical edge, the edge points to (-1, -1)
    "Rock_Chalk_03":  dict(GIANT, kind="chalk", seed=1803, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=18000, size=(12.0, 12.0, 18.0), smooth=1, lump=0.25, pits=0.12, flutes=0.03,
                           variant=dict(fixed=[((0, -1, 0.03), 0.8), ((-1, 0, 0.03), 0.8)], obliques=(1, 3), second="back")),
    # top rim : wide and low, flat top, the front leaning out over its foot (overhang), no step mass
    "Rock_Chalk_04":  dict(GIANT, kind="chalk", seed=1804, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=16000, size=(18.0, 11.0, 7.0), smooth=1, lump=0.25, pits=0.12, flutes=0.03,
                           variant=dict(fixed=[((0, 0, 1), 0.95), ((0, -1, -0.3), 0.88)], obliques=(1, 3), second="none")),
    # ---- other cliff kits (2026-11-25), same method as the chalk : mega-blocks assembled by the generation
    # massive sandstone (Zion) : rounded monoliths, smooth bulging faces, few far-apart joints
    "Rock_Sandstone_01": dict(GIANT, kind="chalk", seed=1901, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=18000, size=(14.0, 12.0, 18.0), smooth=2, lump=0.6, pits=0.2, round=0.9,
                           variant=dict(obliques=(1, 3))),
    "Rock_Sandstone_02": dict(GIANT, kind="chalk", seed=1902, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=20000, size=(18.0, 10.0, 22.0), smooth=2, lump=0.6, pits=0.2, round=0.9,
                           variant=dict(fixed=[((0, -1, 0.05), 0.9)], obliques=(1, 2), second="back")),
    "Rock_Sandstone_03": dict(GIANT, kind="chalk", seed=1903, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=16000, size=(20.0, 14.0, 10.0), smooth=2, lump=0.6, pits=0.2, round=1.4,
                           variant=dict(obliques=(0, 2), second="none")),
    # castellated columns (Charyn) : clusters of pillars, a face of pillars on a back mass, a lone tower
    "Rock_Column_01": dict(GIANT, kind="columns", seed=2001, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=20000, width=12.0, height=20.0, depth=7.0, count=(4, 5), smooth=1, lump=0.3, pits=0.15),
    "Rock_Column_02": dict(GIANT, kind="columns", seed=2002, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=22000, width=18.0, height=22.0, depth=8.0, count=(5, 7), back=True, smooth=1, lump=0.3, pits=0.15),
    "Rock_Column_03": dict(GIANT, kind="columns", seed=2003, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=14000, width=5.0, height=18.0, depth=5.0, count=(1, 2), smooth=1, lump=0.3, pits=0.15),
    # bedded limestone (Grand Canyon rim) : thick hard beds, few chips, a top bed overhanging
    "Rock_Limestone_01": dict(GIANT, kind="block", seed=2101, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=18000, size=(14.0, 11.0, 12.0), layers=(2, 3), chips=0, smooth=1, lump=0.3, pits=0.2),
    "Rock_Limestone_02": dict(GIANT, kind="block", seed=2102, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=20000, size=(16.0, 9.0, 16.0), layers=(3, 4), chips=0, smooth=1, lump=0.3, pits=0.2),
    "Rock_Limestone_03": dict(GIANT, kind="block", seed=2103, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=16000, size=(18.0, 12.0, 7.0), layers=(2, 2), chips=0, top_jut=(1.12, 1.22),
                           smooth=1, lump=0.3, pits=0.2),
    # thin-bedded flaking sandstone (with Rock_Block_01) : many thin slabs, a tall face, a low rim
    "Rock_Layered_01": dict(GIANT, kind="block", seed=2201, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=20000, size=(15.0, 9.0, 18.0), layers=(8, 11), chips=0, smooth=1, lump=0.35, pits=0.25),
    "Rock_Layered_02": dict(GIANT, kind="block", seed=2202, unit=3.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=16000, size=(16.0, 11.0, 6.0), layers=(4, 5), chips=0, top_jut=(1.05, 1.15),
                           smooth=1, lump=0.35, pits=0.25),
    # ---- wind-eroded mega-blocks (2026-11-25) : 3-5 of them make a whole cliff ; rounded, alcoves (tafoni), a notch
    # at the foot, horizontal grooves. Front = -Y, origin at the centre, placed upright (the grooves stay horizontal).
    "Rock_Eroded_01": dict(GIANT, kind="eroded", seed=2301, unit=5.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=30000, hp_verts=900000, size=(36.0, 18.0, 30.0), masses=(2, 4), tafoni=(6, 10),
                           round=1.2, round_it=8, smooth=1, lump=0.5, pits=0.3, notch=1.8, grooves=1.1, groove_step=3.5),
    "Rock_Eroded_02": dict(GIANT, kind="eroded", seed=2302, unit=5.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=30000, hp_verts=900000, size=(28.0, 22.0, 26.0), masses=(2, 4), tafoni=(4, 7),
                           round=1.2, round_it=8, smooth=1, lump=0.5, pits=0.3, notch=1.5, grooves=0.6, groove_step=4.0),
    "Rock_Eroded_03": dict(GIANT, kind="eroded", seed=2303, unit=5.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=26000, hp_verts=900000, size=(42.0, 20.0, 18.0), masses=(1, 2), tafoni=(3, 6),
                           round=1.2, round_it=8, smooth=1, lump=0.5, pits=0.3, notch=2.2, grooves=0.5, groove_step=3.0),
    # full-height eroded walls : wide, the lumps all reaching near the top, a back mass over the whole width and ends
    # that overlap the neighbours : no gap showing the terrain behind ; smaller alcoves, a shallow notch
    "Rock_Eroded_04": dict(GIANT, kind="eroded", seed=2304, unit=5.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=32000, hp_verts=900000, size=(48.0, 22.0, 34.0), masses=(1, 3), tafoni=(5, 9),
                           lump_h=(0.82, 1.0), backfill=0.9, round=1.2, round_it=8, smooth=1, lump=0.5, pits=0.3,
                           notch=0.9, grooves=1.0, groove_step=3.5, taf_k=0.6),
    "Rock_Eroded_05": dict(GIANT, kind="eroded", seed=2305, unit=5.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=32000, hp_verts=900000, size=(40.0, 24.0, 32.0), masses=(1, 3), tafoni=(4, 8),
                           lump_h=(0.82, 1.0), backfill=0.9, round=1.2, round_it=8, smooth=1, lump=0.5, pits=0.3,
                           notch=0.8, grooves=0.9, groove_step=4.0, taf_k=0.6),
    "Rock_Eroded_06": dict(GIANT, kind="eroded", seed=2306, unit=5.0, strata=0.0, bands=False, dust=False, center=True,
                           sink=0.0, tris=32000, hp_verts=900000, size=(56.0, 22.0, 30.0), masses=(1, 2), tafoni=(5, 9),
                           lump_h=(0.85, 1.0), backfill=0.92, round=1.2, round_it=8, smooth=1, lump=0.5, pits=0.3,
                           notch=0.8, grooves=1.0, groove_step=3.0, taf_k=0.6),
    "Rock_Ledge_02":  dict(GIANT, kind="ledge", seed=1302, unit=2.5, strata=0.35, sink=1.0, tris=16000,
                           width=20, height=10, depth=7, cap=2.2, over=4.5, hollow=3.5, smooth=5, lump=1.2),
}

def family(model): return model.rsplit("_", 1)[0]

def sstep(a, b, x):
    t = np.clip((x - a) / (b - a), 0.0, 1.0); return t * t * (3 - 2 * t)

# ------------------------------------------------------------------ helpers
def sel_only(ob):
    for o in bpy.context.view_layer.objects: o.select_set(False)
    ob.select_set(True); bpy.context.view_layer.objects.active = ob

def apply_mod(ob, kind, **kw):
    sel_only(ob)
    m = ob.modifiers.new("m", kind)
    for k, v in kw.items(): setattr(m, k, v)
    bpy.ops.object.modifier_apply(modifier=m.name)

def remesh(ob, voxel):
    apply_mod(ob, "REMESH", mode="VOXEL", voxel_size=voxel, adaptivity=0.0)

def verts_normals(me):
    n = len(me.vertices)
    co = np.zeros(n * 3); me.vertices.foreach_get("co", co)
    nr = np.zeros(n * 3); me.vertices.foreach_get("normal", nr)
    return co.reshape(-1, 3), nr.reshape(-1, 3)

def set_co(me, co):
    me.vertices.foreach_set("co", co.ravel()); me.update()

def fbm(p, off, freq, oct_=4):
    return np.array([mn.fractal(Vector(q) * freq + off, 0.7, 2.0, oct_) for q in p])

def area(me):
    bm = bmesh.new(); bm.from_mesh(me); a = sum(f.calc_area() for f in bm.faces); bm.free(); return a

def copy_ob(src, name, col):
    ob = src.copy(); ob.data = src.data.copy(); ob.name = name; ob.data.name = name; col.objects.link(ob); return ob

# ------------------------------------------------------------------ blobs (convex hulls)
def blob(bm, rng, c, radii, n=18, squash=0.7, jit=(0.9, 1.0), rot=None):
    """Convex hull of n random points on an ellipsoid (radii), flatter bottom half, rotated (matrix) and moved to c."""
    d = rng.normal(size=(n, 3)); d /= np.linalg.norm(d, axis=1)[:, None]
    d *= rng.uniform(*jit, (n, 1))
    p = d * np.array(radii)
    p[:, 2] = np.where(p[:, 2] < 0, p[:, 2] * squash, p[:, 2])
    if rot is not None: p = p @ np.array(rot).T
    hull(bm, p + np.array(c))

def hull(bm, pts):
    vs = [bm.verts.new(q) for q in pts]
    res = bmesh.ops.convex_hull(bm, input=vs)
    loose = list({v for v in res["geom_interior"] + res["geom_unused"] if isinstance(v, bmesh.types.BMVert)})
    if loose: bmesh.ops.delete(bm, geom=loose, context="VERTS")

def rot_z(a): c, s = math.cos(a), math.sin(a); return ((c, -s, 0), (s, c, 0), (0, 0, 1))

def k_boulder(bm, rng, r):
    sx, sy, sz = r["size"]
    blob(bm, rng, (0, 0, 0), (sx / 2, sy / 2, sz / 2), n=r["points"])
    # large rocks : a couple of secondary masses fused into the main one (broken silhouette)
    for _ in range(r.get("extra", 0)):
        k = rng.uniform(0.45, 0.65)
        c = rng.uniform(-0.3, 0.3, 3) * np.array([sx, sy, sz * 0.4]) + (0, 0, -sz * 0.12)
        blob(bm, rng, c, (sx / 2 * k, sy / 2 * k, sz / 2 * k * 1.1), n=14, rot=rot_z(rng.uniform(0, 6.3)))

def k_arch(bm, rng, r):
    """A rock fin (blobs side by side along X, highest over the opening, lower shoulders), pierced by an opening
    that reaches the ground : the cutter is returned and subtracted by shape()."""
    H, D, w, leg, span = r["height"], r["depth"], r["beam"], r["leg"], r["span"]
    half = span / 2 + leg
    n = 7
    for i in range(n):
        t = i / (n - 1)
        x = -half + t * 2 * half
        h = H * (0.7 + 0.3 * math.sin(math.pi * t) ** 0.6) * rng.uniform(0.95, 1.03)
        rx = 2 * half / (n - 1) * 0.85
        blob(bm, rng, (x, rng.uniform(-0.06, 0.06) * D, h / 2 - 0.4), (rx, D / 2 * rng.uniform(0.9, 1.05), h / 2 + 0.2),
             n=26, squash=1.0, rot=rot_z(rng.uniform(-0.12, 0.12)))
    # the lintel : one long flattened mass over the opening (no notch between two blobs)
    blob(bm, rng, (rng.uniform(-0.1, 0.1) * span, 0, H - w * 0.8), (span / 2 + leg * 0.4, D / 2 * 1.02, w * 0.85),
         n=18, squash=1.0, rot=rot_z(rng.uniform(-0.06, 0.06)))
    # heavier feet (one more than the other)
    for side, k in ((-1, rng.uniform(1.0, 1.2)), (1, rng.uniform(0.85, 1.0))):
        blob(bm, rng, (side * (span / 2 + leg * 0.6), 0, 0.1), (leg * 0.8 * k, D * 0.62 * k, leg * 0.7 * k), n=16)
    # opening : a rounded vault from below the ground up to H - beam, slightly skewed, through the whole depth
    top = H - w
    pts = []
    for ang in np.linspace(0, math.pi, 13):
        rr = rng.uniform(0.94, 1.04)
        px, pz = -math.cos(ang) * span / 2 * rr, max(math.sin(ang), 0) ** 0.8 * (top - span * 0.25) + span * 0.25
        for y in (-D, D):
            pts.append((px + y * 0.08, y, pz))
    for x in (-span / 2 * 0.97, span / 2 * 0.97):
        for y in (-D, D): pts.append((x * rng.uniform(0.95, 1.0), y, -1.0))
    return [np.array(pts)]

def column(bm, rng, x, y, H, r0, rn, rc, cap=True, lean=(0.0, 0.0), tip=None, step=None, rj=(0.92, 1.06), ov=0.3):
    """Stacked frustums (hull of two jittered rings), radius from r0 at the foot to rn at 80 % (or to tip),
    overlapping : a continuous column with small ledges ; an optional wider cap rock on top."""
    step = step or max((rn or tip) * 1.7, 0.5)
    top = H - (rc * 0.45 if cap else 0)
    def rad_at(z):
        t = max(z, 0) / H
        return (r0 + (rn - r0) * min(t / 0.8, 1) ** 0.8) if tip is None else r0 + (tip - r0) * t ** 1.4
    def ctr(z):
        t = max(z, 0) / H
        return x + lean[0] * t * t * H / 4, y + lean[1] * t * t * H / 4
    z = -0.4
    while z < top:
        z1 = min(z + step, top)
        pts = []
        for zz, k in ((z - step * ov, 1.0), (z1, rng.uniform(0.97, 1.03))):
            rr = rad_at(zz) * rng.uniform(*rj) * k; cx, cy = ctr(zz)
            ell = rng.uniform(0.8, 0.95); ph = rng.uniform(0, 6.3)
            for a in np.linspace(0, 2 * math.pi, max(11, int(rr * 4)), False):
                q = rr * rng.uniform(0.9, 1.0)
                pts.append((cx + math.cos(a + ph) * q, cy + math.sin(a + ph) * q * ell, zz + rng.uniform(-0.04, 0.04)))
        hull(bm, np.array(pts))
        z = z1
    if cap:
        c = (x + lean[0] * H / 4, y + lean[1] * H / 4, H - rc * 0.35)
        blob(bm, rng, c, (rc * 1.1, rc * 0.95, rc * 0.34), n=24, squash=0.8, rot=rot_z(rng.uniform(0, 6.3)))

def k_hoodoo(bm, rng, r):
    for (x, y, H, r0, rn, rc) in r["cols"]:
        column(bm, rng, x, y, H, r0, rn, rc, lean=tuple(rng.uniform(-0.15, 0.15, 2)))
    if "mound" in r:
        mx, my, mz = r["mound"]; blob(bm, rng, (0, 0, 0), (mx / 2, my / 2, mz / 2), n=18)

def k_balanced(bm, rng, r):
    H, r0, rn = r["pedestal"]
    column(bm, rng, 0, 0, H, r0, rn, 0, cap=False)
    tx, ty, tz = r["top"]
    blob(bm, rng, (0.25, -0.1, H + tz * 0.62), (tx, ty, tz), n=18, squash=0.85, rot=rot_z(0.4))

def k_spire(bm, rng, r):
    column(bm, rng, 0, 0, r["height"], r["base"], 0, 0, cap=False, lean=r["lean"], tip=r["tip"])
    # a few ledges / side bulges
    for _ in range(3):
        z = rng.uniform(0.15, 0.6) * r["height"]; t = z / r["height"]
        rad = r["base"] + (r["tip"] - r["base"]) * t ** 0.9
        ang = rng.uniform(0, 6.3)
        c = (math.cos(ang) * rad * 0.6 + r["lean"][0] * t * t * r["height"] / 4,
             math.sin(ang) * rad * 0.6 + r["lean"][1] * t * t * r["height"] / 4, z)
        blob(bm, rng, c, (rad * 0.8, rad * 0.6, rad * 0.5), n=12, rot=rot_z(ang))
    blob(bm, rng, (0, 0, 0), (r["base"] * 1.6, r["base"] * 1.4, r["base"] * 0.5), n=16)

def k_scree(bm, rng, r):
    """Pile of broken blocks : big ones at the back and at the bottom, smaller on top and at the edges."""
    fx, fy = r["foot"]; h0 = r["mound"]
    for i in range(r["blocks"]):
        a = rng.uniform(0, 6.3); d = math.sqrt(rng.uniform(0, 1))
        x, y = math.cos(a) * d * fx / 2, math.sin(a) * d * fy / 2
        s = rng.uniform(0.22, 0.5) * (1.35 - 0.55 * d) * (1.5 if i < 5 else 1.0)
        z = h0 * (1 - d * d) - s * 0.45
        blob(bm, rng, (x, y, z), (s * rng.uniform(0.9, 1.3), s * rng.uniform(0.7, 1.0), s * rng.uniform(0.55, 0.8)),
             n=int(rng.integers(9, 13)), squash=1.0, jit=(0.75, 1.0), rot=rot_z(rng.uniform(0, 6.3)))

def clip_half(poly, n, d):
    """Keep the part of a convex polygon where dot(p, n) <= d (Sutherland-Hodgman)."""
    out = []
    for i in range(len(poly)):
        p, q = poly[i], poly[(i + 1) % len(poly)]
        fp, fq = np.dot(p, n) - d, np.dot(q, n) - d
        if fp <= 0: out.append(p)
        if fp * fq < 0: out.append(p + (q - p) * (fp / (fp - fq)))
    return out

def k_slab(bm, rng, r):
    """Flat slab broken in Voronoi pieces with gaps, each piece slightly tilted : a cracked bed of rock."""
    fx, fy = r["foot"]; T = r["thick"]; top = r["top"]; g = r["gap"]
    # irregular outline : radius broken by low-frequency noise and a few bites
    off = rng.uniform(-100, 100)
    outline = []
    for a in np.linspace(0, 2 * math.pi, 40, False):
        k = 1 + 0.22 * mn.noise(Vector((math.cos(a) * 1.3, math.sin(a) * 1.3, off))) + rng.uniform(-0.04, 0.04)
        outline.append(np.array((math.cos(a) * fx / 2 * k, math.sin(a) * fy / 2 * k)))
    seeds = []
    while len(seeds) < r["pieces"]:
        p = rng.uniform(-0.5, 0.5, 2) * (fx * 0.85, fy * 0.85)
        if (p[0] / (fx / 2)) ** 2 + (p[1] / (fy / 2)) ** 2 < 0.8 and all(np.linalg.norm(p - q) > 0.7 for q in seeds):
            seeds.append(p)
    for i, s in enumerate(seeds):
        poly = outline
        for j, q in enumerate(seeds):
            if i == j: continue
            n = q - s; L = np.linalg.norm(n); n = n / L
            gg = g * (0.6 + 0.8 * ((i * 7 + j * 7 + i * j) % 5) / 4)          # uneven cracks, same on both sides
            poly = clip_half(poly, n, np.dot((s + q) / 2, n) - gg / 2)
        if len(poly) < 3: continue
        dz = rng.uniform(-0.09, 0.06); tilt = rng.uniform(-0.09, 0.09, 2)
        pts = []
        for p in poly:
            for z in (top + dz, top + dz - T):
                pts.append((p[0], p[1], z + tilt[0] * (p[0] - s[0]) + tilt[1] * (p[1] - s[1]) + rng.uniform(-0.02, 0.02)))
            pts.append(((p[0] - s[0]) * 0.85 + s[0], (p[1] - s[1]) * 0.85 + s[1], top + dz + 0.03))
        hull(bm, np.array(pts))

def k_outcrop(bm, rng, r):
    """Tilted layers of rock coming out of the ground, each upper layer shorter (eroded steps)."""
    a = math.radians(r["dip"]); L, W = r["length"], r["width"]
    w0 = 0.0
    for i in range(r["layers"]):
        t = rng.uniform(0.45, 0.7)
        u0, u1 = -L / 2 + i * 0.25, L / 2 - i * rng.uniform(0.6, 1.0)
        wi = W * (1 - 0.1 * i) * rng.uniform(0.9, 1.0); vo = rng.uniform(-0.2, 0.2)
        pts = []
        for u in np.linspace(u0, u1, 6):
            for v in (-wi / 2, wi / 2):
                for w in (w0, w0 + t):
                    uu = u + rng.uniform(-0.15, 0.15); vv = v * rng.uniform(0.85, 1.0) + vo; ww = w + rng.uniform(-0.04, 0.04)
                    pts.append((uu * math.cos(a) - ww * math.sin(a), vv, uu * math.sin(a) + ww * math.cos(a)))
        hull(bm, np.array(pts))
        w0 += t * 0.97

def noise1(x, seed, f):
    return mn.noise(Vector((x * f, seed * 3.7, 0.5)))

def wall(bm, rng, W, z0, top, front, back, place, nseg):
    """Continuous wall : overlapping slices along X (hull of their front and back points), the front line and the
    top line follow smooth noise, the face leans back slightly towards the top. No visible joint between slices."""
    xs = np.linspace(-W / 2, W / 2, nseg + 1); ov = (xs[1] - xs[0]) * 0.45
    for i in range(nseg):
        pts = []
        for x in np.linspace(xs[i] - ov, xs[i + 1] + ov, 4):
            x = float(np.clip(x, -W / 2, W / 2)); tz = top(x); fy = front(x)
            for k, z in enumerate(np.linspace(z0, tz, 5)):
                lean = (z - z0) / max(tz - z0, 1e-3) * 0.06 * (tz - z0)
                pts.append(place(x, fy + lean + rng.uniform(-0.1, 0.1), z))
            pts.append(place(x, back, z0)); pts.append(place(x, back, tz))
        hull(bm, np.array(pts))

def k_cliff(bm, rng, r):
    """Wall piece : a continuous rock face, buttresses and recesses from the front line, an uneven skyline,
    a few fallen boulders at the foot. Straight, or bent around a centre behind it (convex rounded end)."""
    W, H, D = r["width"], r["height"], r["depth"]
    sd = r["seed"]
    bend = math.radians(r.get("bend", 0.0))
    R = W / bend if bend else None
    def place(x, y, z):
        if not R: return (x, y, z)
        a = x / R
        return (math.sin(a) * (R + y), R - math.cos(a) * (R + y), z)
    # the ends drop and step back : they melt into the slope instead of ending as a cut box
    end = lambda x: (2 * x / W) ** 4
    top = lambda x: H * (0.85 + 0.35 * noise1(x, sd, 0.1) + 0.18 * noise1(x, sd + 1, 0.35)) * (1 - 0.45 * end(x))
    # strong buttresses and gullies (mathutils noise stays within about +-0.4 : scaled up)
    front = lambda x: D * (0.75 * noise1(x, sd + 2, 0.2) + 0.3 * noise1(x, sd + 3, 0.6) + 0.35 * end(x))
    wall(bm, rng, W, -1.0, top, front, D, place, int(W))
    for _ in range(4):                                            # fallen boulders at the foot
        s = rng.uniform(1.8, 3.5)
        x = rng.uniform(-0.42, 0.42) * W
        blob(bm, rng, place(x, front(x) - s * 0.7, s * 0.35), (s, s * 0.8, s * 0.65), n=12, rot=rot_z(rng.uniform(0, 6.3)))

def k_butte(bm, rng, r):
    for (x, y, H, r0, rn) in r["cols"]:
        column(bm, rng, x, y, H, r0, rn, 0, cap=False, step=r["step"], rj=(0.97, 1.02), ov=0.5)
    tx, ty, tz = r["talus"]                                       # talus skirt (debris slope around the foot)
    blob(bm, rng, (0, 0, 0), (tx / 2, ty / 2, tz), n=22, squash=1.0)

def k_ledge(bm, rng, r):
    """Wall with a hard cap layer sticking out over a hollow carved at its foot (cutter returned)."""
    W, H, D, T, P, A = r["width"], r["height"], r["depth"], r["cap"], r["over"], r["hollow"]
    sd = r["seed"]
    place = lambda x, y, z: (x, y, z)
    front = lambda x: D * 0.5 * noise1(x, sd + 2, 0.25)
    wall(bm, rng, W, -1.0, lambda x: H - T + 0.4, front, D, place, 6)
    # cap layer : sticks out by P (less towards the ends), its edge wavy, its top uneven
    over = lambda x: -P * (0.8 + 0.2 * noise1(x, sd + 4, 0.25)) * (1 - 0.45 * (2 * x / W) ** 4)
    xs = np.linspace(-W / 2, W / 2, 7); ov = (xs[1] - xs[0]) * 0.45
    for i in range(6):
        pts = []
        for x in np.linspace(xs[i] - ov, xs[i + 1] + ov, 4):
            x = float(np.clip(x, -W / 2, W / 2)); fy = over(x)
            zt = H + 0.25 * noise1(x, sd + 5, 0.3)
            for z in (H - T, H - T * 0.4, zt):
                pts.append((x, fy + (0.35 if z == H - T else 0) + rng.uniform(-0.1, 0.1), z))
            pts.append((x, D, H - T)); pts.append((x, D, zt))
        hull(bm, np.array(pts))
    # hollow : a flattened half-dome dug into the foot of the wall, under the cap
    pts = []
    for a in np.linspace(0, math.pi, 13):
        x = -math.cos(a) * W * 0.3 * rng.uniform(0.95, 1.05)
        z = math.sin(a) ** 0.6 * (H - T - 0.4) * rng.uniform(0.95, 1.02)
        pts.append((x, -P - 1.0, z)); pts.append((x, A * (0.4 + 0.6 * math.sin(a)), z))
    for x in (-W * 0.3, W * 0.3):
        for y in (-P - 1.0, A * 0.4): pts.append((x, y, -1.5))
    return [np.array(pts)]

def polyhedron(rng, radii, nplanes, tilt=0.45):
    """Vertices of a convex block cut by nplanes planes : normals near the 6 axes (tilted up to tilt rad) plus a few
    oblique ones, each plane at 0.8..1.0 of the extent along its normal. Large planar faces, sharp edges."""
    R = np.array(radii, dtype=float)
    axes = [np.array(v, dtype=float) for v in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1))]
    normals = []
    for a in axes:
        n = a + rng.normal(size=3) * tilt * 0.5; normals.append(n / np.linalg.norm(n))
    while len(normals) < nplanes:                                    # oblique fractures across the corners and edges
        n = rng.choice([-1, 1], 3) * rng.uniform(0.3, 1.0, 3); normals.append(n / np.linalg.norm(n))
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=2.0)
    for v in bm.verts: v.co = Vector(np.array(v.co) * R * 1.6)
    for n in normals:
        ext = float(np.sqrt(np.sum((n * R) ** 2)))                    # support of the ellipsoid along n
        d = ext * rng.uniform(0.8, 1.0)
        geom = bm.verts[:] + bm.edges[:] + bm.faces[:]
        res = bmesh.ops.bisect_plane(bm, geom=geom, plane_co=Vector(n * d), plane_no=Vector(n), clear_outer=True)
        edges = [e for e in res["geom_cut"] if isinstance(e, bmesh.types.BMEdge)]
        if edges: bmesh.ops.holes_fill(bm, edges=edges)
    pts = np.array([v.co[:] for v in bm.verts]); bm.free()
    return pts

def k_block(bm, rng, r):
    """Large block of fractured sandstone, as at the foot of the stratified cliffs : a stack of slabs of uneven
    thickness (flat beds), each one broken by near-vertical joints and a few oblique fractures, some slabs sticking out
    or set back ; chips knocked off the edges as wedges (cutters returned)."""
    sx, sy, sz = r["size"]
    n = int(rng.integers(r["layers"][0], r["layers"][1] + 1))
    cuts = np.sort(rng.uniform(0.15, 0.85, n - 1)); cuts = np.concatenate(([0.0], cuts, [1.0]))
    cutters = []
    for i in range(n):
        z0, z1 = (cuts[i] - 0.5) * sz, (cuts[i + 1] - 0.5) * sz
        th = z1 - z0
        k = rng.uniform(0.7, 1.08)                                    # some slabs stick out, some are set back
        if i == n - 1 and r.get("top_jut"): k = rng.uniform(*r["top_jut"])   # a hard top bed overhanging
        R = (sx / 2 * k * rng.uniform(0.8, 1.05), sy / 2 * k * rng.uniform(0.8, 1.05), th / 2 + rng.uniform(0.08, 0.4))
        slab = slab_polyhedron(rng, R)
        a = rng.normal() * 0.15                                       # each slab turned a little : joints not stacked
        slab = slab @ np.array(((math.cos(a), -math.sin(a), 0), (math.sin(a), math.cos(a), 0), (0, 0, 1))).T
        c = np.array((rng.uniform(-0.12, 0.12) * sx, rng.uniform(-0.12, 0.12) * sy, (z0 + z1) / 2))
        hull(bm, slab + c)
    for _ in range(r.get("chips", 3)):                               # wedge chips on the edges and corners
        e = np.array((rng.choice([-1, 1]) * sx / 2, rng.choice([-1, 1]) * sy / 2, rng.uniform(-0.5, 0.5) * sz))
        k = rng.uniform(0.12, 0.22)
        cutters.append(polyhedron(rng, (sx * k, sy * k, sz * k * 0.7), 6, tilt=1.2) + e * 0.95)
    return cutters

def slab_polyhedron(rng, R, chips=(3, 7)):
    """A slab : flat bed above and below (barely tilted), sides cut by near-vertical joints and a few oblique fractures."""
    planes = [np.array((0, 0, 1.0)) + rng.normal(size=3) * (0.06, 0.06, 0), np.array((0, 0, -1.0)) + rng.normal(size=3) * (0.06, 0.06, 0)]
    nside = int(rng.integers(5, 8))
    a0 = rng.uniform(0, 2 * math.pi)
    for j in range(nside):                                          # joints : near-vertical, uneven directions
        a = a0 + 2 * math.pi * j / nside + rng.normal() * 0.25
        planes.append(np.array((math.cos(a), math.sin(a), rng.normal() * 0.12)))
    for _ in range(int(rng.integers(*chips))):                      # oblique fractures across the edges (the chips)
        a = rng.uniform(0, 2 * math.pi)
        planes.append(np.array((math.cos(a), math.sin(a), rng.choice([-1, 1]) * rng.uniform(0.5, 1.2))))
    return cut_block(rng, R, [p / np.linalg.norm(p) for p in planes], (0.78, 1.0))

def cut_block(rng, R, normals, reach, fixed=()):
    """Vertices of a box (1.6 R) cut by planes : random reach for normals, exact reach (fraction of the support) for
    the (normal, fraction) pairs of fixed (a designed face : front, top, overhang)."""
    R = np.array(R, dtype=float)
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=2.0)
    for v in bm.verts: v.co = Vector(np.array(v.co) * R * 1.6)
    for n in normals:
        ext = float(np.sqrt(np.sum((n * R) ** 2)))
        d = ext * rng.uniform(*reach)
        geom = bm.verts[:] + bm.edges[:] + bm.faces[:]
        res = bmesh.ops.bisect_plane(bm, geom=geom, plane_co=Vector(n * d), plane_no=Vector(n), clear_outer=True)
        edges = [e for e in res["geom_cut"] if isinstance(e, bmesh.types.BMEdge)]
        if edges: bmesh.ops.holes_fill(bm, edges=edges)
    for n, fr in fixed:
        n = np.array(n, dtype=float); n /= np.linalg.norm(n)
        d = float(np.sqrt(np.sum((n * R) ** 2))) * fr
        geom = bm.verts[:] + bm.edges[:] + bm.faces[:]
        res = bmesh.ops.bisect_plane(bm, geom=geom, plane_co=Vector(n * d), plane_no=Vector(n), clear_outer=True)
        edges = [e for e in res["geom_cut"] if isinstance(e, bmesh.types.BMEdge)]
        if edges: bmesh.ops.holes_fill(bm, edges=edges)
    pts = np.array([v.co[:] for v in bm.verts]); bm.free()
    return pts

def k_massif(bm, rng, r):
    """Cliff massif : a back mass and 2-3 pillars standing out of it by different depths, separated by gullies, all made
    of the same beds (slabs of uneven thickness), some beds sticking out as ledges, some pillars stopping lower."""
    W, H, D = r["width"], r["height"], r["depth"]
    beds = [0.0]                                                    # shared bed boundaries : the same layers everywhere
    while beds[-1] < H:
        beds.append(beds[-1] + rng.uniform(1.2, 4.0))
    beds[-1] = H + rng.uniform(0.0, 0.8)
    hard = [rng.random() < 0.3 for _ in beds]                        # hard beds stick out (ledges)
    def stack(x0, x1, y_front, y_back, top, ledge):
        for i in range(len(beds) - 1):
            z0, z1 = beds[i], beds[i + 1]
            if z0 >= top: break
            z1 = min(z1, top); th = z1 - z0
            if th < 0.6: continue
            k = rng.uniform(0.86, 1.04) + (ledge if hard[i] else 0.0)
            wx, dy = (x1 - x0) / 2 * k, (y_back - y_front) / 2
            fy = rng.uniform(-0.6, 0.6) - (ledge * 6.0 if hard[i] else 0.0)  # a hard bed juts out in front
            R = (wx, dy + abs(fy) * 0.5, th / 2 + rng.uniform(0.08, 0.35))
            slab = slab_polyhedron(rng, R)
            c = np.array(((x0 + x1) / 2 + rng.uniform(-0.4, 0.4), (y_front + y_back) / 2 + fy * 0.5, (z0 + z1) / 2))
            hull(bm, slab + c)
    # back mass : the plateau behind, set back, reaching into the slope (its top a little lower than the pillars)
    stack(-W / 2, W / 2, rng.uniform(0.5, 2.5), D, H * rng.uniform(0.9, 1.0), 0.05)
    # pillars : widths, advances and heights all different, gullies between them
    n = int(r.get("pillars", 3))
    widths = rng.uniform(0.6, 1.4, n); gaps = rng.uniform(0.25, 0.6, n - 1)
    scale = W * 0.92 / (widths.sum() + gaps.sum())
    x = -W * 0.46
    for i in range(n):
        w = widths[i] * scale
        adv = rng.uniform(0.25, 0.85) * D                            # how far it stands out of the back mass
        top = H * rng.uniform(0.7, 1.05)
        stack(x, x + w, -adv, D * 0.6, top, rng.uniform(0.08, 0.18))
        x += w + (gaps[i] * scale if i < n - 1 else 0.0)

def k_face(bm, rng, r):
    """Cliff face (Etretat, Zion, Charyn, Grand Canyon rim) : one tall, near-vertical face over the whole height, no
    steps. Vertical joints split it into columns of uneven width that stand out or recede by different amounts (some
    joints opened into deep narrow clefts) ; the beds are shared by every column, hard beds jut out as continuous ledge
    lines ; the face leans back slightly with height, the skyline is uneven. Each bed of a column is a fractured slab
    (the style of the massif). Origin = ground at the foot, front = -Y."""
    W, H, D = r["width"], r["height"], r["depth"]
    beds = [0.0]                                                    # shared bed boundaries
    while beds[-1] < H: beds.append(beds[-1] + rng.uniform(1.2, 4.0))
    beds[-1] = H + rng.uniform(0.0, 0.8)
    hard = [rng.random() < 0.3 for _ in beds]                        # hard beds : a ledge line across the face
    out = [rng.uniform(0.4, 0.9) for _ in beds]
    sd = int(rng.integers(0, 1000))
    x = -W / 2
    while x < W / 2:
        cleft = rng.random() < 0.2
        w = rng.uniform(1.2, 2.0) if cleft else rng.uniform(2.5, 7.0)
        w = min(w, W / 2 - x + 0.5)
        xc = x + w / 2
        front = noise1(xc, sd, 0.07) * 2.5 + rng.uniform(-1.0, 1.0) + (rng.uniform(2.0, 4.0) if cleft else 0.0)
        top = H * (0.9 + 0.1 * noise1(xc, sd + 3, 0.15)) - (rng.uniform(1.5, 4.0) if rng.random() < 0.2 else 0.0)
        for i in range(len(beds) - 1):
            z0, z1 = beds[i], min(beds[i + 1], top)
            if z1 - z0 < 0.6: break
            f = front + z0 * r.get("batter", 0.06) + rng.uniform(-0.3, 0.3) - (out[i] if hard[i] else 0.0)
            R = (w / 2 * rng.uniform(0.95, 1.08), (D - f) / 2 * 1.1, (z1 - z0) / 2 + rng.uniform(0.08, 0.35))
            hull(bm, slab_polyhedron(rng, R, (2, 5)) + np.array((xc + rng.uniform(-0.2, 0.2), (f + D) / 2, (z0 + z1) / 2)))
        x += w

def k_chalk(bm, rng, r):
    """Chalk cliff chunk (Normandy), a mega-asset of the kit : a massive block with a few large flat faces, near-vertical
    fracture faces along the joints and nearly flat beds, two or three oblique breaks across the corners, a smaller
    fused mass making a step in one face. Interesting on every side : the generation rotates, scales and overlaps the
    chunks half sunk in the heightmap cliff, the flint bands come from a world-space shader."""
    sx, sy, sz = r["size"]
    v = r.get("variant", {})
    def chunk(R, njoint, fixed=()):
        planes = [np.array((0, 0, 1.0)) + rng.normal(size=3) * (0.05, 0.05, 0), np.array((0, 0, -1.0)) + rng.normal(size=3) * (0.05, 0.05, 0)]
        a0 = rng.uniform(0, 2 * math.pi)
        for j in range(njoint):                                      # joints : near-vertical, uneven directions
            a = a0 + 2 * math.pi * j / njoint + rng.normal() * 0.3
            planes.append(np.array((math.cos(a), math.sin(a), rng.normal() * 0.08)))
        for _ in range(int(rng.integers(*v.get("obliques", (2, 4))))):   # oblique breaks across the corners
            a = rng.uniform(0, 2 * math.pi)
            planes.append(np.array((math.cos(a), math.sin(a), rng.choice([-1, 1]) * rng.uniform(0.6, 1.3))))
        return cut_block(rng, R, [p / np.linalg.norm(p) for p in planes], (0.75, 1.0), fixed)
    hull(bm, chunk((sx / 2, sy / 2, sz / 2), int(rng.integers(6, 9)), v.get("fixed", ())))
    if v.get("second", "any") == "none": return
    k = rng.uniform(0.5, 0.65)                                       # a fused smaller mass : a step in one face
    a = rng.uniform(0, 2 * math.pi) if v.get("second", "any") == "any" else rng.uniform(0.25, 0.75) * math.pi   # behind
    c = np.array((math.cos(a) * sx * 0.3, math.sin(a) * sy * 0.3, -sz * rng.uniform(0.1, 0.25)))
    hull(bm, chunk((sx / 2 * k, sy / 2 * k, sz / 2 * k * 1.2), int(rng.integers(5, 8))) + c)

def k_columns(bm, rng, r):
    """Castellated columns (Charyn) : tall pillars between deep vertical joints, side by side with different heights and
    advances, each a stack of 2-4 prisms narrowing a little upward, the top cut by upward oblique breaks (crenels) ; a
    plinth joins their feet ; with 'back', a mass behind that they stand out of."""
    W, H, D = r["width"], r["height"], r["depth"]
    def prism(R, nobl, up):
        planes = [np.array((0, 0, 1.0)) + rng.normal(size=3) * (0.05, 0.05, 0), np.array((0, 0, -1.0))]
        nj = int(rng.integers(5, 8)); a0 = rng.uniform(0, 2 * math.pi)
        for j in range(nj):
            a = a0 + 2 * math.pi * j / nj + rng.normal() * 0.25
            planes.append(np.array((math.cos(a), math.sin(a), rng.normal() * 0.06)))
        for _ in range(nobl):
            a = rng.uniform(0, 2 * math.pi)
            planes.append(np.array((math.cos(a), math.sin(a), (1 if up else rng.choice([-1, 1])) * rng.uniform(0.6, 1.4))))
        return cut_block(rng, R, [p / np.linalg.norm(p) for p in planes], (0.8, 1.0))
    n = int(rng.integers(r["count"][0], r["count"][1] + 1))
    widths = rng.uniform(0.7, 1.3, n); scale = W / widths.sum()
    x = -W / 2
    for i in range(n):
        w = widths[i] * scale; xc = x + w / 2; x += w
        top = H * rng.uniform(0.6, 1.0)
        yc = rng.uniform(-0.25, 0.25) * D; d = D * rng.uniform(0.5, 0.85)
        nt = int(rng.integers(2, 5))
        zs = np.concatenate(([0.0], np.sort(rng.uniform(0.15, 0.9, nt - 1)) * top, [top]))
        for j in range(nt):
            k = 1.0 - 0.06 * j
            R = (w / 2 * 0.8 * k, d / 2 * k, (zs[j + 1] - zs[j]) / 2 + 0.3)
            last = j == nt - 1
            pts = prism(R, int(rng.integers(2, 4)) if last else int(rng.integers(0, 2)), last)
            hull(bm, pts + np.array((xc + rng.uniform(-0.2, 0.2), yc, (zs[j] + zs[j + 1]) / 2)))
    pl = H * 0.12                                                    # plinth : the feet joined
    hull(bm, prism((W / 2 * 0.95, D / 2 * 0.8, pl / 2 + 0.3), 2, False) + np.array((0, 0, pl / 2)))
    if r.get("back"):
        hb = H * rng.uniform(0.45, 0.65)
        hull(bm, prism((W / 2 * 0.95, D * 0.45, hb / 2), 2, True) + np.array((0, D * 0.55, hb / 2)))

def k_eroded(bm, rng, r):
    """Wind-eroded mega-block : a huge mass (a few of them make a whole cliff), no square edge : a cut block and 1-3
    smaller masses fused, all rounded by a coarse remesh and a strong smoothing ('round') ; alcoves (tafoni) carved in
    the sides by flattened ellipsoids (cutters returned), a notch at the foot and horizontal grooves ('notch',
    'grooves', in shape)."""
    sx, sy, sz = r["size"]
    def mass(R, nobl):
        planes = [np.array((0, 0, 1.0)) + rng.normal(size=3) * (0.1, 0.1, 0), np.array((0, 0, -1.0))]
        nj = int(rng.integers(6, 9)); a0 = rng.uniform(0, 2 * math.pi)
        for j in range(nj):
            a = a0 + 2 * math.pi * j / nj + rng.normal() * 0.3
            planes.append(np.array((math.cos(a), math.sin(a), rng.normal() * 0.15)))
        for _ in range(nobl):
            a = rng.uniform(0, 2 * math.pi)
            planes.append(np.array((math.cos(a), math.sin(a), rng.choice([-1, 1]) * rng.uniform(0.5, 1.2))))
        return cut_block(rng, R, [p / np.linalg.norm(p) for p in planes], (0.7, 1.0), r.get("fixed", ()))
    nb = int(rng.integers(3, 6))                                     # the core : tall lumps side by side, uneven heights
    xs = np.linspace(-sx / 2, sx / 2, nb + 1)
    for i in range(nb):
        w = (xs[i + 1] - xs[i]) * rng.uniform(0.75, 0.95); hh = sz * rng.uniform(*r.get("lump_h", (0.7, 1.0)))
        c = (rng.uniform(-0.1, 0.1) * w + (xs[i] + xs[i + 1]) / 2, rng.uniform(-0.12, 0.12) * sy, -sz / 2 + hh / 2)
        hull(bm, mass((w * 0.65, sy / 2 * rng.uniform(0.8, 1.0), hh / 2), int(rng.integers(1, 4))) + np.array(c))
        blob(bm, rng, (c[0], c[1] + sy * 0.05, c[2] + hh * 0.1), (w * 0.6, sy / 2 * 0.85, hh / 2 * 0.95), n=22, squash=1.0)
    if r.get("backfill"):                                            # a mass behind the whole width : no gap through
        bh = sz * r["backfill"]
        hull(bm, mass((sx / 2 * 1.02, sy * 0.3, bh / 2), 1) + np.array((0, sy * 0.25, -sz / 2 + bh / 2)))
    for _ in range(int(rng.integers(*r.get("masses", (1, 3))))):     # smaller masses : a broken silhouette
        k = rng.uniform(0.4, 0.65); a = rng.uniform(0, 2 * math.pi)
        c = np.array((math.cos(a) * sx * 0.38, abs(math.sin(a)) * sy * 0.3, rng.uniform(-0.25, 0.45) * sz))   # uneven skyline
        hull(bm, mass((sx / 2 * k, sy / 2 * k, sz / 2 * k), int(rng.integers(1, 4))) + c)
    cutters = []
    for _ in range(int(rng.integers(*r.get("tafoni", (4, 8))))):      # alcoves on the sides, mostly the front (-Y)
        a = -math.pi / 2 + rng.normal() * 0.9
        z = rng.uniform(-0.3, 0.35) * sz
        w = rng.uniform(0.09, 0.2) * sx * r.get("taf_k", 1.0); h = w * rng.uniform(0.45, 0.8); d = w * rng.uniform(0.7, 1.1)
        c = np.array((math.cos(a) * sx / 2 * 0.98, math.sin(a) * sy / 2 * 0.98, z))
        u = rng.normal(size=(40, 3)); u /= np.linalg.norm(u, axis=1)[:, None]
        cutters.append(u * np.array((w, d, h)) @ np.array(rot_z(a + math.pi / 2)).T + c)
    return cutters

KINDS = dict(eroded=k_eroded, columns=k_columns, chalk=k_chalk, face=k_face, massif=k_massif, block=k_block, boulder=k_boulder, cliff=k_cliff, butte=k_butte, ledge=k_ledge, arch=k_arch, hoodoo=k_hoodoo, balanced=k_balanced, spire=k_spire,
             scree=k_scree, slab=k_slab, outcrop=k_outcrop)

# ------------------------------------------------------------------ shape
def shape(r, col):
    rng = np.random.default_rng(r["seed"])
    u = r["unit"]
    bm = bmesh.new()
    cutters = KINDS[r["kind"]](bm, rng, r) or []
    me = bpy.data.meshes.new("_shape"); bm.to_mesh(me); bm.free()
    ob = bpy.data.objects.new("_shape", me); col.objects.link(ob)
    remesh(ob, 0.03 * u)
    for pts in cutters:                                  # openings (arch) : boolean difference on the fused volume
        cb = bmesh.new(); hull(cb, pts)
        cm = bpy.data.meshes.new("_cut"); cb.to_mesh(cm); cb.free()
        co_ = bpy.data.objects.new("_cut", cm); col.objects.link(co_)
        apply_mod(ob, "BOOLEAN", operation="DIFFERENCE", object=co_, solver="EXACT")
        bpy.data.objects.remove(co_); bpy.data.meshes.remove(cm); bpy.context.view_layer.update()
        remesh(ob, 0.03 * u)
    if r.get("round"):                                   # massive sandstone : coarse remesh + strong smoothing = domes
        remesh(ob, r["round"]); apply_mod(ob, "SMOOTH", factor=1.0, iterations=r.get("round_it", 20)); remesh(ob, 0.03 * u)
    apply_mod(ob, "SMOOTH", factor=1.0, iterations=r.get("smooth", 4))   # rounded edges, the planes stay readable
    # large lumps along the normal
    co, nr = verts_normals(ob.data)
    off = Vector(rng.uniform(-100, 100, 3))
    k = r.get("lump", 1.0)
    lump = fbm(co, off, 1.1 / u, 4) * 0.07 * u * k + fbm(co, off + Vector((7, 3, 1)), 3.0 / u, 3) * 0.02 * u * k
    co = co + nr * lump[:, None]
    if r.get("notch") or r.get("grooves"):               # wind erosion : sand abrasion at the foot, softer beds hollowed
        hz = np.linalg.norm(nr[:, :2], axis=1); hd = nr[:, :2] / np.maximum(hz, 1e-6)[:, None]
        zmin, zmax = co[:, 2].min(), co[:, 2].max(); t = (co[:, 2] - zmin) / (zmax - zmin)
        inward = np.zeros(len(co))
        if r.get("notch"):
            inward += r["notch"] * np.exp(-((t - 0.09) / 0.06) ** 2) * (0.6 + 0.8 * sstep(-0.3, 0.4, fbm(co, off + Vector((9, 1, 4)), 0.04, 2)))
        if r.get("grooves"):
            wob = fbm(co * np.array((0.3, 0.3, 0.0)), off + Vector((2, 6, 3)), 0.05, 2) * 4.0
            ph = (co[:, 2] + wob) / r.get("groove_step", 3.5)
            band = np.sin(ph * 2 * math.pi + np.sin(ph * 1.7) * 1.5)
            mask = sstep(-0.35, 0.2, fbm(co * np.array((1.0, 1.0, 0.25)), off + Vector((6, 2, 5)), 0.035, 2))   # grooves fade in and out
            inward += r["grooves"] * sstep(0.3, 1.0, band) * mask * (np.sin(np.floor(ph) * 12.9898) ** 2)
        co[:, :2] -= hd * (inward * sstep(0.3, 0.8, hz))[:, None]
    set_co(ob.data, co)
    remesh(ob, 0.02 * u)
    apply_mod(ob, "SMOOTH", factor=0.6, iterations=3)
    co, _ = verts_normals(ob.data)
    if r.get("center"):                                  # rotated freely by the generation : origin at the centre
        co -= (co.min(axis=0) + co.max(axis=0)) / 2
    else:                                                # sit on the ground : bottom at -sink
        co[:, 2] -= co[:, 2].min() + r["sink"]
    set_co(ob.data, co)
    return ob

def strata_z(co, r):
    """Height across the layers (the layers dip around Y for the outcrop)."""
    a = math.radians(r.get("dip", 0.0))
    return co[:, 2] * math.cos(a) - co[:, 0] * math.sin(a), np.array((-math.sin(a), 0, math.cos(a)))

def high_poly(r, base, col):
    u = r["unit"]; S = r["strata"]; ks = max(S, 0.11) / 0.11
    ob = copy_ob(base, "_HP_Body", col)
    hv = r.get("hp_voxel") or float(np.clip(math.sqrt(area(base.data) / r.get("hp_verts", 220000)), 0.004, 0.08))
    remesh(ob, hv)
    rng = np.random.default_rng(r["seed"] + 1)
    co, nr = verts_normals(ob.data)
    off = Vector(rng.uniform(-100, 100, 3))
    zz, ln = strata_z(co, r)
    side = sstep(0.85, 0.45, np.abs(nr @ ln))                       # strata on the steep sides only, never on the top
    if S <= 0: side = np.ones(len(co)); S = 0.11                     # no strata (world-space shader) : pits everywhere
    # strata : warped layers of uneven thickness, a groove at each boundary (some boundaries faint),
    # each layer recessed by its own amount
    warp = fbm(co, off, 0.9 / max(u, 1), 3) * 0.10 * max(u, 1) * min(ks, 1.5) + co[:, 0] * 0.04
    zt = np.array([mn.noise(Vector((0.0, 0.0, z * 3.0 / ks)) + off) for z in zz])
    s = (zz + warp) / S + 0.55 * zt
    k = np.floor(s); f = s - k
    dist = np.minimum(f, 1 - f)
    h = np.sin(k * 12.9898) * 43758.5453; h = h - np.floor(h)    # per-layer hash
    h2 = np.sin(k * 78.233) * 12543.873; h2 = h2 - np.floor(h2)
    groove = (1 - sstep(0.0, 0.24, dist)) * (0.25 + 0.75 * (h2 > 0.4))
    recess = (h - 0.5) * 0.04 * ks
    disp = side * (recess * sstep(0.0, 0.3, dist) - 0.018 * ks * groove) if r["strata"] > 0 else np.zeros(len(co))
    if r["strata"] <= 0:                                             # weathered fracture faces : broad shallow dishes
        disp += fbm(co, off + Vector((5, 2, 7)), 0.7 / u, 3) * 0.035 * u
    if r.get("flutes"):                                              # vertical flutes on the steep faces (chalk)
        vert = sstep(0.6, 0.2, np.abs(nr[:, 2]))
        disp += vert * fbm(co * np.array((1.0, 1.0, 0.12)), off + Vector((4, 8, 1)), 0.9 / u, 3) * r["flutes"] * u
    # pits (wind erosion) and grain
    pit = np.array([mn.voronoi(Vector(q) * 7.0 / u + off)[0][0] for q in co])
    disp += -0.012 * u * r.get("pits", 1.0) * sstep(0.22, 0.05, pit) * (0.4 + 0.6 * side)
    g = min(u, 1.5)
    disp += fbm(co, off + Vector((3, 9, 2)), 9.0 / g, 3) * 0.006 * g + fbm(co, off + Vector((1, 1, 8)), 40.0, 2) * 0.0015
    set_co(ob.data, co + nr * disp[:, None])
    apply_mod(ob, "SMOOTH", factor=0.5, iterations=2)            # no voxel teeth along the grooves
    ob.data.shade_smooth()
    return ob

def low_poly(r, base, hp, col, mat):
    ob = copy_ob(base, "Body", col)
    lv = r.get("lo_voxel") or math.sqrt(2 * area(base.data) / r["tris"]) * r.get("lo_k", 0.95)
    remesh(ob, lv)
    sel_only(ob)
    m = ob.modifiers.new("sw", "SHRINKWRAP"); m.target = hp; m.wrap_method = "NEAREST_SURFACEPOINT"
    bpy.ops.object.modifier_apply(modifier=m.name)
    apply_mod(ob, "TRIANGULATE", quad_method="BEAUTY")
    me = ob.data
    me.materials.clear(); me.materials.append(mat)
    me.shade_smooth()
    me.uv_layers.new(name="UVMap")
    sel_only(ob)
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.smart_project(angle_limit=math.radians(60), island_margin=r.get("uv_margin", 0.004), scale_to_bounds=True)
    bpy.ops.object.mode_set(mode="OBJECT")
    detail_uv(ob)
    return ob, lv

def collider(r, lo, col):
    ob = copy_ob(lo, "Collider", col)
    target = r.get("col_tris", max(120, r["tris"] // 8))
    if len(ob.data.polygons) > target:
        apply_mod(ob, "DECIMATE", ratio=target / len(ob.data.polygons))
    ob.data.materials.clear()
    while ob.data.uv_layers: ob.data.uv_layers.remove(ob.data.uv_layers[0])
    ob.hide_render = True; ob.display_type = "WIRE"
    return ob

# ------------------------------------------------------------------ node material of the high-poly
def hp_material(r):
    u = float(np.clip(r["unit"], 0.4, 1.5))
    # colour patches : absolute (one material for every rock) up to the large rocks ; the giants get bigger
    # patches, otherwise they look like a sponge from a distance
    cs = math.sqrt(r["unit"] / 1.5) if r["unit"] >= 2.5 else 1.0
    m = bpy.data.materials.get("_HP_RockMat") or bpy.data.materials.new("_HP_RockMat")
    m.use_nodes = True; nt = m.node_tree; nt.nodes.clear(); L = nt.links.new
    N = lambda t: nt.nodes.new(t)
    def rgb(c): return (*[float(x) ** 2.2 for x in c], 1.0)
    def ramp(fac, stops):
        rr = N("ShaderNodeValToRGB"); cr = rr.color_ramp
        while len(cr.elements) > 1: cr.elements.remove(cr.elements[-1])
        cr.elements[0].position = stops[0][0]; cr.elements[0].color = stops[0][1]
        for p, c in stops[1:]: e = cr.elements.new(p); e.color = c
        L(fac, rr.inputs[0]); return rr.outputs[0]
    def noise(scale, detail, rough, dist=0.0, vec=None):
        t = N("ShaderNodeTexNoise"); t.noise_dimensions = "3D"
        t.inputs["Scale"].default_value = scale; t.inputs["Detail"].default_value = detail
        t.inputs["Roughness"].default_value = rough; t.inputs["Distortion"].default_value = dist
        L(vec or tc.outputs["Object"], t.inputs["Vector"]); return t.outputs["Fac"]
    def mix(a, b, fac, mode="MIX"):
        x = N("ShaderNodeMix"); x.data_type = "RGBA"; x.blend_type = mode
        if isinstance(fac, float): x.inputs[0].default_value = fac
        else: L(fac, x.inputs[0])
        for sl, v in ((6, a), (7, b)):
            if isinstance(v, tuple): x.inputs[sl].default_value = v
            else: L(v, x.inputs[sl])
        return x.outputs[2]
    def mth(op, a, b):
        x = N("ShaderNodeMath"); x.operation = op
        for sl, v in ((0, a), (1, b)):
            if isinstance(v, float): x.inputs[sl].default_value = v
            else: L(v, x.inputs[sl])
        return x.outputs[0]
    W, B = (1, 1, 1, 1), (0, 0, 0, 1)
    tc = N("ShaderNodeTexCoord"); geo = N("ShaderNodeNewGeometry")
    sep = N("ShaderNodeSeparateXYZ"); L(tc.outputs["Object"], sep.inputs[0])
    nsep = N("ShaderNodeSeparateXYZ"); L(geo.outputs["Normal"], nsep.inputs[0])
    ao = N("ShaderNodeAmbientOcclusion"); ao.inputs["Distance"].default_value = 0.05 * u; ao.samples = 16; ao.only_local = True
    ao2 = N("ShaderNodeAmbientOcclusion"); ao2.inputs["Distance"].default_value = 0.25 * u; ao2.samples = 16; ao2.only_local = True
    bev = N("ShaderNodeBevel"); bev.inputs["Radius"].default_value = 0.01 * u; bev.samples = 8
    dot = N("ShaderNodeVectorMath"); dot.operation = "DOT_PRODUCT"
    L(bev.outputs[0], dot.inputs[0]); L(geo.outputs["Normal"], dot.inputs[1])
    edge = mth("MINIMUM", mth("MULTIPLY", mth("SUBTRACT", 1.0, dot.outputs["Value"]), 8.0), 1.0)
    # strata colour bands : same dipping layers as the geometry, a soft alternation of tones
    mp = N("ShaderNodeMapping"); mp.inputs["Rotation"].default_value = (0, math.radians(r.get("dip", 0.0)), 0)
    L(tc.outputs["Object"], mp.inputs["Vector"])
    wave = N("ShaderNodeTexWave"); wave.wave_type = "BANDS"; wave.bands_direction = "Z"; wave.wave_profile = "SIN"
    wave.inputs["Scale"].default_value = 1.0 / (max(r["strata"], 0.11) * 2) / 2.0
    wave.inputs["Distortion"].default_value = 3.0; wave.inputs["Detail"].default_value = 3.0
    wave.inputs["Detail Scale"].default_value = 1.5
    L(mp.outputs["Vector"], wave.inputs["Vector"])
    # rock : big soft patches, a layer tint, ochre blotches, grain, dirt in the cavities, lighter worn edges
    rock = ramp(noise(0.9 / cs, 6, 0.55, 0.3), [(0.30, rgb(ROCK_D)), (0.52, rgb(ROCK)), (0.74, rgb(ROCK_L))])
    if r.get("bands", True):
        rock = mix(rock, ramp(wave.outputs["Fac"], [(0.0, (0.88, 0.86, 0.85, 1)), (1.0, (1.08, 1.06, 1.04, 1))]), 1.0, "MULTIPLY")
    rock = mix(rock, rgb(ROCK_L), mth("MULTIPLY", ramp(noise(3.0 / cs, 5, 0.6), [(0.56, B), (0.76, W)]), 0.4))
    rock = mix(rock, rgb(ROCK_D * 0.9), mth("MULTIPLY", ramp(noise(5.0 / cs, 4, 0.6, 0.5), [(0.60, B), (0.72, W)]), 0.35))
    rock = mix(rock, ramp(noise(60.0, 3, 0.7), [(0.2, (0.86, 0.86, 0.86, 1)), (0.8, (1.10, 1.10, 1.10, 1))]), 1.0, "MULTIPLY")
    rock = mix(rock, ramp(ao.outputs["AO"], [(0.0, rgb(srgb("#4e2112"))), (0.85, W)]), 1.0, "MULTIPLY")
    rock = mix(rock, ramp(ao2.outputs["AO"], [(0.3, (0.55, 0.5, 0.48, 1)), (0.95, W)]), 1.0, "MULTIPLY")
    rock = mix(rock, rgb(ROCK_L * 1.12), mth("MULTIPLY", edge, 0.55))
    # dust settled on the surfaces facing up, broken by noise ; a dusty skirt at the foot (ground contact)
    up = ramp(mth("ADD", nsep.outputs["Z"], mth("MULTIPLY", mth("SUBTRACT", noise(4.0 / cs, 4, 0.6), 0.5), 0.5)),
              [(0.65, B), (0.92, W)])
    foot = ramp(mth("ADD", sep.outputs["Z"], mth("MULTIPLY", mth("SUBTRACT", noise(3.0, 3, 0.6), 0.5), 0.12 * u)),
                [(0.02 * u, W), (0.16 * u, B)])
    dust = mth("MULTIPLY", mth("MAXIMUM", mth("MULTIPLY", up, ao.outputs["AO"]), foot), 0.32)
    # a block rotated freely gets its dust from the terrain blending shader, not from the bake
    col = mix(rock, rgb(DUST), dust) if r.get("dust", True) else rock
    bs = N("ShaderNodeBsdfPrincipled"); out = N("ShaderNodeOutputMaterial")
    L(col, bs.inputs["Base Color"])
    rough = mth("ADD", mth("MULTIPLY", mth("SUBTRACT", noise(6.0, 3, 0.5), 0.5), 0.12), 0.9)
    rough = mth("SUBTRACT", rough, mth("MULTIPLY", edge, 0.12))
    L(rough, bs.inputs["Roughness"]); L(bs.outputs[0], out.inputs["Surface"])
    return m

# ------------------------------------------------------------------ bake / textures
def new_img(name, size, noncolor):
    img = bpy.data.images.get(name)
    if img: bpy.data.images.remove(img)
    img = bpy.data.images.new(name, size, size, alpha=True)
    img.colorspace_settings.name = "Non-Color" if noncolor else "sRGB"
    return img

def bake(lo, hp, kind_, img, cage, **kw):
    mat = bpy.data.materials.get("_BakeTarget") or bpy.data.materials.new("_BakeTarget")
    mat.use_nodes = True; nt = mat.node_tree; nt.nodes.clear()
    t = nt.nodes.new("ShaderNodeTexImage"); t.image = img; nt.nodes.active = t
    old = lo.data.materials[0]; lo.data.materials[0] = mat
    for o in bpy.context.view_layer.objects: o.select_set(False)
    hp.select_set(True); lo.select_set(True); bpy.context.view_layer.objects.active = lo
    bpy.ops.object.bake(type=kind_, use_selected_to_active=True, cage_extrusion=cage, max_ray_distance=cage * 2.5,
                        margin=16, margin_type="EXTEND", use_clear=True, **kw)
    lo.data.materials[0] = old

def pixels(img):
    s = img.size[0]; px = np.empty(s * s * 4, np.float32); img.pixels.foreach_get(px); return px.reshape(s, s, 4)

def save_png(name, rgba, path, noncolor):
    img = bpy.data.images.get(name)
    if img: bpy.data.images.remove(img)
    h, w = rgba.shape[:2]
    img = bpy.data.images.new(name, w, h, alpha=True)
    img.colorspace_settings.name = "Non-Color" if noncolor else "sRGB"
    img.pixels.foreach_set(rgba.astype(np.float32).ravel())
    img.filepath_raw = path; img.file_format = "PNG"; img.save()
    img.alpha_mode = "CHANNEL_PACKED"
    return img

def make_material(model, imgs):
    m = bpy.data.materials.get("M_" + model) or bpy.data.materials.new("M_" + model)
    m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial"); bs = nt.nodes.new("ShaderNodeBsdfPrincipled")
    tb, tn, tm = (nt.nodes.new("ShaderNodeTexImage") for _ in range(3))
    tb.image, tn.image, tm.image = imgs
    nm = nt.nodes.new("ShaderNodeNormalMap"); inv = nt.nodes.new("ShaderNodeMath"); inv.operation = "SUBTRACT"
    inv.inputs[0].default_value = 1.0
    nt.links.new(tb.outputs["Color"], bs.inputs["Base Color"])
    nt.links.new(tn.outputs["Color"], nm.inputs["Color"]); nt.links.new(nm.outputs["Normal"], bs.inputs["Normal"])
    nt.links.new(tm.outputs["Color"], bs.inputs["Metallic"])
    nt.links.new(tm.outputs["Alpha"], inv.inputs[1]); nt.links.new(inv.outputs[0], bs.inputs["Roughness"])
    nt.links.new(bs.outputs[0], out.inputs["Surface"])
    m.diffuse_color = (0.45, 0.12, 0.05, 1)
    preview_detail(m)
    return m

def preview_detail(m):
    """Preview only (renders) : the shared Rock_Detail on the DetailUV, as Unity's Standard detail does it
    (albedo x2 in gamma space, detail normal added to the base normal)."""
    d = f"{PROJ}/Assets/Resources/Models/Nature/Rock_Detail"
    if not os.path.exists(f"{d}/Rock_Detail_Albedo.png"): return
    nt = m.node_tree; L = nt.links.new
    bs = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED")
    base_col = bs.inputs["Base Color"].links[0].from_socket
    base_nrm = bs.inputs["Normal"].links[0].from_socket
    uv = nt.nodes.new("ShaderNodeUVMap"); uv.uv_map = "DetailUV"
    def img(name, noncolor):
        i = bpy.data.images.get(name + ".png") or bpy.data.images.load(f"{d}/{name}.png", check_existing=True)
        i.colorspace_settings.name = "Non-Color" if noncolor else "sRGB"
        t = nt.nodes.new("ShaderNodeTexImage"); t.image = i; L(uv.outputs["UV"], t.inputs["Vector"]); return t
    ta, tn = img("Rock_Detail_Albedo", False), img("Rock_Detail_Normal", True)
    # gamma-space x2 : linear albedo * (detail_linear / 0.214)
    mul = nt.nodes.new("ShaderNodeMix"); mul.data_type = "RGBA"; mul.blend_type = "MULTIPLY"; mul.inputs[0].default_value = 1.0
    sc = nt.nodes.new("ShaderNodeVectorMath"); sc.operation = "SCALE"; sc.inputs["Scale"].default_value = 1 / 0.214
    L(ta.outputs["Color"], sc.inputs[0]); L(base_col, mul.inputs[6]); L(sc.outputs[0], mul.inputs[7])
    L(mul.outputs[2], bs.inputs["Base Color"])
    nm2 = nt.nodes.new("ShaderNodeNormalMap"); nm2.uv_map = "DetailUV"; L(tn.outputs["Color"], nm2.inputs["Color"])
    geo = nt.nodes.new("ShaderNodeNewGeometry")
    add = nt.nodes.new("ShaderNodeVectorMath"); add.operation = "ADD"
    sub = nt.nodes.new("ShaderNodeVectorMath"); sub.operation = "SUBTRACT"
    nrm = nt.nodes.new("ShaderNodeVectorMath"); nrm.operation = "NORMALIZE"
    L(base_nrm, add.inputs[0]); L(nm2.outputs["Normal"], add.inputs[1])
    L(add.outputs[0], sub.inputs[0]); L(geo.outputs["Normal"], sub.inputs[1]); L(sub.outputs[0], nrm.inputs[0])
    L(nrm.outputs[0], bs.inputs["Normal"])

# ------------------------------------------------------------------ shared detail texture (close-up grain)
DETAIL_TILE = 1.5      # m covered by one tile of Rock_Detail (UV1 of every rock is in world scale : 1 unit = 1 tile)
DETAIL_TEX = 1024

def detail_uv(ob):
    """UV1 = UV0 rescaled to the world : one unit = DETAIL_TILE m (smart UV keeps one texel density per model)."""
    me = ob.data
    n = len(me.loops)
    uv = np.zeros(n * 2); me.uv_layers[0].data.foreach_get("uv", uv); uv = uv.reshape(-1, 2)
    co = np.zeros(len(me.vertices) * 3); me.vertices.foreach_get("co", co); co = co.reshape(-1, 3)
    vi = np.zeros(n, np.int64); me.loops.foreach_get("vertex_index", vi)
    a3 = auv = 0.0
    for p in me.polygons:
        l = list(p.loop_indices)
        if len(l) != 3: continue
        P = co[vi[l]]; U = uv[l]
        a3 += np.linalg.norm(np.cross(P[1] - P[0], P[2] - P[0])) / 2
        auv += abs((U[1, 0] - U[0, 0]) * (U[2, 1] - U[0, 1]) - (U[1, 1] - U[0, 1]) * (U[2, 0] - U[0, 0])) / 2
    k = math.sqrt(a3 / auv) / DETAIL_TILE
    while len(me.uv_layers) > 1: me.uv_layers.remove(me.uv_layers[1])
    l1 = me.uv_layers.new(name="DetailUV"); l1.data.foreach_set("uv", (uv * k).ravel())
    me.uv_layers.active_index = 0
    for i, layer in enumerate(me.uv_layers): layer.active_render = (i == 0)
    return k

def periodic_noise(rng, size, f0, f1, beta):
    """Tileable noise : random spectrum, band f0..f1 cycles per tile, power ~ f^-beta, normalised to 0..1."""
    fy = np.fft.fftfreq(size) * size; fx = np.fft.rfftfreq(size) * size
    f = np.hypot(fy[:, None], fx[None, :])
    amp = np.where((f >= f0) & (f <= f1), np.maximum(f, 1) ** (-beta / 2), 0.0)
    spec = amp * (rng.normal(size=f.shape) + 1j * rng.normal(size=f.shape))
    n = np.fft.irfft2(spec, s=(size, size))
    return (n - n.min()) / (n.max() - n.min())

def build_detail_texture():
    """Rock_Detail_Albedo (grey, 0.5 = neutral for the Standard detail x2) and Rock_Detail_Normal : sand grain,
    small pits, tileable. Kept subtle : it only adds definition at arm's length."""
    folder = f"{PROJ}/Assets/Resources/Models/Nature/Rock_Detail"; os.makedirs(folder, exist_ok=True)
    S = DETAIL_TEX; rng = np.random.default_rng(77)
    grain = periodic_noise(rng, S, 60, S / 2, 1.2)                 # 1.5 - 25 mm grains
    mid = periodic_noise(rng, S, 6, 60, 2.0)                       # 2.5 - 25 cm undulation
    pitn = periodic_noise(rng, S, 25, 120, 1.5)
    pits = sstep(0.70, 0.80, pitn)                                 # small round hollows
    # no hairline cracks : random crack lines read as worms (rejected on the deposits)
    h = 0.0024 * grain + 0.004 * mid - 0.003 * pits       # metres
    px = DETAIL_TILE / S
    dx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) / (2 * px); dy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) / (2 * px)
    n = np.dstack([-dx, -dy, np.ones_like(h)]); n /= np.linalg.norm(n, axis=2)[..., None]
    speck = sstep(0.82, 0.9, periodic_noise(rng, S, 150, S / 2, 0.5))
    g = 0.512 + 0.10 * (grain - 0.5) + 0.06 * (mid - 0.5) - 0.10 * pits + 0.05 * speck
    one = np.ones((S, S))
    save_png("Rock_Detail_Albedo", np.dstack([g, g * 0.99, g * 0.98, one]), f"{folder}/Rock_Detail_Albedo.png", False)
    save_png("Rock_Detail_Normal", np.dstack([n * 0.5 + 0.5, one]), f"{folder}/Rock_Detail_Normal.png", True)
    return dict(gmin=float(g.min()), gmax=float(g.max()), slope=float(np.abs(dx).max()))

# ------------------------------------------------------------------ build
def collections():
    col = bpy.data.collections.get("Models")
    if col is None: col = bpy.data.collections.new("Models"); bpy.context.scene.collection.children.link(col)
    hpcol = bpy.data.collections.get("_HighPoly")
    if hpcol is None: hpcol = bpy.data.collections.new("_HighPoly"); bpy.context.scene.collection.children.link(hpcol)
    return col, hpcol

def clear_model(model):
    for o in list(bpy.data.objects):
        if o.name in (model, "Body", "Collider", "_HP_Body", "_shape") or (o.parent and o.parent.name == model):
            bpy.data.objects.remove(o)
    bpy.context.view_layer.update()

def build_geometry(model):
    """Step 1 : shape, high-poly, game mesh and collider, the model at the origin (Body / Collider named plainly)."""
    r = MODELS[model]
    col, hpcol = collections()
    clear_model(model)
    tmp = bpy.data.materials.get("M_" + model) or bpy.data.materials.new("M_" + model)
    base = shape(r, col)
    hp = high_poly(r, base, hpcol)
    lo, lv = low_poly(r, base, hp, col, tmp)
    bpy.data.objects.remove(base); bpy.context.view_layer.update()
    cl = collider(r, lo, col)
    root = bpy.data.objects.new(model, None); col.objects.link(root)
    lo.parent = root; cl.parent = root; root["lo_voxel"] = lv
    return dict(model=model, hp_verts=len(hp.data.vertices), lo_tris=len(lo.data.polygons), col_tris=len(cl.data.polygons),
                lo_voxel=round(lv, 3), dims=tuple(round(x, 2) for x in lo.dimensions))

def bake_textures(model, samples=16):
    """Step 2 : bake the high-poly material onto Body, save the texture set in the family folder."""
    r = MODELS[model]
    folder = f"{PROJ}/Assets/Resources/Models/Nature/{family(model)}"; os.makedirs(folder, exist_ok=True)
    root = bpy.data.objects[model]
    lo = [c for c in root.children if c.name.startswith("Body")][0]
    hp = bpy.data.objects["_HP_Body"]
    hm = hp_material(r); hp.data.materials.clear(); hp.data.materials.append(hm)
    hpcol = bpy.data.collections["_HighPoly"]; hpcol.hide_render = False; hp.hide_render = False
    cage = max(0.04, 1.0 * root.get("lo_voxel", 0.07 * r["unit"]))
    sc = bpy.context.scene; eng = sc.render.engine; sc.render.engine = "CYCLES"
    try: sc.cycles.device = "GPU"
    except Exception: pass
    T = r["tex"]
    sc.cycles.samples = samples
    i_col = new_img("_bk_col", T, False); bake(lo, hp, "DIFFUSE", i_col, cage, pass_filter={"COLOR"})
    sc.cycles.samples = 4
    i_nrm = new_img("_bk_nrm", T, True); bake(lo, hp, "NORMAL", i_nrm, cage, normal_space="TANGENT")
    i_rgh = new_img("_bk_rgh", T, True); bake(lo, hp, "ROUGHNESS", i_rgh, cage)
    sc.render.engine = eng
    pc, pn, pr = pixels(i_col), pixels(i_nrm), pixels(i_rgh)
    one = np.ones((T, T)); z = 0 * one
    imgs = (save_png(model + "_BaseColor", np.dstack([pc[..., :3], one]), f"{folder}/{model}_BaseColor.png", False),
            save_png(model + "_Normal", np.dstack([pn[..., :3], one]), f"{folder}/{model}_Normal.png", True),
            save_png(model + "_MetallicSmoothness", np.dstack([z, z, z, 1 - pr[..., 0]]),
                     f"{folder}/{model}_MetallicSmoothness.png", True))
    for i in (i_col, i_nrm, i_rgh): bpy.data.images.remove(i)
    make_material(model, imgs)
    hpcol.hide_render = True
    return dict(model=model, cage=round(cage, 3))

def export(model, slot=None):
    """Step 3 : export the FBX, rename Body / Collider to unique names in the .blend, drop the high-poly,
    move the model to its place on the overview board."""
    root = bpy.data.objects[model]
    body = [c for c in root.children if c.name.startswith("Body") or c.name.endswith("_Body")][0]
    cl = [c for c in root.children if c.name.startswith("Collider") or c.name.endswith("_Collider")][0]
    body.name, cl.name = "Body", "Collider"
    loc = root.location.copy(); root.matrix_world = Matrix()
    for o in bpy.context.view_layer.objects: o.select_set(False)
    for o in (root, body, cl): o.select_set(True)
    bpy.context.view_layer.objects.active = root
    fbx = f"{PROJ}/Assets/Resources/Models/Nature/{family(model)}/{model}.fbx"
    bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, object_types={'EMPTY', 'MESH'},
        apply_scale_options='FBX_SCALE_UNITS', bake_space_transform=False, axis_forward='-Z', axis_up='Y',
        mesh_smooth_type='FACE', add_leaf_bones=False, path_mode='RELATIVE', bake_anim=False)
    bm = bmesh.new(); bm.from_mesh(body.data)
    nm = sum(1 for e in bm.edges if not e.is_manifold); vol = bm.calc_volume(signed=True); bm.free()
    body.name, cl.name = model + "_Body", model + "_Collider"
    hp = bpy.data.objects.get("_HP_Body")
    if hp: bpy.data.objects.remove(hp)
    root.location = slot if slot is not None else loc
    return dict(model=model, nonmanifold=nm, volume=round(vol, 3))
