# Assembly test of the cliff kit (Instructions/Génération du terrain, AAA kitbashing) : a heightmap terrain with a
# steep cliff, covered by instances of kit pieces placed by the rules of "04 - Placement des rochers" (three passes,
# half sunk in the slope, overlapping, rotated on 3 axes, scaled), rendered in Cycles. Only a review tool : renders
# go to the scratchpad, the "_Assembly" collection is deleted before saving Rocks.blend (assembly_clear).
# The dark lines of the rock material are a TEST stand-in for the world-space strata shader, not the final look.
# Run in Blender : ns = {}; exec(open(".../rk_assembly.py", encoding="utf-8").read(), ns); ns["assembly_test"](...)
import bpy, bmesh, math
import numpy as np
from mathutils import Vector, Euler, noise as mn

def assembly_clear():
    col = bpy.data.collections.get("_Assembly")
    if col:
        for o in list(col.objects): bpy.data.objects.remove(o)
        bpy.data.collections.remove(col)
    for me in list(bpy.data.meshes):
        if me.name.startswith(("_Asm", "_Terrain")) and me.users == 0: bpy.data.meshes.remove(me)

def _material(name, rock):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name); m.use_nodes = True
    nt = m.node_tree; nt.nodes.clear()
    out = nt.nodes.new("ShaderNodeOutputMaterial"); bs = nt.nodes.new("ShaderNodeBsdfPrincipled")
    bs.inputs["Roughness"].default_value = 0.9
    nt.links.new(bs.outputs[0], out.inputs[0])
    if not rock:
        bs.inputs["Base Color"].default_value = (0.55, 0.30, 0.17, 1); return m
    geo = nt.nodes.new("ShaderNodeNewGeometry")
    wv = nt.nodes.new("ShaderNodeTexWave"); wv.wave_type = "BANDS"; wv.bands_direction = "Z"
    wv.inputs["Scale"].default_value = 0.11; wv.inputs["Distortion"].default_value = 1.2; wv.inputs["Detail"].default_value = 2.0
    nt.links.new(geo.outputs["Position"], wv.inputs["Vector"])
    ramp = nt.nodes.new("ShaderNodeValToRGB"); e = ramp.color_ramp.elements
    e[0].color = (0.25, 0.12, 0.07, 1); e[1].position = 0.05; e[1].color = (0.72, 0.42, 0.28, 1)
    ramp.color_ramp.elements.new(0.6).color = (0.66, 0.37, 0.24, 1)
    nt.links.new(wv.outputs["Fac"], ramp.inputs[0]); nt.links.new(ramp.outputs[0], bs.inputs["Base Color"])
    return m

def assembly_test(pieces, out, H=26.0, tilt=0.12, seed=7, samples=24, big_scale=(0.9, 1.5), rows=((0.2, 0.32), (0.55, 0.7)), medium=True, spacing=(0.6, 0.8)):
    """pieces : dicts (name, role, front=deg, weight). role 'block' = any yaw (6-sided), 'face' = its front (local
    azimuth 'front', -90 = -Y) turned to the outside of the cliff +-20 deg, 'rim' = a face piece on the top edge.
    Uses the kept high-poly '_HP_<name>' (or '_HP_Body') if present, else the Body. out : '%d' png path."""
    rng = np.random.default_rng(seed)
    assembly_clear()
    col = bpy.data.collections.new("_Assembly"); bpy.context.scene.collection.children.link(col)
    hidden = [o for o in bpy.data.objects if o.type in ("MESH", "EMPTY") and not o.hide_render]
    for o in hidden: o.hide_render = True
    def cliff_y(x): return mn.noise(Vector((x * 0.03, 1.7, 0.3))) * 8.0 + mn.noise(Vector((x * 0.09, 4.1, 0.3))) * 2.0
    def ground(x, y):
        t = np.clip((y - cliff_y(x) + 3.0) / 6.0, 0, 1); t = t * t * (3 - 2 * t)
        return H * t + mn.noise(Vector((x * 0.05, y * 0.05, 9.0))) * 0.8
    bm = bmesh.new(); NX, NY = 140, 90
    vs = [[bm.verts.new((i - 70, j - 45, ground(i - 70, j - 45))) for j in range(NY)] for i in range(NX)]
    for i in range(NX - 1):
        for j in range(NY - 1): bm.faces.new((vs[i][j], vs[i + 1][j], vs[i + 1][j + 1], vs[i][j + 1]))
    me = bpy.data.meshes.new("_Terrain"); bm.to_mesh(me); bm.free(); me.shade_smooth()
    ter = bpy.data.objects.new("_Terrain", me); col.objects.link(ter); me.materials.append(_material("_M_AsmGround", False))
    rock = _material("_M_AsmRock", True)
    for p in pieces:
        root = bpy.data.objects[p["name"]]
        ob = bpy.data.objects.get("_HP_" + p["name"]) or bpy.data.objects.get("_HP_Body") or [c for c in root.children if "Body" in c.name][0]
        m = ob.data.copy(); m.name = "_Asm_" + p["name"]; m.materials.clear(); m.materials.append(rock)
        bb = np.array([v[:] for v in ob.bound_box]); p["_mesh"], p["_half"] = m, (bb.max(0) - bb.min(0)) / 2
    n = [0]
    def normal_az(x):                                       # azimuth of the outward normal of the cliff line
        d = (cliff_y(x + 0.5) - cliff_y(x - 0.5))
        return math.atan2(-1.0, d)
    def put(p, x, z, s, push_k, small=False):
        half = p["_half"]
        y = cliff_y(x) - 3.0 + (min(z, H) / H) * 6.0 + half[1] * s * push_k
        if small: y = cliff_y(x) - 3.0 - rng.uniform(0.5, 8.0)
        if small: rot = Euler(tuple(rng.uniform(0, 6.3, 3)))
        elif p["role"] == "block": rot = Euler((rng.normal() * tilt, rng.normal() * tilt, rng.uniform(0, 2 * math.pi)))
        else: rot = Euler((rng.normal() * tilt * 0.5, rng.normal() * tilt * 0.5,
                           normal_az(x) - math.radians(p.get("front", -90)) + rng.normal() * 0.35))
        ob = bpy.data.objects.new("_Asm_%d" % n[0], p["_mesh"]); col.objects.link(ob); n[0] += 1
        ob.location = (x, y, z); ob.scale = (s, s, s); ob.rotation_euler = rot
    def pick(roles):
        c = [p for p in pieces if p["role"] in roles]; w = np.array([p.get("weight", 1.0) for p in c])
        return c[int(rng.choice(len(c), p=w / w.sum()))]
    x = -65.0
    while x < 65:                                           # big pass : two rows up the face, overlapping
        s = rng.uniform(*big_scale)
        for z in [H * rng.uniform(*rw) for rw in rows]:
            p = pick(("block", "face")); k = s * rng.uniform(0.85, 1.1)
            put(p, x + rng.uniform(-2, 2), z, k, 0.3 if p["role"] == "face" else 0.35)
        x += 2 * pick(("block", "face"))["_half"][0] * s * rng.uniform(*spacing)
    rims = [p for p in pieces if p["role"] == "rim"]
    x = -65.0
    while rims and x < 65:                                  # rim pass : the top edge
        p = pick(("rim",)); s = rng.uniform(0.8, 1.2)
        put(p, x, H + 0.3 - p["_half"][2] * s, s, 0.2); x += 2 * p["_half"][0] * s * rng.uniform(0.75, 0.95)
    x = -62.0
    while medium and x < 65:                                # medium pass : in the gaps
        s = rng.uniform(0.45, 0.75); put(pick(("block", "face")), x, H * rng.uniform(0.1, 0.85), s, 0.1); x += rng.uniform(5, 10)
    for _ in range(60):                                     # small pass : rubble at the foot
        p = pick(("block", "face", "rim")); s = rng.uniform(0.08, 0.25)
        put(p, rng.uniform(-65, 65), p["_half"][2] * s * 0.4, s, 0.0, small=True)
    sc = bpy.context.scene; eng = sc.render.engine; sc.render.engine = "CYCLES"; sc.cycles.samples = samples
    try: sc.cycles.device = "GPU"
    except Exception: pass
    exp = sc.view_settings.exposure; sc.view_settings.exposure = -1.0
    ld = bpy.data.lights.new("_AsmSun", "SUN"); ld.energy = 3.0
    sun = bpy.data.objects.new("_AsmSun", ld); col.objects.link(sun)
    sun.rotation_euler = Euler((math.radians(55), 0, math.radians(-35)))
    cam = sc.camera; files = []
    views = [(Vector((-55, -75, 14)), Vector((0, 0, 12))), (Vector((40, -60, 30)), Vector((-5, 0, 10))),
             (Vector((-20, -130, 40)), Vector((0, 0, 10)))]
    for i, (loc, tgt) in enumerate(views):
        cam.location = loc; cam.rotation_euler = (tgt - loc).to_track_quat("-Z", "Y").to_euler()
        sc.render.filepath = out % i; bpy.ops.render.render(write_still=True); files.append(out % i)
    sc.render.engine = eng; sc.view_settings.exposure = exp
    for o in hidden: o.hide_render = False
    return dict(instances=n[0], files=files)
