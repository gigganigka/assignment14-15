#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public sealed partial class ReleaseAds
{
    GameObject simulation, simulatedBanner;
    TMP_Text countdown;
    Button finishButton;
    float simulationEnds;
    bool simulationReward;
    void OpenSimulation(bool rewarded)
    {
        simulationReward = rewarded;
        RectTransform canvas = ReleaseOverlay.Canvas("EDITOR ONLY - Ad simulation", 2000);
        simulation = canvas.gameObject;
        RectTransform shade = ReleaseOverlay.Box(canvas, Vector2.zero, new Vector2(6000,3000), new Color(0,0,0,.94f));
        RectTransform card = ReleaseOverlay.Box(canvas, Vector2.zero, new Vector2(1200,850), new Color(.06f,.15f,.18f));
        ReleaseOverlay.Text(card, "EDITOR / UNITY REMOTE SIMULATION", new Vector2(0,330), new Vector2(1120,90), 40);
        ReleaseOverlay.Text(card, rewarded ? "REWARDED TEST FLOW" : "INTERSTITIAL TEST FLOW", new Vector2(0,215), new Vector2(1100,100), 55);
        ReleaseOverlay.Text(card, "This is not a real AdMob impression.", new Vector2(0,100), new Vector2(1100,85), 32);
        countdown = ReleaseOverlay.Text(card, "", new Vector2(0,0), new Vector2(1000,90));
        simulationEnds = Time.realtimeSinceStartup + (rewarded ? 5f : 2f);
        finishButton = ReleaseOverlay.Button(card, rewarded ? "FINISH VIEWING" : "CONTINUE", new Vector2(0,-150), new Vector2(850,120), () =>
        {
            if (Time.realtimeSinceStartup < simulationEnds) return;
            if (simulationReward) Policy.EarnReward();
            Destroy(simulation); simulation = null; Closed();
        });
        ReleaseOverlay.Button(card, "CLOSE EARLY - NO REWARD", new Vector2(0,-310), new Vector2(850,100), () =>
        { Destroy(simulation); simulation = null; Closed(); });
        StartCoroutine(TickSimulation());
    }
    System.Collections.IEnumerator TickSimulation()
    {
        while (simulation != null)
        {
            float left = Mathf.Max(0, simulationEnds - Time.realtimeSinceStartup);
            countdown.text = "SECONDS LEFT: " + Mathf.CeilToInt(left);
            finishButton.interactable = left <= 0;
            yield return null;
        }
    }
    void UpdateSimBanner()
    {
        if (simulatedBanner != null) Destroy(simulatedBanner);
        if (!IsMenu || !Ready) return;
        RectTransform canvas = ReleaseOverlay.Canvas("EDITOR ONLY - Menu banner simulation", 600);
        simulatedBanner = canvas.gameObject;
        RectTransform strip = ReleaseOverlay.Box(canvas, Vector2.zero, new Vector2(1100,65), new Color(.12f,.24f,.27f));
        strip.anchorMin = strip.anchorMax = new Vector2(.5f,0); strip.anchoredPosition = new Vector2(0,35);
        ReleaseOverlay.Text(strip, "TEST BANNER - EDITOR SIMULATION", Vector2.zero, new Vector2(1060,60), 28);
    }
}
#endif
