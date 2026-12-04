using UnityEditor;
using UnityEngine;

/// <summary>
/// Brings the generated reference-style art into the project as sprites:
/// - illustrated playground backgrounds (menu + gameplay) into Resources/Art
/// - character poses into Resources/UI/Icons
/// - wooden garter post into Resources/Art
/// Also rebuilds the 9-slice UI kit so the whole game shares one palette.
/// Run from Tools/Chinese Garter/Rebuild Redesign Art.
/// </summary>
public static class UIArtImportUtility
{
    const string Src = "Assets/Generated_Images";
    const string ArtDir = "Assets/Resources/Art";
    const string IconDir = "Assets/Resources/UI/Icons";

    [MenuItem("Tools/Chinese Garter/Rebuild Redesign Art")]
    public static void RebuildAll()
    {
        ImportArt();

        UIRoundedSpriteGenerator.Execute();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[UIArtImportUtility] Reference-style art + UI kit rebuilt");
    }

    public static void ImportArt()
    {
        EnsureFolder(ArtDir);
        EnsureFolder(IconDir);

        // Full-screen illustrated backdrops
        Copy("BG_Menu_Portrait.png", ArtDir + "/BG_Menu.png", new Vector2(0.5f, 0.5f), 100f);
        Copy("BG_Game_Portrait.png", ArtDir + "/BG_Game.png", new Vector2(0.5f, 0.5f), 100f);

        // Garter holder prop - pivot at the base so it stands on the ground
        Copy("Wooden_Post.png", ArtDir + "/Wooden_Post.png", new Vector2(0.5f, 0f), 100f);

        // Character poses
        Copy("Boy_Idle_Pose.png", IconDir + "/Boy_Idle.png", new Vector2(0.5f, 0.5f), 100f);
        Copy("Boy_Jump_Pose.png", IconDir + "/Boy_Jump.png", new Vector2(0.5f, 0.5f), 100f);
        Copy("Boy_Celebrate_Pose.png", IconDir + "/Boy_Celebrate.png", new Vector2(0.5f, 0.5f), 100f);
        Copy("Boy_Sad_Pose.png", IconDir + "/Boy_Sad.png", new Vector2(0.5f, 0.5f), 100f);
    }

    static void Copy(string sourceName, string destPath, Vector2 pivot, float ppu)
    {
        string source = Src + "/" + sourceName;

        if (AssetDatabase.LoadAssetAtPath<Texture2D>(source) == null)
        {
            Debug.LogWarning("[UIArtImportUtility] Source art missing: " + source);
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<Texture2D>(destPath) != null)
            AssetDatabase.DeleteAsset(destPath);

        if (!AssetDatabase.CopyAsset(source, destPath))
        {
            Debug.LogError("[UIArtImportUtility] Copy failed: " + source + " -> " + destPath);
            return;
        }

        ConfigureSprite(destPath, ppu, pivot);
    }

    static void ConfigureSprite(string path, float ppu, Vector2 pivot)
    {
        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null)
        {
            Debug.LogError("[UIArtImportUtility] No TextureImporter at " + path);
            return;
        }

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = ppu;
        ti.mipmapEnabled = false;
        ti.maxTextureSize = 4096;
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.filterMode = FilterMode.Bilinear;
        ti.npotScale = TextureImporterNPOTScale.None;

        TextureImporterSettings settings = new TextureImporterSettings();
        ti.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        settings.spriteExtrude = 0;
        settings.spriteAlignment = (int)SpriteAlignment.Custom;
        settings.spritePivot = pivot;
        settings.spriteBorder = Vector4.zero;
        ti.SetTextureSettings(settings);

        ti.SaveAndReimport();
        Debug.Log("[UIArtImportUtility] Imported sprite: " + path);
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }
}
