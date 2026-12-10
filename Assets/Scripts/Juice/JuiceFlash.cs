using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(SpriteRenderer))]
public sealed class JuiceFlash : MonoBehaviour
{
    static readonly int FlashId=Shader.PropertyToID("_FlashAmount");
    static readonly HashSet<JuiceFlash> active=new HashSet<JuiceFlash>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { active.Clear(); }
    SpriteRenderer visual;
    Health ownerHealth;
    MaterialPropertyBlock block;
    float age=-1f;
    void Awake()
    {
        visual=GetComponent<SpriteRenderer>(); ownerHealth=GetComponent<Health>(); block=new MaterialPropertyBlock();
        JuiceTuning data=JuiceSystem.Tuning;
        if (data != null && data.flashMaterial != null) visual.sharedMaterial=data.flashMaterial;
    }
    void OnEnable() { active.Add(this); }
    void OnDisable() { Clear(); active.Remove(this); }
    public static void Ensure(SpriteRenderer renderer)
    { if (renderer != null && renderer.GetComponent<JuiceFlash>() == null) renderer.gameObject.AddComponent<JuiceFlash>(); }
    public static void ClearAll() { foreach(JuiceFlash flash in active) if(flash!=null) flash.Clear(); }
    public void Flash()
    { if (!JuiceSystem.EffectsOn) return; age=0; Set(1f); }
    void Update()
    {
        if(age<0f) return;
        if(!JuiceSystem.EffectsOn) { Clear(); return; }
        JuiceTuning data=JuiceSystem.Tuning;
        age+=ownerHealth!=null && ownerHealth.CurrentHp<=0 ? Time.unscaledDeltaTime : Time.deltaTime;
        if(age<data.flashHold) return;
        float amount=1f-(age-data.flashHold)/data.flashFade;
        if(amount<=0f) Clear(); else Set(amount);
    }
    void Set(float value)
    { if(visual==null) return; visual.GetPropertyBlock(block);block.SetFloat(FlashId,value);visual.SetPropertyBlock(block); }
    public void Clear() { if(block!=null) Set(0f); age=-1f; }
}
