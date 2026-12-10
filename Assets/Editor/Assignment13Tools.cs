using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
public static class Assignment13Tools
{
    const string GraphPath="Assets/Resources/Juice/HitFlash.shadergraph";
    [InitializeOnLoadMethod]
    static void OnImport() { EditorApplication.delayCall+=BindImportedShader; }
    // Bind the importer-produced Shader object, avoiding assumptions about its local file ID.
    static void BindImportedShader()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)return;
        Shader shader=AssetDatabase.LoadAssetAtPath<Shader>(GraphPath);
        Material material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Juice/HitFlash.mat");
        if(shader!=null && material!=null && material.shader!=shader)
        { material.shader=shader;material.SetFloat("_FlashAmount",0);EditorUtility.SetDirty(material);AssetDatabase.SaveAssets(); }
    }
    static void Check(bool ok,string label)
    { if(!ok)throw new InvalidOperationException("Assignment 13: "+label);Debug.Log("PASS "+label); }
    [MenuItem("Tools/Assignment 13/1. Check Juice Assets and Time Safety")]
    public static void CheckAll()
    {
        BindImportedShader();JuiceTuning t=JuiceSystem.Tuning;
        Check(t!=null,"Juice tuning asset");
        Check(t.flashMaterial!=null && t.particleMaterial!=null && t.postProfile!=null,"Material and Volume references");
        Shader graph=AssetDatabase.LoadAssetAtPath<Shader>(GraphPath);
        Check(graph!=null && !ShaderUtil.ShaderHasError(graph),"Shader Graph imported without shader errors");
        Check(t.flashMaterial.shader==graph && t.flashMaterial.HasProperty("_FlashAmount"),"Live material uses actual graph and exposes flash amount");
        Check(!ShaderUtil.ShaderHasError(t.particleMaterial.shader),"Particle shader compiles");
        Check(t.bursts.Select(b=>b.id).Distinct().Count()==Enum.GetValues(typeof(JuiceEvent)).Length,"Eight distinct particle event recipes");
        Check(t.burstVoices<=8 && t.bursts.All(b=>b.count<=32 && b.lifetime<=.5f),"Bounded short particle bursts");
        Check(t.postProfile.TryGet(out Bloom bloom) && bloom.active && bloom.intensity.value>0 && !bloom.highQualityFiltering.value && bloom.downscale.value==BloomDownscaleMode.Quarter,"Active mobile bloom with quarter resolution and HQ off");
        Check(t.postProfile.TryGet(out ColorAdjustments color) && color.active && color.contrast.value>0,"Active color adjustment");
        Check(t.postProfile.TryGet(out Vignette vignette) && vignette.active && vignette.intensity.value<=.2f,"Subtle vignette");
        Check(t.hitStopSeconds>0 && t.hitStopSeconds<=.06f && t.shakeStrength<=.12f,"Short hit stop and small shake");
        CheckTimeState();
        Debug.Log("Source checks complete. Record actual iPhone FPS and a Profiler connection; Editor results are not phone proof.");
    }
    static void CheckTimeState()
    {
        HitStopState state=new HitStopState();
        state.Freeze(10,.05f);Check(state.Scale==0 && state.Frozen,"Impact freezes");
        state.Tick(10.02);Check(state.Frozen,"Freeze lasts through early real-time tick");
        state.Freeze(10.04,10);state.Tick(10.06);Check(state.Scale==1,"Repeated hits cannot extend freeze indefinitely");
        state.Freeze(20,.05f);state.SetManualPause(true);state.Tick(21);Check(state.Scale==0 && !state.Frozen,"Pause during hit stop stays paused after deadline");
        state.SetManualPause(false);Check(state.Scale==1,"Explicit resume restores time");
        state.SetSuspended(true);state.Freeze(30,.05f);Check(state.Scale==0 && !state.Frozen,"Background suspension blocks freeze requests");
        state.SetSuspended(false);Check(state.Scale==1,"Returning without manual pause restores time");
        state.SetManualPause(true);state.SetSuspended(true);state.SetSuspended(false);Check(state.Scale==0,"Focus return cannot unpause manual pause");
        state.SetManualPause(false);state.Freeze(40,.05f);state.Cancel();Check(state.Scale==1,"Scene/disable/FX-off cancellation releases owned freeze");
        state.Freeze(50,float.NaN);state.Freeze(50,float.PositiveInfinity);Check(state.Scale==1,"Invalid durations do not freeze");
        state.Freeze(60,2);state.Tick(60.061);Check(state.Scale==1,"Long duration clamped to 60 ms");
    }
    [MenuItem("Tools/Assignment 13/2. Open Hit Flash Graph")]
    static void OpenGraph() { AssetDatabase.OpenAsset(AssetDatabase.LoadMainAssetAtPath(GraphPath)); }
    [MenuItem("Tools/Assignment 13/3. Open Juice Volume")]
    static void OpenVolume() { Selection.activeObject=JuiceSystem.Tuning.postProfile;EditorGUIUtility.PingObject(Selection.activeObject); }
    [MenuItem("Tools/Assignment 13/4. Audit Live Juice")]
    static void Audit()
    {
        Check(Application.isPlaying,"Enter Play Mode first");
        Check(JuiceSystem.Instance!=null && JuiceClock.Instance!=null,"Persistent effect and clock services");
        Check(UnityEngine.Object.FindObjectsByType<JuiceSystem>(FindObjectsSortMode.None).Length==1,"One effect service");
        Check(JuiceSystem.Instance.LiveParticles<=256,"Bounded live particle count");
        Camera camera=Camera.main;Check(camera!=null && camera.GetUniversalAdditionalCameraData().renderPostProcessing,"Camera actually renders post processing");
        PlayerController player=UnityEngine.Object.FindFirstObjectByType<PlayerController>();
        if(player!=null)Check(player.GetComponent<SpriteRenderer>().sharedMaterial==JuiceSystem.Tuning.flashMaterial,"Player is rendered with the graph material");
        Debug.Log("FX="+JuiceSystem.EffectsOn+", particles="+JuiceSystem.Instance.LiveParticles+", timeScale="+Time.timeScale+". FPS overlay reports measured rendering rate, not a device guarantee.");
    }
    [MenuItem("Tools/Assignment 13/5. Build Development Web for iPhone Profiling")]
    static void BuildProfileWeb()
    {
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.WebGL)
            throw new InvalidOperationException("Switch to Web in File > Build Profiles and wait for import first.");
        MobileProjectSetup.Configure();CheckAll();
        PlayerSettings.WebGL.template="PROJECT:Coinbound";
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback=false;
        Directory.CreateDirectory("Builds/Web");
        EditorApplication.ExecuteMenuItem("Window/Analysis/Profiler");
        BuildReport report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
            locationPathName="Builds/Web",target=BuildTarget.WebGL,
            options=BuildOptions.Development|BuildOptions.ConnectWithProfiler
        });
        if(report.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Development Web build failed; see first Console error.");
        Debug.Log("Development Web ready. Use py Tools/serve_web.py; open the LAN URL on iPhone, with Editor/Profiler running. Confirm the connected target is the phone browser. Do not label Editor captures as phone evidence.");
    }
}
