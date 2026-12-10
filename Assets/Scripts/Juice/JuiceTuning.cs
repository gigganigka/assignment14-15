using UnityEngine;
using UnityEngine.Rendering;
public enum JuiceEvent { Hit, Pickup, Death, Landing, Win, Jump, Heal, LevelClear }
[System.Serializable]
public sealed class JuiceBurst
{
    public JuiceEvent id;
    [Range(1,32)] public int count = 14;
    public Color color = Color.white;
    [Range(.05f,.5f)] public float lifetime = .35f;
    [Range(.02f,.2f)] public float size = .08f;
    [Range(.1f,4f)] public float speed = 1.8f;
}
[CreateAssetMenu(menuName="Coinbound/Juice tuning")]
public sealed class JuiceTuning : ScriptableObject
{
    public Material flashMaterial, particleMaterial;
    public VolumeProfile postProfile;
    [Range(1,12)] public int burstVoices = 8;
    [Range(.01f,.06f)] public float hitStopSeconds = .05f;
    [Range(.01f,.12f)] public float shakeStrength = .065f;
    [Range(.05f,.3f)] public float shakeSeconds = .18f;
    [Range(.02f,.15f)] public float flashHold = .08f;
    [Range(.02f,.15f)] public float flashFade = .05f;
    [Range(.1f,2f)] public float landingMinAirTime = .12f;
    [Range(.1f,3f)] public float landingMinFallSpeed = .8f;
    public JuiceBurst[] bursts;
    public JuiceBurst Find(JuiceEvent id)
    { foreach (JuiceBurst b in bursts) if (b.id == id) return b; return null; }
}
