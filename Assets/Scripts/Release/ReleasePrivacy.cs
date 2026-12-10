using UnityEngine;
public static class ReleasePrivacy
{
    public static void Open()
    {
        TextAsset config = Resources.Load<TextAsset>("Release/PrivacyUrl");
        string url = config == null ? "" : config.text.Trim();
        if (url.StartsWith("https://")) Application.OpenURL(url + "#" + ReleaseLanguage.Language);
        else Debug.LogWarning("Set the public privacy URL in Resources/Release/PrivacyUrl.txt.");
    }
}
