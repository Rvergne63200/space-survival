# Batch bake + export of models whose geometry is already built and kept in Rocks.blend (children renamed
# "<Model>_Body" / "<Model>_Collider", high-poly kept as "_HP_<Model>"). The bake often outlasts the MCP timeout while
# still finishing : each call exports the model whose textures are ready, then starts the bake of the next one.
# Run in Blender : ns = {}; exec(open(".../rk_batch.py", encoding="utf-8").read(), ns); ns["step"](queue, slot_x0)
import bpy
from mathutils import Vector

RK = r"F:/Users/Richard/Documents/Richard/Dev/Jeux/Projets Unity/Space Survival/ArtPipeline/Blender/rk_build.py"

def _rk():
    ns = {"__name__": "rk"}; exec(open(RK, encoding="utf-8").read(), ns); return ns

def _ready(m): return len([i for i in bpy.data.images if i.name.startswith(m + "_") and i.name.rsplit("_", 1)[1] in ("BaseColor", "Normal", "MetallicSmoothness")]) == 3

def _exported(m): return m + "_Body" in bpy.data.objects and "_HP_" + m not in bpy.data.objects and "_HP_Body" not in bpy.data.objects

def step(queue, slot_x0, gap=30.0):
    """Export the model being baked if its textures are ready, start the next bake. Returns what was done."""
    ns = _rk(); done = []
    hp = bpy.data.objects.get("_HP_Body")
    if hp is not None:                                  # a bake was started : export it when finished
        m = hp["model"]
        if not _ready(m): return dict(waiting=m)
        bpy.data.collections["_HighPoly"].hide_render = True
        i = queue.index(m)
        done.append(ns["export"](m, slot=Vector((slot_x0 + i * gap, 0, 0))))
        bpy.ops.wm.save_mainfile()
    todo = [m for m in queue if "_HP_" + m in bpy.data.objects]
    if not todo: return dict(done=done, left=[])
    m = todo[0]
    root = bpy.data.objects[m]; root.hide_render = False
    for c in root.children:
        c.name = "Body" if c.name.endswith("_Body") else "Collider"; c.hide_render = False
    hp = bpy.data.objects["_HP_" + m]; hp.name = "_HP_Body"; hp["model"] = m
    ns["bake_textures"](m)                              # may outlast the MCP timeout
    return dict(done=done, baking=m, left=todo[1:])
