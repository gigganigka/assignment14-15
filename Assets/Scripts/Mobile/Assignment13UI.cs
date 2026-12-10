using TMPro;
using UnityEngine;
using UnityEngine.UI;
public sealed partial class MobileGameUI
{
    GameObject releaseDiagnostics;
    void BuildJuiceDiagnostics(string scene)
    {
        if(Application.isPlaying) JuiceSystem.Ensure();
        Image strip=Box("JuiceDiagnostics",safe,new Color(.04f,.12f,.14f,.88f),false);
        releaseDiagnostics = strip.gameObject;
        float y=scene==SceneNames.MainMenu || scene==SceneNames.Win?-46:-270;
        Place(strip.rectTransform,new Vector2(.5f,1),new Vector2(0,y),new Vector2(640,70));
        TMP_Text fps=Label("Measured FPS",strip.transform,"MEASURING FPS...",28,new Vector2(-105,0),new Vector2(400,60));
        Button toggle=DataButton(strip.transform,JuiceSystem.EffectsOn?"FX: ON":"FX: OFF",new Vector2(215,0),new Vector2(200,60),Mint,()=>JuiceSystem.SetEffects(!JuiceSystem.EffectsOn));
        TMP_Text toggleText=toggle.GetComponentInChildren<TMP_Text>(true);toggleText.fontSize=28;
        JuiceFpsCounter counter=strip.gameObject.AddComponent<JuiceFpsCounter>();counter.label=fps;counter.toggleLabel=toggleText;
    }
    Transform WorldBackgroundCanvas()
    {
        Camera camera=Camera.main;if(camera==null)return null;
        RectTransform root=Rect("WorldBackgroundCanvas",buildRoot!=null?buildRoot:transform);
        Canvas background=root.gameObject.AddComponent<Canvas>();background.renderMode=RenderMode.ScreenSpaceCamera;
        background.worldCamera=camera;background.planeDistance=Mathf.Clamp(40f,camera.nearClipPlane+.1f,camera.farClipPlane-.1f);
        background.sortingOrder=-100;
        CanvasScaler scaler=root.gameObject.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=1;
        // Background sorts below world particles. Controls remain in the original
        // ScreenSpaceOverlay canvas and are never post-processed or shaken.
        return root;
    }
}
