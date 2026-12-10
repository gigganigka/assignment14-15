using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class CoinboundSceneryTools
{
    static void Require(bool ok, string message)
    { if (!ok) throw new InvalidOperationException("Scenery check: " + message); }

    [MenuItem("Tools/Coinbound/Check Scenery Assets")]
    public static void CheckAssets()
    {
        SceneryTheme theme = Resources.Load<SceneryTheme>("Scenery/Theme");
        Require(theme != null, "Scenery/Theme.asset is missing");
        Require(theme.spriteUnlit != null && theme.spriteUnlit.shader != null, "URP Sprite-Unlit material is missing");
        Require(theme.spriteUnlit.shader.isSupported, "Sprite-Unlit shader is unsupported on the current graphics API");
        Require(theme.spriteUnlit.shader.name == "Universal Render Pipeline/2D/Sprite-Unlit-Default", "Unexpected terrain shader");
        foreach (Sprite sprite in new[] {theme.cloudSky, theme.grass, theme.dirt, theme.platform})
        {
            Require(sprite != null, "A scenery sprite is missing");
            var importer = AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(sprite)) as TextureImporter;
            Require(importer != null && importer.filterMode == FilterMode.Point, "Pixel art must use point filtering");
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            Require(settings.spriteMeshType == SpriteMeshType.FullRect, "Tiled art must use Full Rect");
            Require(sprite.bounds.size.x > 0 && sprite.bounds.size.y > 0, "Invalid sprite bounds");
        }
        Sprite legacy = MobileSprites.Load("Mobile/Ground");
        Require(legacy != null && legacy.texture.width == 18 && legacy.texture.height == 18,
            "Mobile/Ground is still the old 24px placeholder; import the updated Assets folder");
        LevelData boss = GameCatalog.Current.levels.First(x => x.hasBoss);
        Sprite bossSprite = GameCatalog.Current.bossSprite;
        Require(bossSprite != null, "Boss sprite is missing");
        Require(Mathf.Abs(boss.bossSize.x / boss.bossSize.y - bossSprite.rect.width / bossSprite.rect.height) < .01f,
            "Boss artwork is stretched");
        Require(Mathf.Abs(boss.bossPosition.y - boss.bossSize.y / 2) < .01f, "Boss feet must meet the arena floor");
        Debug.Log("COINBOUND " + CampaignScenery.BuildStamp + ": actual imported sprites, supported URP unlit material and original boss proportions passed.");
    }

    [MenuItem("Tools/Coinbound/Check Live Background and Ground")]
    public static void CheckLive()
    {
        Require(Application.isPlaying, "Start a level in Play Mode first");
        CheckAssets();
        CampaignScenery scenery = UnityEngine.Object.FindFirstObjectByType<CampaignScenery>();
        Camera camera = Camera.main;
        Require(scenery != null && scenery.IsReady && camera != null, "The active level has no initialized scenery/camera");
        SpriteRenderer[] sky = scenery.GetComponentsInChildren<SpriteRenderer>()
            .Where(x => x.name.StartsWith("Cloudy pixel sky ")).ToArray();
        Require(sky.Length == 4, "Expected four recycled background sprites");
        float left = float.PositiveInfinity, right = float.NegativeInfinity;
        foreach (SpriteRenderer renderer in sky)
        {
            Vector3 min = camera.WorldToViewportPoint(renderer.bounds.min);
            Vector3 max = camera.WorldToViewportPoint(renderer.bounds.max);
            Require(renderer.enabled && renderer.gameObject.activeInHierarchy && min.z > 0,
                "A background sprite is disabled or behind the camera");
            Require(min.y <= 0 && max.y >= 1, "Background does not cover the viewport height");
            left = Mathf.Min(left, min.x); right = Mathf.Max(right, max.x);
        }
        Require(left <= 0 && right >= 1, "Background does not cover the viewport width");
        int floors = 0;
        foreach (Collider2D collider in UnityEngine.Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None))
        {
            if (collider.gameObject.layer != 6 || collider.isTrigger) continue;
            SpriteRenderer[] art = collider.GetComponentsInChildren<SpriteRenderer>();
            Require(art.Length > 0, "A collision platform has no visible art: " + collider.name);
            foreach (SpriteRenderer renderer in art)
                Require(renderer.sharedMaterial != null && renderer.sharedMaterial.shader.name.Contains("Sprite-Unlit") &&
                    renderer.enabled && renderer.color.a >= .99f, "Ground art is faint, disabled or dependent on lights");
            floors++;
        }
        Require(floors > 0, "No solid terrain was found");
        Debug.Log("COINBOUND " + CampaignScenery.BuildStamp + ": live viewport coverage and " + floors +
            " solid terrain colliders have active unlit art. Review the actual Game view too.");
    }
}
