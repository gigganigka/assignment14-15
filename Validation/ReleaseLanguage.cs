using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// String data stays in a UTF-8 resource. All generated TMP labels use the same binding.
public sealed class ReleaseLanguage : MonoBehaviour
{
    [Serializable] public sealed class Entry { public string en, ru, kk; }
    [Serializable] public sealed class Pattern { public string expression, ru, kk; }
    [Serializable] public sealed class Table { public Entry[] entries; public Pattern[] patterns; }
    static readonly Dictionary<string, Entry> entries = new Dictionary<string, Entry>();
    static readonly Dictionary<string, string> cache = new Dictionary<string, string>();
    static Pattern[] patterns;
    static Regex[] expressions;
    static TMP_FontAsset font;
    static bool loaded;
    public static string Language { get; private set; } = "ru";
    public static int Revision { get; private set; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Clear() { loaded = false; entries.Clear(); cache.Clear(); font = null; Revision = 0; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Install()
    {
        EnsureData();
        GameObject go = new GameObject("Release languages kk ru en"); DontDestroyOnLoad(go); go.AddComponent<ReleaseLanguage>();
    }
    void OnEnable() { SceneManager.sceneLoaded += Loaded; }
    void OnDisable() { SceneManager.sceneLoaded -= Loaded; }
    void Loaded(Scene scene, LoadSceneMode mode) { StartCoroutine(BindScene()); }
    IEnumerator BindScene()
    {
        yield return null;
        foreach (TMP_Text label in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)) Bind(label);
    }
    static void EnsureData()
    {
        if (loaded) return;
        TextAsset resource = Resources.Load<TextAsset>("Release/UIStrings");
        if (resource == null) throw new InvalidOperationException("Missing Release/UIStrings.json");
        Table table = JsonUtility.FromJson<Table>(resource.text);
        foreach (Entry e in table.entries) entries[e.en] = e;
        patterns = table.patterns; expressions = new Regex[patterns.Length];
        for (int i = 0; i < patterns.Length; i++) expressions[i] = new Regex(patterns[i].expression);
        Language = PlayerPrefs.GetString("coinbound.language", "ru");
        if (Language != "kk" && Language != "en") Language = "ru";
        loaded = true;
    }
    public static void Select(string language)
    {
        if (language != "kk" && language != "ru" && language != "en") return;
        EnsureData(); Language = language; Revision++; cache.Clear();
        PlayerPrefs.SetString("coinbound.language", language); PlayerPrefs.Save();
    }
    public static string Translate(string source)
    {
        EnsureData();
        if (string.IsNullOrEmpty(source) || Language == "en") return source;
        if (cache.TryGetValue(source, out string result)) return result;
        if (entries.TryGetValue(source, out Entry e) || entries.TryGetValue(Regex.Replace(source, "[ \\t]+", " "), out e)) result = Language == "kk" ? e.kk : e.ru;
        else
        {
            result = source;
            for (int i = 0; i < expressions.Length; i++)
            {
                Match m = expressions[i].Match(source); if (!m.Success) continue;
                object[] args = new object[m.Groups.Count - 1];
                for (int j = 1; j < m.Groups.Count; j++) args[j - 1] = Translate(m.Groups[j].Value);
                result = string.Format(Language == "kk" ? patterns[i].kk : patterns[i].ru, args); break;
            }
        }
        foreach (string token in new[] { "MINT MEADOW", "CRYSTAL CROSSING", "EMBER KEEP", "[CLEAR]", "MUTED" })
            if (entries.TryGetValue(token, out Entry word)) result = result.Replace(token, Language == "kk" ? word.kk : word.ru);
        if (cache.Count > 1024) cache.Clear(); cache[source] = result; return result;
    }
    public static void Bind(TMP_Text label)
    {
        if (label == null) return;
        EnsureData();
        if (font == null)
        {
            Font source = Resources.Load<Font>("Release/CoinboundUI");
            if (source != null) { font = TMP_FontAsset.CreateFontAsset(source); font.name = "Coinbound Kazakh Cyrillic Latin"; font.isMultiAtlasTexturesEnabled = true; }
        }
        if (font != null) label.font = font;
        if (label.GetComponent<ReleaseLocalizedLabel>() == null) label.gameObject.AddComponent<ReleaseLocalizedLabel>();
    }
}
