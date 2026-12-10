"""Reproducible metadata/material/tuning assets; preserves existing GUIDs.
Run after generate_juice_graph.py. No Unity Library/PackageCache modification.
"""
from pathlib import Path
import uuid,re
ROOT=Path(__file__).resolve().parents[1];A=ROOT/'Assets';D=A/'Resources/Juice'
def meta(p):
 m=Path(str(p)+'.meta')
 if m.exists():return re.search(r'^guid: (\w+)',m.read_text(),re.M)[1]
 guid=uuid.uuid5(uuid.NAMESPACE_URL,'coinbound/assets/'+str(p.relative_to(ROOT))).hex;s=f'fileFormatVersion: 2\nguid: {guid}\n'
 if p.is_dir():s+='folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n'
 elif p.suffix=='.cs':s+='MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n'
 elif p.suffix in ['.shader','.shadergraph']:
  s+=('ShaderImporter' if p.suffix=='.shader' else 'ScriptedImporter')+':\n  externalObjects: {}\n'
  if p.suffix=='.shadergraph':s+='  serializedVersion: 2\n  script: {fileID: 11500000, guid: 625f186215c104763be7675aa2d941aa, type: 3}\n'
 else:s+='NativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: '+('2100000' if p.suffix=='.mat' else '11400000')+'\n'
 m.write_text(s+'  userData: \n  assetBundleName: \n  assetBundleVariant: \n');return guid
for p in sorted(A.rglob('*')):
 if p.suffix!='.meta':meta(p)
base='  m_ObjectHideFlags: 0\n  m_CorrespondingSourceObject: {fileID: 0}\n  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n'
for name,shader,fileid in [('HitFlash','HitFlash.shadergraph',-6465566751694194690),('JuiceParticles','JuiceParticles.shader',4800000)]:
 s='%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!21 &2100000\nMaterial:\n  serializedVersion: 8\n'+base
 s+=f'  m_Name: {name}\n  m_Shader: {{fileID: {fileid}, guid: {meta(D/shader)}, type: 3}}\n  m_ValidKeywords: []\n  m_InvalidKeywords: []\n  m_LightmapFlags: 4\n  m_EnableInstancingVariants: 0\n  m_DoubleSidedGI: 0\n  m_CustomRenderQueue: -1\n  stringTagMap: {{}}\n  disabledShaderPasses: []\n  m_LockedProperties: \n  m_SavedProperties:\n    serializedVersion: 3\n    m_TexEnvs:\n    - _MainTex:\n        m_Texture: {{fileID: 0}}\n        m_Scale: {{x: 1, y: 1}}\n        m_Offset: {{x: 0, y: 0}}\n    m_Ints: []\n    m_Floats:\n    - _FlashAmount: 0\n    m_Colors:\n    - _Tint: {{r: 1.7, g: 1.7, b: 1.7, a: 1}}\n    - _Color: {{r: 1, g: 1, b: 1, a: 1}}\n  m_BuildTextureStacks: []\n'
 (D/(name+'.mat')).write_text(s);meta(D/(name+'.mat'))
s='%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!114 &11400000\nMonoBehaviour:\n'+base
s+=f'  m_GameObject: {{fileID: 0}}\n  m_Enabled: 1\n  m_EditorHideFlags: 0\n  m_Script: {{fileID: 11500000, guid: {meta(A/"Scripts/Juice/JuiceTuning.cs")}, type: 3}}\n  m_Name: JuiceTuning\n  m_EditorClassIdentifier: Assembly-CSharp::JuiceTuning\n'
for field,name,fid in [('flashMaterial','HitFlash.mat',2100000),('particleMaterial','JuiceParticles.mat',2100000),('postProfile','JuiceVolumeProfile.asset',11400000)]:s+=f'  {field}: {{fileID: {fid}, guid: {meta(D/name)}, type: 2}}\n'
s+='  burstVoices: 8\n  hitStopSeconds: 0.05\n  shakeStrength: 0.065\n  shakeSeconds: 0.18\n  flashHold: 0.08\n  flashFade: 0.05\n  landingMinAirTime: 0.12\n  landingMinFallSpeed: 0.8\n  bursts:\n'
settings=[(14,(1,.72,.28),.28,.065,2.2),(10,(1,.82,.25),.32,.065,1.3),(24,(1,.43,.25),.4,.085,2.7),(8,(.78,.85,.74),.22,.07,.9),(28,(.4,1,.78),.45,.085,2.2),(6,(.78,.85,.74),.2,.055,.8),(12,(.3,1,.64),.32,.07,1.4),(20,(.4,1,.78),.35,.075,1.8)]
for i,(count,(red,green,blue),life,size,speed)in enumerate(settings):s+=f'  - id: {i}\n    count: {count}\n    color: {{r: {red}, g: {green}, b: {blue}, a: 1}}\n    lifetime: {life}\n    size: {size}\n    speed: {speed}\n'
(D/'JuiceTuning.asset').write_text(s);meta(D/'JuiceTuning.asset')
print('Shared materials and 8 event recipes ready; bounded particle budget: 8 x 32 = 256.')
