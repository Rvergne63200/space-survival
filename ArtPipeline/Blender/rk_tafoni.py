# Honeycomb weathering (tafoni) carved in the geometry of a rock, on top of rk_build.py (loaded first with exec).
# Test variant : the model is rebuilt from its rk_build recipe, the shape gets honeycomb pits in patches on its steep
# and overhanging faces before the high-poly, the game mesh gets more triangles so the biggest pits change its
# silhouette, and the texture set + FBX go to a test folder (the original model is not touched).
#   exec(open(PROJ + "/ArtPipeline/Blender/rk_build.py").read()); exec(open(PROJ + "/ArtPipeline/Blender/rk_tafoni.py").read())
#   build_tafoni("Rock_Eroded_04") ; bake_tafoni("Rock_Eroded_04") ; export_tafoni("Rock_Eroded_04")
import bpy, os, math
import numpy as np
from mathutils import Vector, noise as mn

TEST_DIR = PROJ + "/Assets/Materials/Tests/RockWorldBlend"

# Octaves of honeycomb pits : (cell size in units of the rock "unit", depth in units, share of cells holding a pit)
TAFONI_OCTAVES = ((0.5, 0.22, 0.9), (0.22, 0.1, 0.7), (0.09, 0.035, 0.4))

def hash3(p, seed):
    h = math.sin(p.x * 127.1 + p.y * 311.7 + p.z * 74.7 + seed * 19.19) * 43758.5453
    return h - math.floor(h)

def honeycomb(ob, r, coverage=0.5, strength=1.0):
    """Carves round pits nested in each other (several octaves, the deepest wins) along the normal, in patches
    (low frequency noise) on the steep and overhanging faces ; the tops stay smooth (wind-polished)."""
    u = r["unit"]
    co, nr = verts_normals(ob.data)
    rng = np.random.default_rng(r["seed"] + 77)
    off = Vector(rng.uniform(-100, 100, 3))
    steep = sstep(0.75, 0.25, nr[:, 2])                                     # walls 1, overhangs 1, tops 0
    patch = fbm(co, off, 0.35 / u, 3) * 0.6 + fbm(co, off + Vector((3, 7, 1)), 1.0 / u, 2) * 0.4
    mask = sstep(1.0 - coverage - 0.12, 1.0 - coverage + 0.12, patch + 0.5) * steep    # coverage = share of the walls
    disp = np.zeros(len(co))
    for oi, (cell, depth, chance) in enumerate(TAFONI_OCTAVES):
        c = cell * u
        for i in np.nonzero(mask > 0.02)[0]:
            q = Vector(co[i]) / c + off * (oi + 1)
            dists, pts = mn.voronoi(q, distance_metric="DISTANCE", exponent=2.5)
            if hash3(pts[0], oi) > chance: continue
            r_ = 0.42 + 0.25 * hash3(pts[0], oi + 10)
            d = dists[0] / r_
            if d >= 1.0: continue
            bowl = (1.0 - d * d) ** 0.6 * (0.55 + 0.45 * hash3(pts[0], oi + 20))
            disp[i] = min(disp[i], -bowl * depth * u * mask[i] * strength)
    set_co(ob.data, co + nr * disp[:, None])
    return int(np.count_nonzero(disp < -0.01 * u))

def build_tafoni(model, tris_k=2.0, coverage=0.5, name=None):
    """The model rebuilt with honeycomb pits, as <model>_Tafoni (Body / Collider, at the origin). With name=model the
    root takes the model's own name : rk_build.bake_textures / export then replace the original in its family folder."""
    r = dict(MODELS[model]); r["tris"] = int(r["tris"] * tris_k)
    name = name or model + "_Tafoni"
    col, hpcol = collections()
    clear_model(name)
    tmp = bpy.data.materials.get("M_" + name) or bpy.data.materials.new("M_" + name)
    base = shape(r, col)
    pitted = honeycomb(base, r, coverage)
    apply_mod(base, "SMOOTH", factor=0.4, iterations=1)
    hp = high_poly(r, base, hpcol)
    lo, lv = low_poly(r, base, hp, col, tmp)
    bpy.data.objects.remove(base); bpy.context.view_layer.update()
    cl = collider(r, lo, col)
    root = bpy.data.objects.new(name, None); col.objects.link(root)
    lo.parent = root; cl.parent = root; root["lo_voxel"] = lv
    return dict(model=name, pitted_verts=pitted, hp_verts=len(hp.data.vertices), lo_tris=len(lo.data.polygons),
                lo_voxel=round(lv, 3), dims=tuple(round(x, 2) for x in lo.dimensions))

# Batch validated on 2026-11-26 (witness Rock_Eroded_04) : the large rocks, carved in place (same names and GUIDs).
# tris_k : the giants get twice their triangles, the others 1.5x.
BATCH = ["Rock_Eroded_0%d" % i for i in range(1, 7)] + ["Rock_Giant_01", "Rock_Giant_02", "Rock_Giant_03",
         "Rock_Cliff_01", "Rock_Cliff_02", "Rock_Cliff_03", "Rock_Butte_01", "Rock_Butte_02", "Rock_Large_01",
         "Rock_Large_02", "Rock_Large_03", "Rock_Hoodoo_01", "Rock_Hoodoo_02", "Rock_Arch_01", "Rock_Arch_02",
         "Rock_Spire_01", "Rock_Balanced_01"]

def carve_in_place(model, coverage=0.42):
    """Step 1 of the batch : the carved model under its own name (then rk_build.bake_textures and export)."""
    tris_k = 2.0 if MODELS[model].get("hp_verts", 0) >= 600000 else 1.5
    return build_tafoni(model, tris_k=tris_k, coverage=coverage, name=model)

def bake_tafoni(model, samples=16):
    """Same bake as rk_build.bake_textures, into the test folder."""
    r = MODELS[model]; name = model + "_Tafoni"
    folder = f"{TEST_DIR}/{name}"; os.makedirs(folder, exist_ok=True)
    root = bpy.data.objects[name]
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
    imgs = (save_png(name + "_BaseColor", np.dstack([pc[..., :3], one]), f"{folder}/{name}_BaseColor.png", False),
            save_png(name + "_Normal", np.dstack([pn[..., :3], one]), f"{folder}/{name}_Normal.png", True),
            save_png(name + "_MetallicSmoothness", np.dstack([z, z, z, 1 - pr[..., 0]]),
                     f"{folder}/{name}_MetallicSmoothness.png", True))
    for i in (i_col, i_nrm, i_rgh): bpy.data.images.remove(i)
    make_material(name, imgs)
    hpcol.hide_render = True
    return dict(model=name, cage=round(cage, 3))

def export_tafoni(model):
    """FBX in the test folder, same settings as rk_build.export."""
    name = model + "_Tafoni"
    root = bpy.data.objects[name]
    body = [c for c in root.children if c.name.startswith("Body")][0]
    cl = [c for c in root.children if c.name.startswith("Collider")][0]
    body.name, cl.name = "Body", "Collider"
    for o in bpy.context.view_layer.objects: o.select_set(False)
    for o in (root, body, cl): o.select_set(True)
    bpy.context.view_layer.objects.active = root
    fbx = f"{TEST_DIR}/{name}/{name}.fbx"
    bpy.ops.export_scene.fbx(filepath=fbx, use_selection=True, object_types={'EMPTY', 'MESH'},
        apply_scale_options='FBX_SCALE_UNITS', bake_space_transform=False, axis_forward='-Z', axis_up='Y',
        mesh_smooth_type='FACE', add_leaf_bones=False, path_mode='RELATIVE', bake_anim=False)
    return dict(model=name, fbx=fbx)
