using UnityEngine;
// One owner of global time. Manual pause and app suspension outrank hit stop.
[DefaultExecutionOrder(-20000)]
public sealed class JuiceClock : MonoBehaviour
{
    public static JuiceClock Instance { get; private set; }
    readonly HitStopState state = new HitStopState();
    bool appPaused, focusLost;
    public bool Blocked => state.HardPaused;
    public bool Frozen => state.Frozen;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { Instance = null; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Ensure()
    { if (Instance == null) new GameObject("JuiceClock").AddComponent<JuiceClock>(); }
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this; DontDestroyOnLoad(gameObject); Apply();
    }
    public static void Pause(bool pause)
    { Ensure(); Instance.state.SetManualPause(pause); Instance.Apply(); }
    public static void ResetScene()
    { Ensure(); Instance.state.SetManualPause(false); Instance.state.Cancel(); Instance.Apply(); }
    public static void Freeze(float seconds)
    { Ensure(); Instance.state.Freeze(Time.realtimeSinceStartupAsDouble,seconds); Instance.Apply(); }
    public static void CancelHitStop()
    { if (Instance == null) return; Instance.state.Cancel(); Instance.Apply(); }
    void Update() { state.Tick(Time.realtimeSinceStartupAsDouble); Apply(); }
    void Apply() { Time.timeScale = state.Scale; }
    void OnApplicationPause(bool pause) { appPaused=pause; Suspend(); }
    void OnApplicationFocus(bool focus) { focusLost=!focus; Suspend(); }
    void Suspend() { state.SetSuspended(appPaused || focusLost); Apply(); }
    void OnDisable() { state.Cancel(); Apply(); }
    void OnDestroy() { if (Instance == this) { state.Cancel(); Apply(); Instance=null; } }
}
// Pure state machine: tested without altering the real game clock or save.
public sealed class HitStopState
{
    public bool ManualPaused { get; private set; }
    public bool Suspended { get; private set; }
    public bool HardPaused => ManualPaused || Suspended;
    public bool Frozen { get; private set; }
    double until;
    public float Scale => HardPaused || Frozen ? 0f : 1f;
    public void SetManualPause(bool value) { ManualPaused=value; Cancel(); }
    public void SetSuspended(bool value) { Suspended=value; Cancel(); }
    public void Freeze(double now,float duration)
    {
        if (HardPaused || Frozen || duration<=0f || float.IsNaN(duration) || float.IsInfinity(duration)) return;
        Frozen=true; until=now+System.Math.Min(duration,.06f);
    }
    public void Tick(double now) { if (Frozen && now>=until) Cancel(); }
    public void Cancel() { Frozen=false; until=0; }
}
