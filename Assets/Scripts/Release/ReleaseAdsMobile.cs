#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
public sealed partial class ReleaseAds
{
#if UNITY_ANDROID
    const string BannerId = "ca-app-pub-3940256099942544/6300978111";
    const string InterstitialId = "ca-app-pub-3940256099942544/1033173712";
    const string RewardedId = "ca-app-pub-3940256099942544/5224354917";
#else
    const string BannerId = "ca-app-pub-3940256099942544/2934735716";
    const string InterstitialId = "ca-app-pub-3940256099942544/4411468910";
    const string RewardedId = "ca-app-pub-3940256099942544/1712485313";
#endif
    BannerView banner;
    RewardedAd rewarded;
    InterstitialAd interstitial;
    bool initializing;
    void StartConsent()
    {
        Status = "CHECKING PRIVACY";
        ConsentInformation.Update(new ConsentRequestParameters(), error => Post(() =>
        {
            if (error != null) { Status = "PRIVACY UNAVAILABLE"; TryInitialize(); return; }
            ConsentForm.LoadAndShowConsentFormIfRequired(formError => Post(TryInitialize));
        }));
    }
    void TryInitialize()
    {
        if (initializing || Ready || !ConsentInformation.CanRequestAds()) return;
        initializing = true;
        MobileAds.Initialize(status => Post(() =>
        {
            Ready = true; Status = "ADMOB TEST ADS";
            LoadRewarded(); LoadInterstitial(); UpdateBanner();
        }));
    }
    void LoadRewarded()
    {
        if (!Ready || rewarded != null) return;
        RewardedAd.Load(RewardedId, new AdRequest(), (ad, error) => Post(() =>
        {
            if (error != null || ad == null) { Status = "AD UNAVAILABLE"; StartCoroutine(RetryRewarded()); return; }
            rewarded = ad; Status = "ADMOB TEST ADS";
        }));
    }
    void LoadInterstitial()
    {
        if (!Ready || interstitial != null) return;
        InterstitialAd.Load(InterstitialId, new AdRequest(), (ad, error) => Post(() =>
        {
            if (error != null || ad == null) { StartCoroutine(RetryInterstitial()); return; }
            interstitial = ad;
        }));
    }
    System.Collections.IEnumerator RetryRewarded() { yield return new WaitForSecondsRealtime(20f); LoadRewarded(); }
    System.Collections.IEnumerator RetryInterstitial() { yield return new WaitForSecondsRealtime(20f); LoadInterstitial(); }
}
#endif
