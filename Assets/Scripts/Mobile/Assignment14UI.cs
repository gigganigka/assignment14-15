using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed partial class MobileGameUI
{
    Button reviveButton;
    TMP_Text reviveLabel;
    void BuildReleaseProfiler(Transform card)
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        Button toggle = DataButton(card, "POOL: ON", new Vector2(0,-405), new Vector2(620,80), Cream,
            () => ProjectilePool.EnabledForComparison = !ProjectilePool.EnabledForComparison);
        toggle.gameObject.AddComponent<ReleasePoolLabel>();
#endif
    }
    void BuildReleaseSettings(Transform card)
    {
        foreach (Transform child in card)
        {
            RectTransform r = child as RectTransform;
            if (r != null)
            {
                Vector2 p = r.anchoredPosition;
                if (p.y > 350) p.y = 425;
                else if (p.y > 220) p.y = 300;
                else if (p.y > 100) p.y = 185;
                else if (p.y > -20) p.y = 70;
                else if (p.y > -140) p.y = -45;
                else if (p.y > -300) p.y = -160;
                else p.y = -280;
                r.anchoredPosition = p;
            }
        }
        Place((RectTransform)card, Center, new Vector2(0,20), new Vector2(1240,1020));
        DataButton(card, "Қазақша", new Vector2(-350,-385), new Vector2(300,75), Cream, () => ReleaseLanguage.Select("kk"));
        DataButton(card, "Русский", new Vector2(0,-385), new Vector2(300,75), Cream, () => ReleaseLanguage.Select("ru"));
        DataButton(card, "English", new Vector2(350,-385), new Vector2(300,75), Cream, () => ReleaseLanguage.Select("en"));
        DataButton(card, "PRIVACY POLICY", new Vector2(-275,-455), new Vector2(510,70), Cream, ReleasePrivacy.Open);
        Button privacy = DataButton(card, "PRIVACY OPTIONS", new Vector2(275,-455), new Vector2(510,70), Cream,
            () => { ReleaseAds.Ensure(); ReleaseAds.Instance.PrivacyOptions(); });
        privacy.gameObject.AddComponent<ReleasePrivacyButton>();
    }
    void BuildReleaseReward(Transform card)
    {
        reviveButton = DataButton(card, "+1 LIFE (AD)", new Vector2(0,65), new Vector2(620,140), Mint, () =>
        {
            if (!IsDead || health == null || SaveService.Data.rewardedReviveUsed) return;
            ReleaseAds.Ensure(); ReleaseAds.Instance.ShowReward(ReviveAfterReward);
        });
        reviveLabel = reviveButton.GetComponentInChildren<TMP_Text>(true);
        reviveButton.gameObject.SetActive(false);
    }
    void RefreshReleaseReward()
    {
        if (reviveButton == null) return;
        ReleaseAds.Ensure();
        reviveButton.gameObject.SetActive(IsDead && !SaveService.Data.rewardedReviveUsed);
        reviveButton.interactable = IsDead && ReleaseAds.Instance.RewardReady;
        if (reviveLabel != null) reviveLabel.text = ReleaseAds.Instance.RewardReady ? "+1 LIFE (AD)" : "AD NOT READY";
    }
    void ReviveAfterReward()
    {
        if (!IsDead || health == null || SaveService.Data.rewardedReviveUsed || !health.ReviveOneLife()) return;
        SaveService.Data.rewardedReviveUsed = true;
        IsDead = IsPaused = false; modal.SetActive(false); controls.SetActive(true); ResetControls();
        JuiceClock.Pause(false); SoundPass.Instance.SetPaused(false);
        if (DataLevelController.Instance != null) DataLevelController.Instance.EnsureReviveTime();
        RunFlow.SaveCurrent();
    }
}
