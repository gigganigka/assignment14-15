using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// A project can open on SampleScene/Untitled instead of the shipped menu.
// Recovery also runs with Enter Play Mode scene reload disabled.
public sealed class CoinboundStartup : MonoBehaviour
{
    static CoinboundStartup instance;
    string failure;
    public static string ResolveScene(string scene)
    {
        if(scene=="level_boss") return SceneNames.Boss;
        return MobileGameUI.IsGameScene(scene)?scene:SceneNames.MainMenu;
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() { instance=null; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if(instance==null) new GameObject("CoinboundStartup").AddComponent<CoinboundStartup>();
        instance.Recover();
    }
    void Awake()
    {
        if(instance!=null && instance!=this){Destroy(gameObject);return;}
        instance=this;DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded+=OnSceneLoaded;
    }
    void OnSceneLoaded(Scene scene,LoadSceneMode mode)
    { if(mode==LoadSceneMode.Single)StartCoroutine(CheckNextFrame()); }
    void Recover()
    {
        Scene scene=SceneManager.GetActiveScene();string destination=ResolveScene(scene.name);
        if(destination!=scene.name)
        {
            Debug.Log("COINBOUND: opening "+destination+" instead of "+scene.name+".");
            if(!GameScenes.Load(destination,false))failure="Cannot open Assets/mainmenu.unity. Check Build Profiles / Console.";
            return;
        }
        StartCoroutine(CheckNextFrame());
    }
    IEnumerator CheckNextFrame()
    {
        yield return null;
        Scene scene=SceneManager.GetActiveScene();
        if(ResolveScene(scene.name)!=scene.name){Recover();yield break;}
        try
        {
            if(MobileGameUI.Instance==null || !MobileGameUI.Instance.IsReady)MobileGameUI.Install(scene);
            failure=null;
        }
        catch(Exception error)
        {
            failure=error.GetType().Name+": "+error.Message;Debug.LogException(error);
        }
    }
    // Only an emergency fallback: even a broken resource cannot leave a silent
    // blue screen. Normal game UI remains Canvas/TMP and supports touch.
    void OnGUI()
    {
        if(string.IsNullOrEmpty(failure))return;
        float width=Mathf.Min(Screen.width-24,700);
        GUILayout.BeginArea(new Rect((Screen.width-width)/2,30,width,250),GUI.skin.box);
        GUILayout.Label("COINBOUND — startup needs attention");GUILayout.Label(failure);
        if(GUILayout.Button("OPEN MAIN MENU",GUILayout.Height(55)))
        {failure=null;GameScenes.Load(SceneNames.MainMenu,false);}
        if(GUILayout.Button("RETRY INTERFACE",GUILayout.Height(55)))StartCoroutine(CheckNextFrame());
        GUILayout.EndArea();
    }
    void OnDestroy(){if(instance==this){SceneManager.sceneLoaded-=OnSceneLoaded;instance=null;}}
}
