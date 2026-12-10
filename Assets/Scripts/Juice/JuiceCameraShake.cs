using UnityEngine;
// Remove the previous offset in Update; add the next AFTER CameraFollow.LateUpdate.
[DefaultExecutionOrder(10000)]
public sealed class JuiceCameraShake : MonoBehaviour
{
    Vector3 applied;
    float remaining, duration, strength, phase;
    void Update() { RemoveOffset(); }
    void RemoveOffset() { transform.position-=applied; applied=Vector3.zero; }
    public void Shake(float seconds,float amount)
    {
        if(!JuiceSystem.EffectsOn || seconds<=0) return;
        duration=Mathf.Max(remaining,seconds);remaining=duration;strength=Mathf.Min(.12f,Mathf.Max(strength,amount));
    }
    void LateUpdate()
    {
        if(!JuiceSystem.EffectsOn || Time.timeScale<=0f || remaining<=0f) return;
        remaining=Mathf.Max(0f,remaining-Time.deltaTime);phase+=Time.deltaTime*62f;
        float decay=remaining/duration;
        applied=new Vector3(Mathf.Sin(phase),Mathf.Sin(phase*1.37f),0)*strength*decay*decay;
        transform.position+=applied;
        if(remaining==0f) strength=0f;
    }
    public void Cancel() { RemoveOffset();remaining=strength=0f; }
    void OnDisable() { Cancel(); }
}
