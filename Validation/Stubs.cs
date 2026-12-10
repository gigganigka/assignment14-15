using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
namespace UnityEngine
{
    public enum RuntimeInitializeLoadType { SubsystemRegistration, BeforeSceneLoad }
    public enum FindObjectsInactive { Include }
    public enum FindObjectsSortMode { None }
    [AttributeUsage(AttributeTargets.Method)] public class RuntimeInitializeOnLoadMethodAttribute:Attribute { public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType t){} }
    public class Object { public static void DontDestroyOnLoad(Object o){} public static T[] FindObjectsByType<T>(FindObjectsInactive a,FindObjectsSortMode b)=>Array.Empty<T>(); }
    public class MonoBehaviour:Object { protected void StartCoroutine(IEnumerator e){} }
    public class GameObject:Object { public GameObject(string n){} public T AddComponent<T>() where T:new()=>new T(); }
    public class Font:Object {}
    public class TextAsset:Object { public string text; }
    public static class Resources { public static T Load<T>(string path) where T:class { if(typeof(T)==typeof(TextAsset)) return new TextAsset {text=File.ReadAllText("../Assets/Resources/"+path+".json")} as T; return null; } }
    public static class JsonUtility { public static T FromJson<T>(string s)=>System.Text.Json.JsonSerializer.Deserialize<T>(s,new System.Text.Json.JsonSerializerOptions{IncludeFields=true}); }
    public static class PlayerPrefs { static Dictionary<string,string> data=new(); public static string GetString(string k,string d)=>data.TryGetValue(k,out var v)?v:d;public static void SetString(string k,string v)=>data[k]=v; public static void Save(){} }
}
namespace UnityEngine.SceneManagement { public class Scene {} public enum LoadSceneMode { Single } public static class SceneManager {public static event Action<Scene,LoadSceneMode> sceneLoaded;} }
namespace TMPro {public class TMP_FontAsset {public string name;public bool isMultiAtlasTexturesEnabled;public static TMP_FontAsset CreateFontAsset(UnityEngine.Font f)=>new();} public class TMP_Text {public TMP_FontAsset font;public T GetComponent<T>()=>default;public UnityEngine.GameObject gameObject=new("label");} }
public class ReleaseLocalizedLabel {}
public class LevelData {public int id;}
public class ItemStats {public int levelClearScore,scorePerSecond;}
public class GameCatalog {public LevelData[] levels;public ItemStats items;}
