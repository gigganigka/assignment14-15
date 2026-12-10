using UnityEngine;
using UnityEngine.SceneManagement;

// Ordinary SpriteRenderers use URP's shipped Sprite-Unlit material. No custom
// mesh/shader path, lights or post-processing are required to see the world.
[DefaultExecutionOrder(20000)]
public sealed class CampaignScenery : MonoBehaviour
{
    public const string BuildStamp = "SCENERY FIX 2";
    Camera view;
    SceneryTheme theme;
    Sprite square;
    readonly SpriteRenderer[] sky = new SpriteRenderer[4];
    bool initialized;
    public bool IsReady => initialized && sky[0] != null && sky[0].enabled;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        SceneManager.sceneLoaded -= SceneLoaded;
        SceneManager.sceneLoaded += SceneLoaded;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void RepairOpenScene() { SceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single); }

    static void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;
        bool campaign = scene.name == SceneNames.Campaign;
        if (!campaign && scene.name != SceneNames.Level1 && scene.name != SceneNames.Level2 && scene.name != SceneNames.Boss) return;
        Camera camera = Camera.main;
        if (camera == null) return;
        CampaignScenery scenery = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            scenery = root.GetComponentInChildren<CampaignScenery>();
            if (scenery != null) break;
        }
        if (scenery == null)
        {
            var root = new GameObject("World scenery - " + BuildStamp);
            SceneManager.MoveGameObjectToScene(root, scene);
            scenery = root.AddComponent<CampaignScenery>();
        }
        scenery.Initialize(camera);
        if (!campaign) scenery.UseUnlitTerrain(scene);
    }

    public void Initialize(Camera camera)
    {
        view = camera;
        if (initialized) { LateUpdate(); return; }
        theme = Resources.Load<SceneryTheme>("Scenery/Theme");
        if (theme == null || theme.spriteUnlit == null || theme.cloudSky == null ||
            theme.grass == null || theme.dirt == null || theme.platform == null)
            throw new System.InvalidOperationException("Missing Scenery/Theme art or URP Sprite-Unlit material. Reimport the complete Assets folder.");
        square = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, Texture2D.whiteTexture.width,
            Texture2D.whiteTexture.height), new Vector2(.5f, .5f), Texture2D.whiteTexture.width,
            0, SpriteMeshType.FullRect);
        for (int i = 0; i < sky.Length; i++)
            sky[i] = Render("Cloudy pixel sky " + i, transform, theme.cloudSky, -100);
        initialized = true;
        LateUpdate();
        Debug.Log("COINBOUND " + BuildStamp + ": cloud background, grass/soil and stone platforms loaded.", this);
    }

    public void Surface(Transform parent, LevelData.Surface surface)
    {
        Vector2 size = surface.size;
        Tile(parent, "Solid ground edge", square, Vector2.zero, size, new Color(.20f, .24f, .29f), 0);
        if (surface.oneWay)
        {
            Tile(parent, "Stone platform", theme.platform, Vector2.zero, size, Color.white, 1);
            return;
        }
        Tile(parent, "Brown soil", theme.dirt, new Vector2(0, .02f),
            new Vector2(Mathf.Max(.01f, size.x - .08f), Mathf.Max(.01f, size.y - .04f)), Color.white, 1);
        float cap = Mathf.Min(.6f, size.y);
        Tile(parent, "Grass landing edge", theme.grass,
            new Vector2(0, (size.y - cap) / 2), new Vector2(size.x, cap), Color.white, 2);
    }

    SpriteRenderer Render(string title, Transform parent, Sprite sprite, int order)
    {
        var go = new GameObject(title);
        go.transform.SetParent(parent, false);
        var renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sharedMaterial = theme.spriteUnlit;
        renderer.sortingLayerID = 0;
        renderer.sortingOrder = order;
        renderer.color = Color.white;
        return renderer;
    }

    void Tile(Transform parent, string title, Sprite sprite, Vector2 position, Vector2 size, Color color, int order)
    {
        SpriteRenderer renderer = Render(title, parent, sprite, order);
        renderer.transform.localPosition = position;
        renderer.color = color;
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = size;
    }

    // Original authored level/boss scenes retain all their geometry. Only their
    // terrain material changes, so it is visible without a Global Light 2D.
    void UseUnlitTerrain(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (Collider2D surface in root.GetComponentsInChildren<Collider2D>())
                if (surface.gameObject.layer == 6 && !surface.isTrigger)
                    foreach (SpriteRenderer renderer in surface.GetComponentsInChildren<SpriteRenderer>())
                        renderer.sharedMaterial = theme.spriteUnlit;
    }

    void LateUpdate()
    {
        if (!initialized || view == null) return;
        float height = view.orthographicSize * 2 + 2;
        float width = view.orthographicSize * 2 * view.aspect;
        float period = Mathf.Max(12, (width + 4) * .6f);
        Vector3 camera = view.transform.position;
        float drift = camera.x * .08f;
        int first = Mathf.FloorToInt((camera.x - width / 2 - 1 + drift) / period);
        Vector2 spriteSize = theme.cloudSky.bounds.size;
        for (int i = 0; i < sky.Length; i++)
        {
            sky[i].transform.position = new Vector3((first + i + .5f) * period - drift, camera.y, 3);
            sky[i].transform.localScale = new Vector3(period / spriteSize.x, height / spriteSize.y, 1);
        }
    }

    void OnDestroy() { if (square != null) Destroy(square); }
}
