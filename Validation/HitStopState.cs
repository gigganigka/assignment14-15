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
