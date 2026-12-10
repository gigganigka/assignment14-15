using System;

// No Unity dependency: all fullscreen formats share one real-time cooldown.
public sealed class ReleaseAdPolicy
{
    public const double MinimumInterval = 180;
    public double LastFullscreen { get; private set; } = double.NegativeInfinity;
    public bool Busy { get; private set; }
    bool earned, settled;
    public bool CanInterstitial(double now) => !Busy && now - LastFullscreen >= MinimumInterval;
    public bool Begin(double now)
    {
        if (Busy) return false;
        Busy = true; LastFullscreen = now; earned = settled = false; return true;
    }
    public void EarnReward() { if (Busy && !settled) earned = true; }
    public bool Finish()
    {
        if (!Busy || settled) return false;
        settled = true; Busy = false; bool result = earned; earned = false; return result;
    }
}
