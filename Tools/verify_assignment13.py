"""Offline graph/data/source integrity checks. NOT Unity compilation or phone FPS."""
from pathlib import Path
import json,re,collections
R=Path(__file__).resolve().parents[1];A=R/'Assets';D=A/'Resources/Juice';checks=[]
def check(ok,msg):
 assert ok,msg
 checks.append(msg)
def read(name):return (R/name).read_text()
def objects(s):
 out=[];i=0;dec=json.JSONDecoder()
 while i<len(s):
  while i<len(s)and s[i].isspace():i+=1
  if i==len(s):break
  o,i=dec.raw_decode(s,i);out.append(o)
 return out
objs=objects((D/'HitFlash.shadergraph').read_text());by={o['m_ObjectId']:o for o in objs};root=objs[0]
check(len(by)==len(objs),'Every graph object has a distinct ID')
check(root['m_Type']=='UnityEditor.ShaderGraph.GraphData','Real Shader Graph data, not a renamed shader')
for o in objs:
 for identifier in re.findall(r'"m_Id":\s*"([a-f0-9]{32})"',json.dumps(o)):
  check(identifier in by,'Graph object reference resolves')
props=[by[x['m_Id']]for x in root['m_Properties']]
check({p['m_OverrideReferenceName']for p in props}=={'_MainTex','_FlashAmount'},'Sprite texture and flash properties exposed')
check(next(p for p in props if p['m_OverrideReferenceName']=='_MainTex')['isMainTexture'],'SpriteRenderer binds MainTex')
node_ids={x['m_Id']for x in root['m_Nodes']}
slots={i:{by[s['m_Id']]['m_Id']:by[s['m_Id']]for s in by[i]['m_Slots']}for i in node_ids}
inputs=set()
for e in root['m_Edges']:
 out,inp=e['m_OutputSlot'],e['m_InputSlot'];oi,ii=out['m_Node']['m_Id'],inp['m_Node']['m_Id'];os,ins=out['m_SlotId'],inp['m_SlotId']
 check(oi in slots and ii in slots and os in slots[oi]and ins in slots[ii],'Graph wire endpoints are real node slots')
 check(slots[oi][os]['m_SlotType']==1 and slots[ii][ins]['m_SlotType']==0,'Wire connects output to input')
 key=(ii,ins);check(key not in inputs,'No duplicate input connections');inputs.add(key)
check(any(o['m_Type'].endswith('.UniversalSpriteUnlitSubTarget')for o in objs),'URP Sprite Unlit target')
check(any(o['m_Type'].endswith('.LerpNode')for o in objs),'White flash uses Lerp')
alpha=next(o for o in objs if o.get('m_Name')=='SurfaceDescription.Alpha')
e=next(e for e in root['m_Edges']if e['m_InputSlot']['m_Node']['m_Id']==alpha['m_ObjectId'])
check(by[e['m_OutputSlot']['m_Node']['m_Id']]['m_Type'].endswith('.SplitNode') and e['m_OutputSlot']['m_SlotId']==4,'Opacity bypasses flash through original RGBA alpha')
# Shared asset references and profile wiring.
guidmeta={}
for p in A.rglob('*.meta'):
 m=re.search(r'^guid: (\w+)',p.read_text(),re.M)
 if m:guidmeta[m[1]]=p
for p in [D/'JuiceTuning.asset',D/'HitFlash.mat',D/'JuiceParticles.mat']:
 for guid in re.findall(r'guid: ([a-f0-9]{32})',p.read_text()):check(guid in guidmeta,p.name+': local reference exists')
profile=(D/'JuiceVolumeProfile.asset').read_text()
check(all('m_Name: '+n+'\n'in profile for n in ['Bloom','ColorAdjustments','Vignette']),'Three real Volume overrides')
check('  downscale:\n    m_OverrideState: 1\n    m_Value: 1'in profile,'Quarter-resolution bloom')
check('  highQualityFiltering:\n    m_OverrideState: 1\n    m_Value: 0'in profile,'HQ bloom off')
check('com.unity.shadergraph'in json.loads(read('Packages/manifest.json'))['dependencies'],'Shader Graph importer package explicit')
for scene in ['campaign','level1','level2','bosslevel','win']:
 s=read('Assets/'+scene+'.unity')
 # Some uploaded scene cameras add URP camera data at runtime instead.
 check('m_RenderPostProcessing: 0'not in s,scene+': no serialized disabled postprocessing')
tuning=(D/'JuiceTuning.asset').read_text();counts=list(map(int,re.findall(r'    count: (\d+)',tuning)));lifetimes=list(map(float,re.findall(r'    lifetime: ([\d.]+)',tuning)))
check(len(counts)==8 and all(1<=x<=32 for x in counts),'Eight bounded event particle counts')
check(all(0<x<=.5 for x in lifetimes),'All bursts fade within half a second')
clock=read('Assets/Scripts/Juice/JuiceClock.cs');manager=read('Assets/Scripts/Juice/JuiceSystem.cs');flash=read('Assets/Scripts/Juice/JuiceFlash.cs');camera=read('Assets/Scripts/Juice/JuiceCameraShake.cs')
writes=[]
for p in (A/'Scripts').rglob('*.cs'):
 if re.search(r'Time\.timeScale\s*=(?!=)',p.read_text()):writes.append(p.name)
check(writes==['JuiceClock.cs'],'One global time writer; no competing pause restoration')
check('Time.realtimeSinceStartupAsDouble'in clock and 'state.Tick'in clock,'Freeze expiry driven by real time')
check('if (HardPaused || Frozen'in clock and 'System.Math.Min(duration,.06f)'in clock,'Pause outranks freeze and duration is capped')
check('void OnDisable() { state.Cancel(); Apply(); }'in clock,'Disable releases only owned freeze')
check('new MaterialPropertyBlock()'in flash and 'visual.SetPropertyBlock(block)'in flash and 'new Material('not in flash,'Per-renderer flash with no material allocation per hit')
check('main.maxParticles=32'in manager and 'if(selected==null)return;'in manager,'Particle capacity bound and safe saturation policy')
check('Time.deltaTime'in camera and 'Time.unscaledDeltaTime'not in camera,'Shake pauses with gameplay')
check('void Update() { RemoveOffset(); }'in camera and '[DefaultExecutionOrder(10000)]'in camera,'Shake offsets do not accumulate into camera follow')
check('readonly System.Random random'in manager,'Cosmetics do not consume gameplay RNG')
for src,event in [('Health.cs','JuiceSystem.Impact'),('Enemies/EnemyBrain2D.cs','JuiceSystem.Impact'),('Data/DataPickup.cs','JuiceSystem.Emit'),('PlayerController.cs','JuiceEvent.Landing'),('Juice/JuiceSystem.cs','Emit(JuiceEvent.Win')]:
 check(event in read('Assets/Scripts/'+src),'Real gameplay hook: '+src)
check('main.useUnscaledTime=realtime'in manager and 'fatal && renderer.GetComponent<Health>()!=null'in manager,'Player-death burst fades during terminal pause')
ui=read('Assets/Scripts/Mobile/Assignment13UI.cs');counter=read('Assets/Scripts/Juice/JuiceFpsCounter.cs')
check('if(Application.isPlaying) JuiceSystem.Ensure();'in ui,'Editor UI baking does not spawn live effect service')
check('RenderMode.ScreenSpaceCamera'in ui and 'background.sortingOrder=-100'in ui,'Win background sorts behind actual particle effects')
check('frames/elapsed'in counter and 'Time.unscaledDeltaTime'in counter,'FPS is measured from real rendered frames')
check('JuiceSystem.SetEffects(!JuiceSystem.EffectsOn)'in ui,'Touch comparison switch exists')
check('JuiceFlash.ClearAll()'in manager and 'JuiceClock.CancelHitStop()'in manager,'FX OFF clears flash/particles/owned freeze together')
check('JuiceClock.Instance.Blocked'in read('Assets/Scripts/PlayerController.cs'),'Held touch input survives cosmetic hit stop')
print('PASS',len(checks),'graph, data and source integration checks')
print('Pending: Unity import/shader compilation, gameplay/time tests, real iPhone 30+ FPS and Profiler/video evidence.')
