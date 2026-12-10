using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class ReleaseSprintTools
{
    static readonly string[] Scenes = { "mainmenu", "campaign", "enemy_lab", "level1", "level2", "bosslevel", "win" };
    static ReleaseSprintTools() { EditorApplication.delayCall += SetIcon; }
    static void SetIcon()
    {
        Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/ReleaseArt/Icon512.png");
        if (icon != null) PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, new[] { icon });
    }
    [MenuItem("Tools/Release Sprint/1. Open Main Menu for Remote")]
    public static void OpenMenu()
    {
        if (EditorApplication.isPlaying) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene("Assets/mainmenu.unity");
        EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/mainmenu.unity");
        Debug.Log("Connect iPhone + Unity Remote. Editor Settings > Unity Remote > Device: Any iOS Device. Press Play. Ads in this mode are labelled simulations; audio plays on the PC.");
    }
    [MenuItem("Tools/Release Sprint/2. Run Release Checks")]
    public static void Verify()
    {
        Require(GameCatalog.Current.levels.Length == 3, "Campaign has three data levels");
        Require(Resources.Load<TextAsset>("Release/UIStrings") != null, "Translation table exists");
        Font source = Resources.Load<Font>("Release/CoinboundUI"); Require(source != null, "Source font exists");
        TMP_FontAsset font = TMP_FontAsset.CreateFontAsset(source);
        try { Require(font.TryAddCharacters("ӘәҒғҚқҢңӨөҰұҮүҺһІі"), "All Kazakh glyphs can be generated"); }
        finally { UnityEngine.Object.DestroyImmediate(font); }
        Require(Resources.Load<TextAsset>("Release/PrivacyUrl").text.Trim().StartsWith("https://"), "Public privacy URL configured");
        var policy = new ReleaseAdPolicy();
        Require(policy.CanInterstitial(0), "Initial natural break allowed");
        Require(policy.Begin(0), "Fullscreen begins once");
        Require(!policy.Begin(1), "Concurrent fullscreen refused");
        Require(!policy.Finish(), "Early close gives no reward");
        Require(!policy.CanInterstitial(179.99), "180-second spacing enforced");
        Require(policy.CanInterstitial(180), "Spacing expires at 180 seconds");
        Require(policy.Begin(180), "Next fullscreen begins"); policy.EarnReward();
        Require(policy.Finish() && !policy.Finish(), "Earned callback pays once only");
        string original = ReleaseLanguage.Language;
        try
        {
            foreach (string language in new[] { "kk", "ru", "en" })
            { ReleaseLanguage.Select(language); Require(!string.IsNullOrWhiteSpace(ReleaseLanguage.Translate("NEW RUN")), language + " menu translation"); }
        }
        finally { ReleaseLanguage.Select(original); }
        Debug.Log("Release code/data checks passed. This does not certify native ads, Unity Remote input, device FPS or signed builds. Record those on the actual devices.");
    }
    static void Require(bool ok, string description)
    { if (!ok) throw new InvalidOperationException(description); Debug.Log("PASS " + description); }
    static void ConfigureAndroid()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            throw new InvalidOperationException("Install Android Build Support + SDK/NDK + OpenJDK in Unity Hub first.");
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new InvalidOperationException("Switch File > Build Profiles to Android, wait for reimport, then run this command again.");
        Verify(); SetIcon();
        PlayerSettings.companyName = "Daryn Talgatov"; PlayerSettings.productName = "COINBOUND";
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.daryntalgatov.coinbound");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)24;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
        EditorBuildSettings.scenes = Scenes.Select(s => new EditorBuildSettingsScene("Assets/" + s + ".unity", true)).ToArray();
        ConfigureSigning(); AssetDatabase.SaveAssets();
    }
    static void ConfigureSigning()
    {
        string path = Environment.GetEnvironmentVariable("COINBOUND_KEYSTORE_PATH");
        if (!string.IsNullOrEmpty(path))
        {
            PlayerSettings.Android.useCustomKeystore = true; PlayerSettings.Android.keystoreName = path;
            PlayerSettings.Android.keystorePass = Environment.GetEnvironmentVariable("COINBOUND_KEYSTORE_PASSWORD");
            PlayerSettings.Android.keyaliasName = Environment.GetEnvironmentVariable("COINBOUND_KEY_ALIAS");
            PlayerSettings.Android.keyaliasPass = Environment.GetEnvironmentVariable("COINBOUND_KEY_PASSWORD");
        }
        if (!PlayerSettings.Android.useCustomKeystore || string.IsNullOrEmpty(PlayerSettings.Android.keystoreName) ||
            !File.Exists(PlayerSettings.Android.keystoreName) || string.IsNullOrEmpty(PlayerSettings.Android.keyaliasName))
            throw new InvalidOperationException("Create/select your private keystore OUTSIDE the project in Player > Publishing Settings. No signing key is shipped in this ZIP.");
    }
    [MenuItem("Tools/Release Sprint/3. Build Signed APK")]
    public static void Apk() { Build(false, false); }
    [MenuItem("Tools/Release Sprint/4. Build Signed AAB")]
    public static void Aab() { Build(true, false); }
    [MenuItem("Tools/Release Sprint/5. Build Profiler APK")]
    public static void ProfilerApk() { Build(false, true); }
    static void Build(bool aab, bool development)
    {
        ConfigureAndroid();
        PlayerSettings.Android.bundleVersionCode = Math.Max(1, PlayerSettings.Android.bundleVersionCode + 1);
        EditorUserBuildSettings.buildAppBundle = aab;
        string suffix = development ? "profiler" : "release";
        string file = "Builds/Coinbound-" + suffix + "-" + PlayerSettings.Android.bundleVersionCode + (aab ? ".aab" : ".apk");
        Directory.CreateDirectory("Builds");
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = EditorBuildSettings.scenes.Select(s => s.path).ToArray(), locationPathName = file,
            target = BuildTarget.Android, options = development ? BuildOptions.Development | BuildOptions.ConnectWithProfiler : BuildOptions.None });
        if (report.summary.result != BuildResult.Succeeded) throw new InvalidOperationException("Build failed: " + report.summary.result);
        Debug.Log("Built " + file); EditorUtility.RevealInFinder(Path.GetFullPath(file));
    }
    [MenuItem("Tools/Release Sprint/Profiler/Use baseline Instantiate-Destroy")]
    static void Baseline() { ProjectilePool.EnabledForComparison = false; Debug.Log("Baseline firing selected for comparison recording."); }
    [MenuItem("Tools/Release Sprint/Profiler/Use pooled projectiles")]
    static void Pooled() { ProjectilePool.EnabledForComparison = true; Debug.Log("Pooled firing selected."); }
    [MenuItem("Tools/Release Sprint/6. Capture Game Screenshot")]
    static void Capture()
    {
        if (!Application.isPlaying) throw new InvalidOperationException("Enter Play mode first.");
        Directory.CreateDirectory("Submission"); string path = "Submission/" + ReleaseLanguage.Language + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".png";
        ScreenCapture.CaptureScreenshot(path); Debug.Log("Screenshot requested: " + path);
    }
}
