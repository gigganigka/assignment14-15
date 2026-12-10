"""Build Coinbound's original Sprite Unlit hit-flash Shader Graph JSON.
No third-party textures/nodes/subgraphs. Unity serialization field layout was
checked against Unity-Technologies/Graphics NodeReference and importer source.
The graph itself is included; running this generator is optional.
"""
from pathlib import Path
import json,uuid
ROOT=Path(__file__).resolve().parents[1];OUT=ROOT/'Assets/Resources/Juice/HitFlash.shadergraph'
def uid(name):return uuid.uuid5(uuid.NAMESPACE_URL,'coinbound/assignment13/'+name).hex
objects=[];nodes=[];edges=[]
def obj(typ,name,**fields):
 o={'m_SGVersion':0,'m_Type':typ,'m_ObjectId':uid(name),**fields};objects.append(o);return o
def ref(o):return {'m_Id':o['m_ObjectId']}
def vec(x=0,y=0,z=0,w=0):return dict(x=x,y=y,z=z,w=w)
def slot(kind,name,number,label,output=False,value=0):
 fields=dict(m_Id=number,m_DisplayName=label,m_SlotType=int(output),m_Hidden=False,m_ShaderOutputName=label,m_StageCapability=3)
 if kind not in ['Texture2DMaterialSlot','SamplerStateMaterialSlot','Texture2DInputMaterialSlot']:
  fields.update(m_Value=value,m_DefaultValue=value,m_Labels=[])
 if kind in ['Texture2DMaterialSlot','SamplerStateMaterialSlot']:fields['m_BareResource']=False
 return obj('UnityEditor.ShaderGraph.'+kind,name,**fields)
def node(typ,name,x,y,slots,**fields):
 n=obj('UnityEditor.ShaderGraph.'+typ,name,m_Group={'m_Id':''},m_Name=name,m_DrawState={'m_Expanded':True,'m_Position':{'serializedVersion':'2','x':x,'y':y,'width':210,'height':180}},m_Slots=[ref(s)for s in slots],synonyms=[],m_Precision=0,m_PreviewExpanded=True,m_DismissedVersion=0,m_PreviewMode=0,m_CustomColors={'m_SerializableColors':[]},**fields)
 nodes.append(n);return n
def edge(a,ai,b,bi):edges.append({'m_OutputSlot':{'m_Node':ref(a),'m_SlotId':ai},'m_InputSlot':{'m_Node':ref(b),'m_SlotId':bi}})
def prop(kind,name,reference,value,**fields):
 return obj('UnityEditor.ShaderGraph.Internal.'+kind,name,m_Guid={'m_GuidSerialized':str(uuid.UUID(uid(name)))},m_Name=name,m_DefaultRefNameVersion=1,m_RefNameGeneratedByDisplayName=reference,m_DefaultReferenceName=reference,m_OverrideReferenceName=reference,m_GeneratePropertyBlock=True,m_UseCustomSlotLabel=False,m_CustomSlotLabel='',m_DismissedVersion=0,m_Precision=0,overrideHLSLDeclaration=False,hlslDeclarationOverride=0,m_Hidden=False,m_Value=value,**fields)
tex=prop('Texture2DShaderProperty','Sprite Texture','_MainTex',{'m_SerializedTexture':'{"texture":{"instanceID":0}}','m_Guid':''},isMainTexture=True,useTilingAndOffset=False,useTexelSize=False,m_Modifiable=True,m_DefaultType=0)
flash=prop('Vector1ShaderProperty','Flash Amount','_FlashAmount',0,m_FloatType=1,m_RangeValues={'x':0,'y':1})
texnode=node('PropertyNode','Sprite texture property',-1000,0,[slot('Texture2DMaterialSlot','texoutput',0,'Out',True)],m_Property=ref(tex))
flashnode=node('PropertyNode','Flash amount property',-400,400,[slot('Vector1MaterialSlot','floatoutput',0,'Out',True)],m_Property=ref(flash))
texin=slot('Texture2DInputMaterialSlot','sampletexinput',1,'Texture');texin.update(m_BareResource=False,m_Texture={'m_SerializedTexture':'{"texture":{"instanceID":0}}','m_Guid':''},m_DefaultType=0)
uv=slot('UVMaterialSlot','sampleuv',2,'UV',value={'x':0,'y':0});uv['m_Channel']=0
sample=node('SampleTexture2DNode','Sample sprite',-750,0,[slot('Vector4MaterialSlot','sampleRGBA',0,'RGBA',True,vec()),texin,uv,slot('SamplerStateMaterialSlot','sampler',3,'Sampler')]+[slot('Vector1MaterialSlot','sample'+c,4+i,c,True)for i,c in enumerate('RGBA')],m_TextureType=0,m_NormalMapSpace=0,m_EnableGlobalMipBias=True,m_MipSamplingMode=0)
vertex=node('VertexColorNode','Sprite tint',-750,300,[slot('Vector4MaterialSlot','vertexcolor',0,'Out',True,vec(1,1,1,1))])
# DynamicValue slots are matrix-shaped in serialization; connections infer vectors.
def dynamic(name,num,label,out=False):
 value={f'e{i}{j}':(1 if i==j else 0)for i in range(4)for j in range(4)}
 return slot('DynamicValueMaterialSlot',name,num,label,out,value)
multiply=node('MultiplyNode','Texture times tint',-450,40,[dynamic('mulA',0,'A'),dynamic('mulB',1,'B'),dynamic('mulOut',2,'Out',True)])
split=node('SplitNode','Preserve opacity',-180,260,[slot('Vector4MaterialSlot','splitinput',0,'In',False,vec())]+[slot('Vector1MaterialSlot','split'+c,1+i,c,True)for i,c in enumerate('RGBA')])
lerp=node('LerpNode','White hit flash',-100,0,[slot('DynamicVectorMaterialSlot','lerpA',0,'A',value=vec()),slot('DynamicVectorMaterialSlot','lerpB',1,'B',value=vec(1,1,1,1)),slot('DynamicVectorMaterialSlot','lerpT',2,'T',value=vec()),slot('DynamicVectorMaterialSlot','lerpOut',3,'Out',True,vec())])
vertexblocks=[];fragmentblocks=[]
for i,(name,kind,value)in enumerate([('Position','PositionMaterialSlot',{'x':0,'y':0,'z':0}),('Normal','NormalMaterialSlot',{'x':0,'y':0,'z':1}),('Tangent','TangentMaterialSlot',{'x':1,'y':0,'z':0})]):
 s=slot(kind,'vertex'+name,0,name,value=value);s['m_Space']=0
 b=node('BlockNode','VertexDescription.'+name,400,-300+i*60,[s],m_SerializedDescriptor='VertexDescription.'+name);vertexblocks.append(b)
base=node('BlockNode','SurfaceDescription.BaseColor',400,0,[slot('ColorRGBMaterialSlot','basecolor',0,'Base Color',value={'x':.5,'y':.5,'z':.5})],m_SerializedDescriptor='SurfaceDescription.BaseColor');fragmentblocks.append(base)
alpha=node('BlockNode','SurfaceDescription.Alpha',400,180,[slot('Vector1MaterialSlot','alpha',0,'Alpha',value=1)],m_SerializedDescriptor='SurfaceDescription.Alpha');fragmentblocks.append(alpha)
for a,ai,b,bi in [(texnode,0,sample,1),(sample,0,multiply,0),(vertex,0,multiply,1),(multiply,2,lerp,0),(multiply,2,split,0),(flashnode,0,lerp,2),(lerp,3,base,0),(split,4,alpha,0)]:edge(a,ai,b,bi)
sub=obj('UnityEditor.Rendering.Universal.ShaderGraph.UniversalSpriteUnlitSubTarget','sprite-target')
target=obj('UnityEditor.Rendering.Universal.ShaderGraph.UniversalTarget','urp-target',m_Datas=[],m_ActiveSubTarget=ref(sub),m_AllowMaterialOverride=False,m_SurfaceType=1,m_ZTestMode=4,m_ZWriteControl=2,m_AlphaMode=0,m_RenderFace=0,m_AlphaClip=False,m_CastShadows=False,m_ReceiveShadows=False,m_DisableTint=True,m_AdditionalMotionVectorMode=0,m_AlembicMotionVectors=False,m_SupportsLODCrossFade=False,m_CustomEditorGUI='',m_SupportVFX=False);target['m_SGVersion']=1
category=obj('UnityEditor.ShaderGraph.CategoryData','blackboard',m_Name='Juice',m_ChildObjectList=[ref(tex),ref(flash)])
root={'m_SGVersion':3,'m_Type':'UnityEditor.ShaderGraph.GraphData','m_ObjectId':uid('graph'),'m_Properties':[ref(tex),ref(flash)],'m_Keywords':[],'m_Dropdowns':[],'m_CategoryData':[ref(category)],'m_Nodes':[ref(n)for n in nodes],'m_GroupDatas':[],'m_StickyNoteDatas':[],'m_Edges':edges,'m_VertexContext':{'m_Position':{'x':400,'y':-300},'m_Blocks':[ref(b)for b in vertexblocks]},'m_FragmentContext':{'m_Position':{'x':400,'y':0},'m_Blocks':[ref(b)for b in fragmentblocks]},'m_PreviewData':{'serializedMesh':{'m_SerializedMesh':'{"mesh":{"instanceID":0}}','m_Guid':''},'preventRotation':False},'m_Path':'Coinbound','m_GraphPrecision':1,'m_PreviewMode':1,'m_OutputNode':{'m_Id':''},'m_SubDatas':[],'m_ActiveTargets':[ref(target)]}
OUT.write_text('\n\n'.join(json.dumps(o,indent=4)for o in [root]+objects)+'\n');print('Generated Sprite Unlit graph:',len(nodes),'nodes;',len(edges),'edges; alpha bypasses flash.')
