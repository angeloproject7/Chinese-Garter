using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builds the landscape backdrops from the original (portrait, 1024x1536) playground paintings
/// without stretching them: the painting is placed next to mirrored copies of itself, so every
/// pixel keeps its proportions and the seams continue the scenery (same sky, fence, dirt path).
///
///   Art/BG_Game_Wide.png  = [mirror | original | mirror]  3072x1536  (game: dirt path row 1090 unchanged)
///   Art/BG_Menu_Wide.png  = [original | mirror]           2048x1536  (menu: trees frame both sides)
///
/// Tools > Chinese Garter > Build Landscape Backdrops. Re-run only if the source paintings change.
/// </summary>
public static class LandscapeArtBuilder
{
    const string Folder = "Assets/Resources/Art/";

    [MenuItem("Tools/Chinese Garter/Build Landscape Backdrops")]
    public static void BuildAll()
    {
        Build("BG_Game", "BG_Game_Wide", new[] { true, false, true });
        Build("BG_Menu", "BG_Menu_Wide", new[] { false, true });
        AssetDatabase.Refresh();
        Configure(Folder + "BG_Game_Wide.png");
        Configure(Folder + "BG_Menu_Wide.png");
        Debug.Log("[LandscapeArtBuilder] Wide backdrops written to " + Folder);
    }

    /// <summary>tiles[i] = true draws that tile mirrored horizontally.</summary>
    static void Build(string source, string target, bool[] tiles)
    {
        string src = Folder + source + ".png";
        if (!File.Exists(src))
        {
            Debug.LogError("[LandscapeArtBuilder] Missing " + src);
            return;
        }

        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(src));
        int w = tex.width, h = tex.height;
        Color32[] pixels = tex.GetPixels32();

        Texture2D wide = new Texture2D(w * tiles.Length, h, TextureFormat.RGBA32, false);
        Color32[] outPixels = new Color32[w * tiles.Length * h];
        int outW = w * tiles.Length;
        for (int t = 0; t < tiles.Length; t++)
        {
            for (int y = 0; y < h; y++)
            {
                int row = y * w;
                int outRow = y * outW + t * w;
                for (int x = 0; x < w; x++)
                    outPixels[outRow + x] = pixels[row + (tiles[t] ? w - 1 - x : x)];
            }
        }

        wide.SetPixels32(outPixels);
        wide.Apply();
        File.WriteAllBytes(Folder + target + ".png", wide.EncodeToPNG());
        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(wide);
    }

    static void Configure(string path)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        if (imp == null) return;
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = 100f;
        imp.alphaIsTransparency = true;
        imp.mipmapEnabled = false;
        imp.maxTextureSize = 4096;
        imp.textureCompression = TextureImporterCompression.Compressed;

        TextureImporterPlatformSettings android = imp.GetPlatformTextureSettings("Android");
        android.overridden = true;
        android.maxTextureSize = 4096;
        android.format = TextureImporterFormat.Automatic;
        imp.SetPlatformTextureSettings(android);
        imp.SaveAndReimport();
    }
}
