using UnityEditor;
using UnityEngine;

/// <summary>
/// One-shot asset housekeeping for the redesign:
/// - moves the generated UI kit into Resources so UITheme can load sprites by name
/// - moves the generated background art into the environment sprite folder
/// - forces both backgrounds to import as Sprites
/// </summary>
public static class SpriteImportUtil
{
    const string KitOld = "Assets/Sprites/06_UI/Kit";
    const string KitNew = "Assets/Resources/UI/Kit";
    const string Env = "Assets/Sprites/03_Environment";

    public static void Execute()
    {
        if (AssetDatabase.IsValidFolder(KitOld))
        {
            EnsureFolder(KitNew);
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { KitOld });
            foreach (string guid in guids)
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                string name = System.IO.Path.GetFileName(p);
                string err = AssetDatabase.MoveAsset(p, KitNew + "/" + name);
                if (!string.IsNullOrEmpty(err))
                    Debug.LogError("[SpriteImportUtil] Kit file move failed " + p + ": " + err);
                else
                    Debug.Log("[SpriteImportUtil] Kit sprite moved to " + KitNew + "/" + name);
            }
            if (AssetDatabase.IsValidFolder(KitOld))
                AssetDatabase.DeleteAsset(KitOld);
            Debug.Log("[SpriteImportUtil] UI kit relocated to " + KitNew);
        }

        MoveIfExists("Assets/Generated_Images/BG_Schoolyard.png", Env + "/BG_Schoolyard.png");
        MoveIfExists("Assets/Generated_Images/BG_Pavement.png", Env + "/BG_Pavement.png");

        ConfigureSprite(Env + "/BG_Schoolyard.png", 100f);
        ConfigureSprite(Env + "/BG_Pavement.png", 100f);

        CopyToResources("Assets/Sprites/03_Environment/BG_Schoolyard.png", "Assets/Resources/Art/BG_Schoolyard.png");
        CopyToResources("Assets/Sprites/03_Environment/BG_Pavement.png", "Assets/Resources/Art/BG_Pavement.png");

        CopyToResources("Assets/Sprites/01_Player/Characters/Boy_Main_Idle.png", "Assets/Resources/UI/Icons/Boy_Main_Idle.png");
        CopyToResources("Assets/Sprites/01_Player/Animations/Boy_Jump.png", "Assets/Resources/UI/Icons/Boy_Jump.png");
        CopyToResources("Assets/Sprites/01_Player/Animations/Boy_Celebrate.png", "Assets/Resources/UI/Icons/Boy_Celebrate.png");
        CopyToResources("Assets/Sprites/01_Player/Animations/Boy_Die.png", "Assets/Resources/UI/Icons/Boy_Die.png");
        CopyToResources("Assets/Sprites/02_Garter/Garter_Strap.png", "Assets/Resources/UI/Icons/Garter_Strap.png");
        CopyToResources("Assets/Sprites/02_Garter/Garter_InGame_Icon.png", "Assets/Resources/UI/Icons/Garter_Icon.png");
        CopyToResources("Assets/Sprites/04_Collectibles/Heart_One.png", "Assets/Resources/UI/Icons/Heart.png");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[SpriteImportUtil] Background sprites configured");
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

    static void CopyToResources(string from, string to)
    {
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(from) == null)
        {
            Debug.LogWarning("[SpriteImportUtil] Copy source missing: " + from);
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(to) != null)
            return; // already copied

        string folder = to.Substring(0, to.LastIndexOf('/'));
        EnsureFolder(folder);

        if (!AssetDatabase.CopyAsset(from, to))
            Debug.LogError("[SpriteImportUtil] Copy failed: " + from + " -> " + to);
        else
            Debug.Log("[SpriteImportUtil] Copied " + from + " -> " + to);
    }

    static void MoveIfExists(string from, string to)
    {
        if (AssetDatabase.LoadAssetAtPath<Texture2D>(from) == null)
        {
            Debug.LogWarning("[SpriteImportUtil] Missing asset: " + from);
            return;
        }
        string err = AssetDatabase.MoveAsset(from, to);
        if (!string.IsNullOrEmpty(err))
            Debug.LogError("[SpriteImportUtil] Move failed " + from + " -> " + to + ": " + err);
        else
            Debug.Log("[SpriteImportUtil] Moved " + from + " -> " + to);
    }

    static void ConfigureSprite(string path, float ppu)
    {
        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null)
        {
            Debug.LogError("[SpriteImportUtil] No TextureImporter at " + path);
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

        TextureImporterSettings settings = new TextureImporterSettings();
        ti.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        settings.spriteAlignment = (int)SpriteAlignment.Center;
        ti.SetTextureSettings(settings);

        ti.SaveAndReimport();
        Debug.Log("[SpriteImportUtil] Imported as Sprite: " + path);
    }
}
