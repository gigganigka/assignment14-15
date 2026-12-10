using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class ReleaseOverlay
{
    public static RectTransform Canvas(string name, int order)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        UnityEngine.Object.DontDestroyOnLoad(go);
        Canvas c = go.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order;
        CanvasScaler scale = go.GetComponent<CanvasScaler>(); scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution = new Vector2(1920, 1080); scale.matchWidthOrHeight = 1;
        return (RectTransform)go.transform;
    }
    public static RectTransform Box(Transform parent, Vector2 position, Vector2 size, Color color)
    {
        GameObject go = new GameObject("Panel", typeof(RectTransform), typeof(Image)); go.transform.SetParent(parent, false);
        RectTransform r = (RectTransform)go.transform; r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.anchoredPosition = position; r.sizeDelta = size;
        go.GetComponent<Image>().color = color; return r;
    }
    public static TMP_Text Text(Transform parent, string value, Vector2 position, Vector2 size, int fontSize = 38)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI)); go.transform.SetParent(parent, false);
        RectTransform r = (RectTransform)go.transform; r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.anchoredPosition = position; r.sizeDelta = size;
        TMP_Text t = go.GetComponent<TMP_Text>(); t.font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        t.text = value; t.fontSize = fontSize; t.color = Color.white; t.alignment = TextAlignmentOptions.Center;
        t.enableAutoSizing = true; t.fontSizeMin = 24; t.fontSizeMax = fontSize; t.raycastTarget = false;
        ReleaseLanguage.Bind(t); return t;
    }
    public static Button Button(Transform parent, string value, Vector2 position, Vector2 size, Action action)
    {
        RectTransform r = Box(parent, position, size, new Color(.20f, .74f, .56f));
        Button b = r.gameObject.AddComponent<Button>(); b.targetGraphic = r.GetComponent<Image>();
        b.onClick.AddListener(() => action?.Invoke()); Text(r, value, Vector2.zero, size - new Vector2(24,12)); return b;
    }
}
