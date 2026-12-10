using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class CoinboundStartupTools
{
    const string OpenSceneKey="Coinbound.PlayOpenScene";
    static CoinboundStartupTools()
    {
        EditorApplication.delayCall+=ConfigureStartScene;
        EditorApplication.playModeStateChanged+=state=>{if(state==PlayModeStateChange.ExitingEditMode)ConfigureStartScene();};
    }
    static void ConfigureStartScene()
    {
        if(EditorApplication.isPlaying)return;
        EditorSceneManager.playModeStartScene=EditorPrefs.GetBool(OpenSceneKey,false)?null:
            AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/mainmenu.unity");
    }
    [MenuItem("Tools/Coinbound/Start Play From Main Menu (default)")]
    static void StartMenu(){EditorPrefs.SetBool(OpenSceneKey,false);ConfigureStartScene();Debug.Log("Play now starts at Assets/mainmenu.unity.");}
    [MenuItem("Tools/Coinbound/Start Play From Open Scene (debug)")]
    static void StartCurrent(){EditorPrefs.SetBool(OpenSceneKey,true);ConfigureStartScene();}
    [MenuItem("Tools/Coinbound/Open Main Menu")]
    static void OpenMenu()
    {if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene("Assets/mainmenu.unity");}
    [MenuItem("Tools/Coinbound/Check Current Startup")]
    static void Diagnose()
    {
        Scene scene=SceneManager.GetActiveScene();
        Debug.Log("COINBOUND scene="+scene.name+", expected="+CoinboundStartup.ResolveScene(scene.name)+
            ", UI ready="+(MobileGameUI.Instance!=null && MobileGameUI.Instance.IsReady)+
            ", listeners="+UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length+
            ", audio="+(SoundPass.Instance!=null)+
            ". Unity Remote mirrors video/input; listen on the PC. Use the Web build in iPhone Safari for phone speaker audio.");
    }
    [MenuItem("Tools/Coinbound/Check Startup Routes")]
    static void CheckRoutes()
    {
        foreach(string name in new[]{"SampleScene","Untitled","URP2DSceneTemplate",""})
            if(CoinboundStartup.ResolveScene(name)!=SceneNames.MainMenu)throw new InvalidOperationException("Route: "+name);
        foreach(string name in new[]{SceneNames.MainMenu,SceneNames.Campaign,SceneNames.Win,SceneNames.Level1})
            if(CoinboundStartup.ResolveScene(name)!=name)throw new InvalidOperationException("Known route: "+name);
        if(CoinboundStartup.ResolveScene("level_boss")!=SceneNames.Boss)throw new InvalidOperationException("Boss alias");
        Debug.Log("Startup route checks passed. Run actual Play/Remote/Safari tests too.");
    }
}
