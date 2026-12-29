"""Create an editable first-pass rig from Detective V4 GLB. Run Blender headless.
Usage: blender -b -t 4 --python rig_detective_v4.py -- source.glb output_dir
Original source is never modified. Animations are original test keyframes, not store assets.
"""
import bpy, math, os, sys, json
import numpy as np
from mathutils import Vector, Quaternion
from pathlib import Path
from math import radians as R, sin, cos, pi
args=sys.argv[sys.argv.index('--')+1:]
src=Path(args[0]).resolve(); out=Path(args[1]).resolve();out.mkdir(parents=True,exist_ok=True)
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.gltf(filepath=str(src))
meshes=[o for o in bpy.context.scene.objects if o.type=='MESH']
source_tris=sum(len(o.data.polygons) for o in meshes)
scale=1.69/1.9000120163
for o in meshes:
 bpy.ops.object.select_all(action='DESELECT'); o.select_set(True);bpy.context.view_layer.objects.active=o
 o.scale*=scale;bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
 target=105000 if o.name=='Detective' else 2500
 m=o.modifiers.new('Runtime reduction','DECIMATE');m.ratio=min(1.0,target/len(o.data.polygons));m.use_collapse_triangulate=True
 bpy.ops.object.modifier_apply(modifier=m.name)
 print('REDUCED',o.name,len(o.data.vertices),len(o.data.polygons),flush=True)
# Rest pose measured on the V4 T-pose; forward is Blender -Y.
arm=bpy.data.armatures.new('TLW_V4_Humanoid');rig=bpy.data.objects.new('Detective_V4_Rig',arm);bpy.context.collection.objects.link(rig)
bpy.ops.object.select_all(action='DESELECT');rig.select_set(True);bpy.context.view_layer.objects.active=rig
rig.show_in_front=True;arm.display_type='OCTAHEDRAL';bpy.ops.object.mode_set(mode='EDIT')
segments={}
def bone(name,h,t,parent=None,deform=True):
 b=arm.edit_bones.new(name);b.head=Vector(h)*scale;b.tail=Vector(t)*scale;b.use_deform=deform
 if parent:b.parent=arm.edit_bones[parent];b.use_connect=(b.parent.tail-b.head).length<1e-5
 if deform:segments[name]=(tuple(h),tuple(t))
 return b
bone('Root',(0,0,0),(0,0,.15),deform=False)
bone('Hips',(0,.025,1.025),(0,.02,1.14),'Root')
bone('Spine',(0,.02,1.14),(0,.012,1.32),'Hips')
bone('Chest',(0,.012,1.32),(0,.02,1.54),'Spine')
bone('Neck',(0,.02,1.54),(0,.015,1.66),'Chest')
bone('Head',(0,.015,1.66),(0,.01,1.88),'Neck')
for s,sgn in [('L',1),('R',-1)]:
 def P(x,y,z):return (sgn*x,y,z)
 bone('Shoulder.'+s,P(.04,.02,1.52),P(.185,.018,1.525),'Chest')
 bone('UpperArm.'+s,P(.185,.018,1.525),P(.397,.007,1.515),'Shoulder.'+s)
 bone('LowerArm.'+s,P(.397,.007,1.515),P(.615,-.005,1.515),'UpperArm.'+s)
 bone('Hand.'+s,P(.615,-.005,1.515),P(.763,-.015,1.515),'LowerArm.'+s)
 bone('UpperLeg.'+s,P(.115,.025,1.025),P(.151,.015,.56),'Hips')
 bone('LowerLeg.'+s,P(.151,.015,.56),P(.165,.035,.115),'UpperLeg.'+s)
 bone('Foot.'+s,P(.165,.035,.115),P(.17,-.105,.045),'LowerLeg.'+s)
 bone('Toes.'+s,P(.17,-.105,.045),P(.18,-.178,.035),'Foot.'+s)
bpy.ops.object.mode_set(mode='OBJECT')
# Anatomically constrained soft weights. Avoid assigning coat/torso vertices to hands,
# opposite legs, or hair to shoulders. Four influences at most; all sum to one.
def smooth(a,b,x):
 x=np.clip((x-a)/(b-a),0,1); return x*x*(3-2*x)
names=list(segments); ni={n:i for i,n in enumerate(names)}
def segment_dist(p,a,b):
 a=np.array(a);b=np.array(b);d=b-a
 t=np.clip(((p-a)@d)/(d@d),0,1);return np.linalg.norm(p-(a+t[:,None]*d),axis=1)
for o in meshes:
 n=len(o.data.vertices);raw=np.empty(n*3,dtype=np.float32);o.data.vertices.foreach_get('co',raw);p=raw.reshape(-1,3)/scale
 x,y,z=p.T;ax=np.abs(x)
 weights=np.zeros((n,len(names)),np.float32)
 if o.name!='Detective':
  weights[:,ni['Head']]=1
 else:
  # Head and neck are deliberately pinned independent of hair cards.
  head=smooth(1.58,1.68,z)*(1-smooth(.12,.22,ax))
  neck=smooth(1.48,1.59,z)*(1-head)*(1-smooth(.12,.22,ax))
  # Define upright torso distribution.
  hips=(1-smooth(1.06,1.20,z))
  spine=smooth(1.06,1.20,z)*(1-smooth(1.28,1.40,z))
  chest=smooth(1.28,1.40,z)
  upper=(1-head-neck)
  # Arms are a continuous T pose horizontal region; only blend at shoulder.
  arm_mix=smooth(.16,.27,ax)*smooth(1.34,1.45,z)*(1-smooth(1.62,1.69,z))
  # Long coat hem moves with the matching leg, transitioning into pelvis.
  leg_mix=(1-smooth(.88,1.09,z))*(1-arm_mix)
  body=(1-arm_mix-leg_mix)*upper
  weights[:,ni['Hips']]=hips*body
  weights[:,ni['Spine']]=spine*body
  weights[:,ni['Chest']]=chest*body
  weights[:,ni['Neck']]=neck
  weights[:,ni['Head']]=head
  # Smooth symmetric limb assignment; cross-side blend only near coat's centre line.
  for s,side in [('L',smooth(-.025,.025,x)),('R',1-smooth(-.025,.025,x))]:
   sh=(1-smooth(.18,.26,ax))
   ua=smooth(.18,.26,ax)*(1-smooth(.35,.44,ax))
   fa=smooth(.35,.44,ax)*(1-smooth(.58,.65,ax))
   ha=smooth(.58,.65,ax)
   for nm,w in [('Shoulder',sh),('UpperArm',ua),('LowerArm',fa),('Hand',ha)]:
    weights[:,ni[nm+'.'+s]]=arm_mix*side*w*upper
   thigh=smooth(.48,.64,z); shin=smooth(.08,.17,z)*(1-thigh); 
   toe=(1-smooth(.06,.12,z))*smooth(.075,.145,-y)
   ankle=(1-thigh-shin)
   toe=np.minimum(ankle,toe);foot=ankle-toe
   for nm,w in [('UpperLeg',thigh),('LowerLeg',shin),('Foot',foot),('Toes',toe)]:
    weights[:,ni[nm+'.'+s]]=leg_mix*side*w*upper
  # Rigid head geometry, including face and bob, exactly preserved.
  rigid=(z>1.68)&(ax<.16);weights[rigid]=0;weights[rigid,ni['Head']]=1
 # Normalize and limit to four highest weights.
 top=np.argsort(weights,axis=1)[:,-4:]; selected=np.take_along_axis(weights,top,axis=1)
 selected[selected<.0001]=0;den=selected.sum(1);assert np.all(den>0),o.name
 selected/=den[:,None]
 groups=[o.vertex_groups.new(name=name) for name in names]
 for k,g in enumerate(groups):
  rows,columns=np.where((top==k)&(selected>0))
  for v,col in zip(rows,columns):g.add([int(v)],float(selected[v,col]),'REPLACE')
 mod=o.modifiers.new('V4 Humanoid Skin','ARMATURE');mod.object=rig;mod.use_deform_preserve_volume=False;o.parent=rig
 print('SKIN',o.name,'vertices',n,'max influences',int((selected>0).sum(1).max()),'max sum error',float(abs(selected.sum(1)-1).max()),flush=True)
# Helpers for rotations in the armature object's rest-space axes.
def worldrot(name, axis, angle):
 pb=rig.pose.bones[name];q=pb.bone.matrix_local.to_quaternion()
 return q.inverted() @ Quaternion(axis,R(angle)) @ q
def qmul(name,*angles):
 q=Quaternion()
 for axis,a in angles:q=q@worldrot(name,axis,a)
 return q
X=(1,0,0);Y=(0,1,0);Z=(0,0,1)
def framepose(frame, kind, phase=0, strength=1):
 for b in rig.pose.bones:
  b.rotation_mode='QUATERNION';b.rotation_quaternion=Quaternion();b.location=(0,0,0)
 # drop arms naturally from T rest, with subtle elbow flex.
 def setr(name,*rot): rig.pose.bones[name].rotation_quaternion=qmul(name,*rot)
 for s,sign in [('L',1),('R',-1)]:
  arm_swing=0;leg_swing=0;knee=3;elbow=6
  if kind in ('Walk','Run'):
   cycle=phase+(0 if s=='L' else pi)
   a=22 if kind=='Walk' else 37
   leg_swing=a*cos(cycle)*strength
   knee=4+(25 if kind=='Walk' else 58)*max(0,-sin(cycle))*strength
   arm_swing=-.68*leg_swing;elbow=12 if kind=='Walk' else 65
  elif kind=='Inspect':
   elbow=25+45*strength if s=='R' else 12
   arm_swing=-30*strength if s=='R' else -6*strength
  elif kind=='Reach':
   elbow=10+15*strength;arm_swing=-55*strength if s=='R' else 0
  elif kind=='Talk':
   elbow=10+35*strength if s=='R' else 8
   arm_swing=-18*strength if s=='R' else 0
  setr('UpperArm.'+s,(X,arm_swing),(Y,sign*73))
  # Rotating about rest -Z gives forward flex after arm is lowered.
  setr('LowerArm.'+s,(Z,-sign*elbow))
  setr('UpperLeg.'+s,(X,leg_swing))
  setr('LowerLeg.'+s,(X,knee))
  setr('Foot.'+s,(X,-knee*.45-leg_swing*.2))
 if kind=='Inspect':
  setr('Chest',(X,8*strength));setr('Head',(X,12*strength),(Z,-5*strength))
 elif kind=='Talk':setr('Head',(X,3*sin(phase)),(Z,5*sin(phase*.5)))
 elif kind in ('Walk','Run'):
  setr('Chest',(Z,3*sin(phase)),(X,3 if kind=='Run' else 0))
 elif kind=='Idle':
  setr('Chest',(X,1.3*sin(phase)));setr('Head',(Z,2*sin(phase)))
 for b in rig.pose.bones:
  if b.name=='Root':continue
  b.keyframe_insert('rotation_quaternion',frame=frame,group=b.name)
  b.keyframe_insert('location',frame=frame,group=b.name)
# Build reusable clips (in-place; controller remains authority on movement).
scene=bpy.context.scene;scene.render.fps=30
rig.animation_data_create()
clips=[('Idle',91),('Walk',31),('Run',25),('Inspect',61),('Reach',46),('Talk',91)]
actions={}
for name,end in clips:
 action=bpy.data.actions.new('TLW_'+name);action.use_fake_user=True;rig.animation_data.action=action
 for fr in range(1,end+1, 3 if name in ('Idle','Talk','Inspect','Reach') else 2):
  t=(fr-1)/(end-1);phase=2*pi*t
  strength=sin(pi*t) if name in ('Inspect','Reach','Talk') else 1
  framepose(fr,name,phase,strength)
 if (end-1)%(3 if name in ('Idle','Talk','Inspect','Reach') else 2):framepose(end,name,2*pi,0 if name in ('Inspect','Reach','Talk') else 1)
 actions[name]=action
 for fc in action.fcurves:
  for kp in fc.keyframe_points:kp.interpolation='LINEAR'
# Save in idle rest preview, original rig T-pose accessible by disabling action.
rig.animation_data.action=actions['Idle'];scene.frame_start=1;scene.frame_end=91;scene.frame_set(1)
# GLB images have blank paths. Give each embedded image a unique filename before
# FBX export, otherwise Blender can accidentally embed the same image for both face and coat.
texture_dir=out/'V4_Textures';texture_dir.mkdir(exist_ok=True)
for im in bpy.data.images:
 if im.packed_file:
  target=texture_dir/(im.name.replace('|','_')+'.png')
  target.write_bytes(bytes(im.packed_file.data))
  im.filepath=str(target)
# Export FBX from actual T rest skeleton, all clip actions and embedded textures.
bpy.ops.object.select_all(action='DESELECT')
for o in meshes+[rig]:o.select_set(True)
bpy.context.view_layer.objects.active=rig
bpy.ops.export_scene.fbx(filepath=str(out/'Detective_V4_Rigged.fbx'),use_selection=True,
 object_types={'ARMATURE','MESH'},axis_forward='-Z',axis_up='Y',apply_unit_scale=True,
 add_leaf_bones=False,primary_bone_axis='Y',secondary_bone_axis='X',armature_nodetype='NULL',
 bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,
 bake_anim_force_startend_keying=True,bake_anim_simplify_factor=0.0,
 path_mode='COPY',embed_textures=True)
# Save Blender source with packed data for local review.
bpy.ops.file.pack_all()
bpy.ops.wm.save_as_mainfile(filepath=str(out/'Detective_V4_Rigged.blend'))
report={'source':src.name,'source_triangles':source_tris,'rigged_triangles':sum(len(o.data.polygons) for o in meshes),
 'bones':len(arm.bones),'deform_bones':len(names),'height_m':1.69,'clips':{k:[float(a.frame_range[0]),float(a.frame_range[1])] for k,a in actions.items()},
 'limitations':['Approximate procedural skinning, not manual weight painting.','No independently articulated fingers or facial rig.','Long coat is skinned to pelvis and legs, no cloth simulation.','Original test animations, not imported Asset Store clips.','Unity Avatar validation and gameplay testing required.']}
(out/'rig_report.json').write_text(json.dumps(report,indent=2),encoding='utf8')
print('REPORT',json.dumps(report),flush=True)
# CPU render only; no reliance on unavailable GPU.
if os.environ.get('TLW_RENDER_PREVIEW')=='1':
 scene.render.engine='CYCLES';scene.cycles.samples=16;scene.cycles.use_denoising=False
 scene.render.resolution_x=800;scene.render.resolution_y=800;scene.render.resolution_percentage=100
 scene.world.color=(.22,.22,.22)
 def aim(o,target):o.rotation_euler=(Vector(target)-o.location).to_track_quat('-Z','Y').to_euler()
 bpy.ops.object.camera_add(location=(2,-5,1.1));cam=bpy.context.object;scene.camera=cam;cam.data.type='ORTHO';cam.data.ortho_scale=1.95
 for pos,power,size in [((-3,-4,4),650,4),((3,-2,2.5),450,3),((0,3,3.5),720,3)]:
  bpy.ops.object.light_add(type='AREA',location=pos);l=bpy.context.object;l.data.energy=power;l.data.shape='DISK';l.data.size=size;aim(l,(0,0,.9))
 for name,fr,pos in [('Idle',1,(0,-5,.9)),('Walk',9,(2,-5,1.0)),('Inspect',31,(2,-5,1.0))]:
  rig.animation_data.action=actions[name];scene.frame_set(fr);cam.location=pos;aim(cam,(0,0,.85));scene.render.filepath=str(out/('V4_'+name+'.png'));bpy.ops.render.render(write_still=True)
