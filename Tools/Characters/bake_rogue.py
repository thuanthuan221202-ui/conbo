# blender -b --python Tools/Characters/bake_rogue.py -- /path/to/Rogue_Hooded.glb
import bpy, sys, struct, json, numpy as np
from pathlib import Path
source=Path(sys.argv[-1])
out=Path(__file__).resolve().parents[2]/'Assets/Resources/BossRoom'
data=source.read_bytes()
doc=json.loads(data[20:20+int.from_bytes(data[12:16],'little')])
view=doc['bufferViews'][doc['images'][0]['bufferView']]
offset=28+int.from_bytes(data[12:16],'little')+view['byteOffset']
(out/'RogueTexture.bytes').write_bytes(data[offset:offset+view['byteLength']])
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=str(source.resolve()))
scene=bpy.context.scene
rig=next(o for o in scene.objects if o.type=='ARMATURE')
for t in rig.animation_data.nla_tracks:t.mute=True
objects=[o for o in scene.objects if o.type=='MESH' and o.name.startswith(('Rogue_', 'Knife', '2H_Crossbow'))]
clips={'idle':'Idle','run':'Running_A','attack1':'Dualwield_Melee_Attack_Slice','attack2':'Dualwield_Melee_Attack_Chop','throw':'2H_Ranged_Shoot','hitreact minor':'Hit_A','cast':'Spellcast_Shoot','death':'Death_A'}
with (out/'rogue.bytes').open('wb') as f:
 def integer(x):f.write(struct.pack('<i',x))
 def string(s):f.write(bytes([len(s)])+s.encode())
 integer(len(objects))
 indices=[]
 for ob in objects:
  mesh=ob.data;mesh.calc_loop_triangles()
  print('PART',ob.name,len(mesh.loops))
  string('RogueTexture');integer(len(mesh.loops))
  f.write(np.array([p.uv[:] for p in mesh.uv_layers.active.data],dtype='<f4').tobytes())
  indices.append(np.array([l.vertex_index for l in mesh.loops]))
  integer(3*len(mesh.loop_triangles));f.write(np.array([t.loops[:] for t in mesh.loop_triangles],dtype='<u2').tobytes())
 integer(len(clips))
 for key,clip in clips.items():
  action=min((a for a in bpy.data.actions if a.name.startswith(clip)), key=lambda a:len(a.name))
  rig.animation_data.action=action
  a,z=action.frame_range
  count=max(2,1+round((z-a)*15/scene.render.fps))
  print('CLIP',key,count)
  string(key);integer(count)
  for i,t in enumerate(np.linspace(a,z,count)):
   scene.frame_set(int(t),subframe=float(t-int(t)));deps=bpy.context.evaluated_depsgraph_get()
   for ob,idx in zip(objects,indices):
    ev=ob.evaluated_get(deps);mesh=ev.data;mat=np.array(ev.matrix_world)
    xyz=np.empty(len(mesh.vertices)*3,dtype=np.float32);mesh.vertices.foreach_get('co',xyz)
    xyz=xyz.reshape(-1,3)[idx]@mat[:3,:3].T+mat[:3,3]
    # Keep a single mesh layout. Collapse the inactive prop for each clip.
    if (ob.name.startswith('Knife') and key=='throw') or (ob.name=='2H_Crossbow' and key!='throw'):
     xyz.fill(0)
    f.write(np.rint(xyz[:,[0,2,1]]*[4096,4096,-4096]).astype('<i2').tobytes())
