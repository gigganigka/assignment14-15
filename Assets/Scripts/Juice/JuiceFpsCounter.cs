using TMPro;
using UnityEngine;
// Rendered-frame count over actual elapsed time; never a target FPS or estimate.
public sealed class JuiceFpsCounter : MonoBehaviour
{
    public TMP_Text label, toggleLabel;
    float elapsed;int frames;
    void Awake() { Application.targetFrameRate=60; }
    void OnEnable() { elapsed=0;frames=0; }
    void Update()
    {
        frames++;elapsed+=Time.unscaledDeltaTime;if(elapsed<.5f)return;
        float fps=frames/elapsed;
        if(label!=null)
        {
            label.text=Mathf.RoundToInt(fps)+" FPS  |  FX "+(JuiceSystem.EffectsOn?"ON":"OFF");
            label.color=fps>=30?new Color(.58f,1f,.78f):new Color(1f,.7f,.25f);
        }
        if(toggleLabel!=null)toggleLabel.text=JuiceSystem.EffectsOn?"FX: ON":"FX: OFF";
        frames=0;elapsed=0;
    }
}
