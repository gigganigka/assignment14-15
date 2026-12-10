using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
public sealed class JuiceSystem : MonoBehaviour
{
    public static JuiceSystem Instance { get; private set; }
    static JuiceTuning tuning;
    public static JuiceTuning Tuning => tuning != null ? tuning : (tuning=Resources.Load<JuiceTuning>("Juice/JuiceTuning"));
    public static bool EffectsOn { get; private set; } = true;
    ParticleSystem[] voices;
    Volume volume;
    string previousScene;
    int previousLevel;
    JuiceCameraShake shake;
    readonly System.Random random=new System.Random(13003); // does not alter AI/audio RNG
    public int LiveParticles
    { get { int n=0;if(voices!=null)foreach(ParticleSystem p in voices)n+=p.particleCount;return n; } }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { Instance=null;tuning=null;EffectsOn=true; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Ensure()
    { if(Instance==null) new GameObject("JuiceSystem").AddComponent<JuiceSystem>(); }
    void Awake()
    {
        if(Instance!=null && Instance!=this) { Destroy(gameObject); return; }
        Instance=this;DontDestroyOnLoad(gameObject);
        if(Tuning==null) { Debug.LogError("Missing Resources/Juice/JuiceTuning");enabled=false;return; }
        voices=new ParticleSystem[Mathf.Clamp(Tuning.burstVoices,1,12)];
        for(int i=0;i<voices.Length;i++) voices[i]=CreateBurst(i);
        var go=new GameObject("Juice global volume");go.transform.SetParent(transform);
        volume=go.AddComponent<Volume>();volume.isGlobal=true;volume.priority=100;
        volume.sharedProfile=Tuning.postProfile;
        SceneManager.sceneLoaded+=SceneLoaded;
    }
    ParticleSystem CreateBurst(int index)
    {
        var go=new GameObject("Burst voice "+index);go.transform.SetParent(transform);
        ParticleSystem ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=ps.main;main.playOnAwake=false;main.loop=false;main.duration=.5f;
        main.maxParticles=32;main.simulationSpace=ParticleSystemSimulationSpace.World;
        main.useUnscaledTime=false;main.gravityModifier=.25f;main.stopAction=ParticleSystemStopAction.None;
        var emission=ps.emission;emission.enabled=false;
        var shape=ps.shape;shape.enabled=false;
        var size=ps.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1f,AnimationCurve.Linear(0,1,1,0));
        var color=ps.colorOverLifetime;color.enabled=true;
        Gradient gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(0,1)});
        color.color=gradient;
        var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=Tuning.particleMaterial;
        renderer.sortingLayerID=0;renderer.sortingOrder=15;renderer.maxParticleSize=.04f;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;
        return ps;
    }
    void SceneLoaded(Scene scene,LoadSceneMode mode)
    {
        if(mode!=LoadSceneMode.Single) return;
        JuiceClock.ResetScene();
        if(voices!=null)foreach(ParticleSystem ps in voices)ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        ConfigureCamera();
        if(volume!=null) volume.enabled=EffectsOn && scene.name!=SceneNames.MainMenu;
        PlayerController player=Object.FindFirstObjectByType<PlayerController>();
        if(player!=null) JuiceFlash.Ensure(player.GetComponent<SpriteRenderer>());
        int level=SaveService.Data.currentLevel;
        bool nextLevel=(scene.name==SceneNames.Campaign && previousScene==SceneNames.Campaign && level!=previousLevel) ||
            (scene.name==SceneNames.Level2 && previousScene==SceneNames.Level1) ||
            (scene.name==SceneNames.Boss && previousScene==SceneNames.Level2);
        if(nextLevel && player!=null) Emit(JuiceEvent.LevelClear,player.transform.position);
        previousScene=scene.name;previousLevel=level;
        if(scene.name==SceneNames.Win) WinBurst();
    }
    public void ConfigureCamera()
    {
        Camera camera=Camera.main;if(camera==null)return;
        var data=camera.GetUniversalAdditionalCameraData();data.renderPostProcessing=true;data.volumeLayerMask=1;
        camera.allowHDR=true;
        shake=camera.GetComponent<JuiceCameraShake>();if(shake==null)shake=camera.gameObject.AddComponent<JuiceCameraShake>();
    }
    public static void SetEffects(bool on)
    {
        Ensure();EffectsOn=on;
        if(Instance.volume!=null)Instance.volume.enabled=on && SceneManager.GetActiveScene().name!=SceneNames.MainMenu;
        if(!on)
        {
            if(Instance.voices!=null)foreach(ParticleSystem ps in Instance.voices)ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            JuiceFlash.ClearAll();if(Instance.shake!=null)Instance.shake.Cancel();JuiceClock.CancelHitStop();
        }
    }
    public static void Emit(JuiceEvent id,Vector3 point,bool realtime=false)
    { Ensure();if(EffectsOn)Instance.Burst(id,point,realtime); }
    void Burst(JuiceEvent id,Vector3 point,bool realtime)
    {
        JuiceBurst spec=Tuning.Find(id);if(spec==null||voices==null)return;
        ParticleSystem selected=null;
        foreach(ParticleSystem ps in voices)if(!ps.IsAlive(true)){selected=ps;break;}
        // Drop cosmetic bursts when saturated; never allocate an unbounded object.
        if(selected==null)return;
        var main=selected.main;main.startLifetime=spec.lifetime;main.startSize=spec.size;
        main.startColor=spec.color;main.useUnscaledTime=realtime;selected.Play();
        int count=Mathf.Clamp(spec.count,1,32);
        for(int i=0;i<count;i++)
        {
            float angle=(float)(random.NextDouble()*Mathf.PI*2);
            float speed=spec.speed*(.4f+(float)random.NextDouble()*.6f);
            var particle=new ParticleSystem.EmitParams();particle.position=point;
            particle.velocity=new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0)*speed;
            selected.Emit(particle,1);
        }
    }
    public static void Impact(SpriteRenderer renderer,bool fatal,bool strong)
    {
        if(renderer==null)return;Emit(fatal?JuiceEvent.Death:JuiceEvent.Hit,renderer.bounds.center,fatal && renderer.GetComponent<Health>()!=null);
        JuiceFlash.Ensure(renderer);
        if(EffectsOn)renderer.GetComponent<JuiceFlash>().Flash();
        if(strong && EffectsOn)
        {
            Ensure();if(Instance.shake!=null)Instance.shake.Shake(Tuning.shakeSeconds,Tuning.shakeStrength);
            JuiceClock.Freeze(Tuning.hitStopSeconds);
        }
    }
    void WinBurst()
    {
        Camera camera=Camera.main;if(camera==null)return;
        Vector3 point=camera.ViewportToWorldPoint(new Vector3(.5f,.88f,10f));point.z=0;
        Emit(JuiceEvent.Win,point);
    }
    void OnDestroy() { if(Instance==this){SceneManager.sceneLoaded-=SceneLoaded;Instance=null;} }
}
