using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
#endif

// Editor/Remote simulation is deliberately separate from Google's mobile SDK.
public sealed partial class ReleaseAds : MonoBehaviour
{
    public static ReleaseAds Instance { get; private set; }
    public readonly ReleaseAdPolicy Policy = new ReleaseAdPolicy();
    public bool Fullscreen => Policy.Busy;
    public bool Ready { get; private set; }
    public string Status { get; private set; } = "STARTING ADS";
    Action finished;
    Action reward;
    bool restorePause;
    bool settling;
    readonly Queue<Action> mainThread = new Queue<Action>();
    void Post(Action action) { lock (mainThread) mainThread.Enqueue(action); }
    public static bool IsMenu => SceneManager.GetActiveScene().name == SceneNames.MainMenu || SceneManager.GetActiveScene().name == SceneNames.Win;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { Instance = null; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Ensure() { if (Instance == null) new GameObject("Release Ads").AddComponent<ReleaseAds>(); }
    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this; DontDestroyOnLoad(gameObject); SceneManager.sceneLoaded += SceneLoaded;
    }
    void Start()
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        StartConsent();
#elif UNITY_EDITOR
        Ready = true; Status = "EDITOR AD SIMULATOR"; UpdateBanner();
#else
        Status = "ADS AVAILABLE IN MOBILE BUILD";
#endif
    }
    void Update()
    {
        while (true)
        {
            Action next;
            lock (mainThread) { if (mainThread.Count == 0) break; next = mainThread.Dequeue(); }
            next?.Invoke();
        }
        if (Fullscreen) JuiceClock.Pause(true);
    }
    void SceneLoaded(Scene scene, LoadSceneMode mode) { if (mode == LoadSceneMode.Single) UpdateBanner(); }
    public bool RewardReady
    {
        get
        {
            if (!Ready || Fullscreen) return false;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            return rewarded != null && rewarded.CanShowAd();
#elif UNITY_EDITOR
            return true;
#else
            return false;
#endif
        }
    }
    bool Begin(Action completed, Action giveReward = null)
    {
        if (!Policy.Begin(Time.realtimeSinceStartupAsDouble)) return false;
        restorePause = JuiceClock.Instance != null && JuiceClock.Instance.Blocked;
        finished = completed; reward = giveReward; settling = false;
        RunFlow.SaveCurrent(); JuiceClock.Pause(true);
        SoundPass.Ensure(); SoundPass.Instance.SetPaused(true); return true;
    }
    void Closed()
    {
        if (!Fullscreen || settling) return;
        settling = true;
        StartCoroutine(Settle());
    }
    IEnumerator Settle()
    {
        // Both callbacks are dispatched on Unity's thread; settle after the callback batch.
        yield return null;
        bool earned = Policy.Finish();
        Action bonus = reward, done = finished; reward = finished = null;
        JuiceClock.Pause(restorePause);
        SoundPass.Instance.SetPaused(restorePause);
        if (earned) bonus?.Invoke();
        done?.Invoke();
    }
    public void ShowReward(Action giveReward)
    {
        if (!RewardReady || giveReward == null || !Begin(null, giveReward)) return;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        RewardedAd showing = rewarded; rewarded = null;
        showing.OnAdFullScreenContentClosed += () => Post(() => { showing.Destroy(); Closed(); LoadRewarded(); });
        showing.OnAdFullScreenContentFailed += error => Post(() => { showing.Destroy(); Closed(); LoadRewarded(); });
        showing.Show(value => Post(Policy.EarnReward)); // ONLY the earned-reward callback records credit.
#elif UNITY_EDITOR
        OpenSimulation(true);
#endif
    }
    public void BetweenLevels(Action next)
    {
        if (!Ready || !Policy.CanInterstitial(Time.realtimeSinceStartupAsDouble)) { next?.Invoke(); return; }
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        if (interstitial == null || !interstitial.CanShowAd()) { next?.Invoke(); return; }
        if (!Begin(next)) { next?.Invoke(); return; }
        InterstitialAd showing = interstitial; interstitial = null;
        showing.OnAdFullScreenContentClosed += () => Post(() => { showing.Destroy(); Closed(); LoadInterstitial(); });
        showing.OnAdFullScreenContentFailed += error => Post(() => { showing.Destroy(); Closed(); LoadInterstitial(); });
        showing.Show();
#elif UNITY_EDITOR
        if (Begin(next)) OpenSimulation(false); else next?.Invoke();
#else
        next?.Invoke();
#endif
    }
    public bool PrivacyOptionsRequired
    {
        get
        {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            return ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
#else
            return false;
#endif
        }
    }
    public void PrivacyOptions()
    {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        if (PrivacyOptionsRequired) ConsentForm.ShowPrivacyOptionsForm(error => Post(() => { Status = error == null ? "PRIVACY UPDATED" : "PRIVACY UNAVAILABLE"; }));
#endif
    }
    void UpdateBanner()
    {
#if UNITY_EDITOR
        UpdateSimBanner();
#endif
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        if (banner != null) { banner.Destroy(); banner = null; }
        if (Ready && IsMenu) { banner = new BannerView(BannerId, AdSize.Banner, AdPosition.Bottom); banner.LoadAd(new AdRequest()); }
#endif
    }
    void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= SceneLoaded;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
        banner?.Destroy(); rewarded?.Destroy(); interstitial?.Destroy();
#endif
        Instance = null;
    }
}
