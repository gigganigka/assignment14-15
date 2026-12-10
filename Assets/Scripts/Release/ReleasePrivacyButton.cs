using UnityEngine;
using UnityEngine.UI;
public sealed class ReleasePrivacyButton : MonoBehaviour
{
    void Update() { if (ReleaseAds.Instance != null) GetComponent<Button>().interactable = ReleaseAds.Instance.PrivacyOptionsRequired; }
}
