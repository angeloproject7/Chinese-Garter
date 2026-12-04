using System.IO;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

/// <summary>
/// Tools > Chinese Garter > Build App Icon + Branding
///
/// Composes the Chinese Garter launcher icon from the game's own artwork (no new characters):
/// the hero boy (Boy_Jump pose) leaping over the red garter, held by the two holder kids
/// (Holder_Full, mirrored for the right side), on a sunny sky with a grass hill, in the UI palette.
///
/// Writes Assets/Branding/:
///   Icon_Background.png  - adaptive background layer (full bleed sky, sun rays, grass)
///   Icon_Foreground.png  - adaptive foreground layer (characters + garter inside the 66 % safe zone)
///   Icon_Legacy.png      - square icon with rounded corners (older launchers, store-style preview)
///   Icon_Round.png       - circular icon (round launchers)
/// and sets them as the Android Adaptive / Round / Legacy icons and the default icon.
/// Also sets the product name and version used by the APK file name.
/// </summary>
public static class BrandingBuilder
{
    public const string Folder = "Assets/Branding";
    public const string ProductName = "Chinese Garter";
    public const string Version = "1.0.0";
    const int Size = 1024;

    static readonly Color Sky = new Color32(121, 200, 238, 255);
    static readonly Color SkyDeep = new Color32(64, 150, 222, 255);
    static readonly Color Sun = new Color32(255, 233, 160, 255);
    static readonly Color Grass = new Color32(92, 184, 72, 255);
    static readonly Color GrassDark = new Color32(60, 140, 52, 255);
    static readonly Color Band = new Color32(226, 58, 51, 255);
    static readonly Color Outline = new Color32(67, 40, 15, 255);

    [MenuItem("Tools/Chinese Garter/Build App Icon + Branding")]
    public static void BuildAll()
    {
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets", "Branding");

        Texture2D boy = Readable("Assets/Resources/UI/Icons/Boy_Jump.png");
        Texture2D holder = Readable("Assets/Resources/Art/Holder_Full.png");
        if (boy == null || holder == null)
        {
            Debug.LogError("[BrandingBuilder] Character art missing - icon not built");
            return;
        }

        Color[] background = DrawBackground();
        Color[] foreground = new Color[Size * Size];
        DrawScene(foreground, boy, holder, 0.56f, 640f);    // adaptive: whole group centred in the ~66 % visible zone

        Color[] legacy = (Color[])background.Clone();
        DrawScene(legacy, boy, holder, 0.92f, 520f);
        Color[] round = (Color[])legacy.Clone();
        Mask(legacy, false);
        Mask(round, true);

        string bg = Save("Icon_Background", background);
        string fg = Save("Icon_Foreground", foreground);
        string lg = Save("Icon_Legacy", legacy);
        string rd = Save("Icon_Round", round);
        AssetDatabase.Refresh();
        foreach (string p in new[] { bg, fg, lg, rd })
            ConfigureImporter(p);

        ApplyPlayerSettings(AssetDatabase.LoadAssetAtPath<Texture2D>(bg), AssetDatabase.LoadAssetAtPath<Texture2D>(fg),
                            AssetDatabase.LoadAssetAtPath<Texture2D>(lg), AssetDatabase.LoadAssetAtPath<Texture2D>(rd));

        Object.DestroyImmediate(boy);
        Object.DestroyImmediate(holder);
        AssetDatabase.SaveAssets();
        Debug.Log("[BrandingBuilder] Icons written to " + Folder + " and set for Android; product '" +
                  PlayerSettings.productName + "' version " + PlayerSettings.bundleVersion);
    }

    // ------------------------------------------------------------------
    static void ApplyPlayerSettings(Texture2D bg, Texture2D fg, Texture2D legacy, Texture2D round)
    {
        PlayerSettings.productName = ProductName;   // Android app label (no custom manifest overrides it)
        PlayerSettings.bundleVersion = Version;     // versionName + APK file name

        NamedBuildTarget android = NamedBuildTarget.Android;

        PlatformIcon[] adaptive = PlayerSettings.GetPlatformIcons(android, AndroidPlatformIconKind.Adaptive);
        foreach (PlatformIcon icon in adaptive)
        {
            icon.SetTexture(bg, 0);
            icon.SetTexture(fg, 1);
        }
        PlayerSettings.SetPlatformIcons(android, AndroidPlatformIconKind.Adaptive, adaptive);

        PlatformIcon[] roundIcons = PlayerSettings.GetPlatformIcons(android, AndroidPlatformIconKind.Round);
        foreach (PlatformIcon icon in roundIcons)
            icon.SetTexture(round, 0);
        PlayerSettings.SetPlatformIcons(android, AndroidPlatformIconKind.Round, roundIcons);

        PlatformIcon[] legacyIcons = PlayerSettings.GetPlatformIcons(android, AndroidPlatformIconKind.Legacy);
        foreach (PlatformIcon icon in legacyIcons)
            icon.SetTexture(legacy, 0);
        PlayerSettings.SetPlatformIcons(android, AndroidPlatformIconKind.Legacy, legacyIcons);

        // Default icon (used where no platform icon is set).
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { legacy }, IconKind.Any);

        Debug.Log("[BrandingBuilder] Android icons set: adaptive " + adaptive.Length + ", round " + roundIcons.Length +
                  ", legacy " + legacyIcons.Length + " sizes");
    }

    // ------------------------------------------------------------------
    // Painting
    // ------------------------------------------------------------------
    static Color[] DrawBackground()
    {
        var px = new Color[Size * Size];
        Vector2 sun = new Vector2(512f, 560f);
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                // y = 0 is the bottom row in Texture2D.
                float top = 1f - y / (float)Size;
                Color c = Color.Lerp(SkyDeep, Sky, Mathf.Clamp01(top * 1.6f)); // deeper blue at the top

                // Sun glow and soft rays behind the jumper.
                Vector2 d = new Vector2(x, Size - 1 - y) - sun;
                float r = d.magnitude / Size;
                float ang = Mathf.Atan2(d.y, d.x);
                float ray = Mathf.Clamp01(Mathf.Cos(ang * 12f) * 4f - 2.4f) * 0.22f * Mathf.Clamp01(1.1f - r * 1.4f);
                c = Color.Lerp(c, Color.white, ray);
                c = Color.Lerp(c, Sun, Mathf.Clamp01(0.62f - r * 1.35f));

                // Grass hill at the bottom.
                float hill = 735f + 40f * Mathf.Cos((x - 512f) / 512f * 1.3f);
                float yy = Size - 1 - y;
                if (yy > hill)
                    c = yy > hill + 16f ? Grass : GrassDark;

                px[y * Size + x] = c;
            }
        }
        return px;
    }

    /// <summary>
    /// The scene: two holders with the red garter between their fists, the boy leaping above it.
    /// scale shrinks the whole group about the icon centre (adaptive foreground needs a margin).
    /// </summary>
    static void DrawScene(Color[] px, Texture2D boy, Texture2D holder, float scale, float groupCentreY)
    {
        // Design-space point (groupCentreY) lands on the icon centre row 512 (legacy keeps 520 -> 520).
        Vector2 c = new Vector2(512f, groupCentreY);
        Vector2 target = new Vector2(512f, groupCentreY == 520f ? 520f : 512f);
        System.Func<float, float, Vector2> P = (x, y) => target + (new Vector2(x, y) - c) * scale;

        // Holder art: 1024x1536, fist at canvas (900, 222).
        float hs = 0.36f * scale;
        float bandY = 770f;
        Vector2 leftFist = P(300f, bandY), rightFist = P(724f, bandY);
        Vector2 hl = leftFist - new Vector2(900f, 222f) * hs;
        Vector2 hr = new Vector2(rightFist.x + 900f * hs - 1024f * hs, rightFist.y - 222f * hs);

        DrawSprite(px, holder, hl, hs, false, true);
        DrawSprite(px, holder, hr, hs, true, true);

        // The garter: a thick red elastic with a dark outline and a light highlight, sagging slightly.
        DrawBand(px, leftFist, rightFist, 30f * scale);

        // The hero: Boy_Jump pose above the band, with a dark outline for small sizes.
        float bs = 0.47f * scale;
        Vector2 boyTopLeft = P(512f, 40f) - new Vector2(512f * bs, 0f);
        DrawSprite(px, boy, boyTopLeft, bs, false, true);
    }

    static void DrawBand(Color[] px, Vector2 a, Vector2 b, float thickness)
    {
        for (int y = 0; y < Size; y++)
        {
            for (int x = (int)a.x - 4; x <= (int)b.x + 4; x++)
            {
                if (x < 0 || x >= Size) continue;
                float t = Mathf.InverseLerp(a.x, b.x, x);
                float centre = Mathf.Lerp(a.y, b.y, t) + 22f * Mathf.Sin(t * Mathf.PI) * (thickness / 30f);
                float yy = Size - 1 - y;
                float dy = Mathf.Abs(yy - centre);
                if (dy > thickness * 0.5f + 6f) continue;
                Color col = dy > thickness * 0.5f ? Outline : Band;
                if (yy < centre - thickness * 0.15f && yy > centre - thickness * 0.35f) col = Color.Lerp(Band, Color.white, 0.35f);
                Blend(px, x, y, col, 1f);
            }
        }
    }

    /// <summary>Draws a texture with its top-left at pos (icon pixels, y down), scaled, optional mirror and outline.</summary>
    static void DrawSprite(Color[] px, Texture2D tex, Vector2 pos, float scale, bool mirror, bool outline)
    {
        int w = Mathf.RoundToInt(tex.width * scale), h = Mathf.RoundToInt(tex.height * scale);
        if (outline)
        {
            const int o = 7;
            for (int k = 0; k < 8; k++)
            {
                float a = k * Mathf.PI / 4f;
                DrawPass(px, tex, pos + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * o, w, h, mirror, Outline);
            }
        }
        DrawPass(px, tex, pos, w, h, mirror, null);
    }

    static void DrawPass(Color[] px, Texture2D tex, Vector2 pos, int w, int h, bool mirror, Color? tint)
    {
        for (int j = 0; j < h; j++)
        {
            int yy = Mathf.RoundToInt(pos.y) + j;   // icon row from the top
            if (yy < 0 || yy >= Size) continue;
            float v = 1f - (j + 0.5f) / h;
            for (int i = 0; i < w; i++)
            {
                int xx = Mathf.RoundToInt(pos.x) + i;
                if (xx < 0 || xx >= Size) continue;
                float u = (i + 0.5f) / w;
                if (mirror) u = 1f - u;
                Color s = tex.GetPixelBilinear(u, v);
                if (s.a < 0.02f) continue;
                if (tint.HasValue) s = new Color(tint.Value.r, tint.Value.g, tint.Value.b, s.a);
                Blend(px, xx, Size - 1 - yy, s, s.a);
            }
        }
    }

    static void Blend(Color[] px, int x, int y, Color c, float a)
    {
        int i = y * Size + x;
        Color d = px[i];
        float outA = a + d.a * (1f - a);
        if (outA <= 0f) return;
        Color o = (c * a + d * d.a * (1f - a)) / outA;
        o.a = outA;
        px[i] = o;
    }

    /// <summary>Rounded square (legacy) or circle (round) mask with an anti-aliased edge.</summary>
    static void Mask(Color[] px, bool circle)
    {
        float radius = circle ? Size * 0.5f : Size * 0.18f;
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                float fx = x + 0.5f, fy = y + 0.5f;
                float d;
                if (circle)
                    d = new Vector2(fx - Size * 0.5f, fy - Size * 0.5f).magnitude - radius;
                else
                {
                    float qx = Mathf.Max(Mathf.Abs(fx - Size * 0.5f) - (Size * 0.5f - radius), 0f);
                    float qy = Mathf.Max(Mathf.Abs(fy - Size * 0.5f) - (Size * 0.5f - radius), 0f);
                    d = new Vector2(qx, qy).magnitude - radius;
                }
                float a = Mathf.Clamp01(0.5f - d);
                Color c = px[y * Size + x];
                c.a *= a;
                px[y * Size + x] = c;
            }
        }
    }

    // ------------------------------------------------------------------
    static Texture2D Readable(string path)
    {
        Texture2D src = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (src == null) return null;
        RenderTexture rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Graphics.Blit(src, rt);
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;
        var copy = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
        copy.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
        copy.Apply();
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);
        return copy;
    }

    static string Save(string name, Color[] px)
    {
        var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        tex.SetPixels(px);
        tex.Apply();
        string path = Folder + "/" + name + ".png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        return path;
    }

    static void ConfigureImporter(string path)
    {
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        if (imp == null) return;
        imp.textureType = TextureImporterType.Default;
        imp.alphaIsTransparency = true;
        imp.mipmapEnabled = false;
        imp.npotScale = TextureImporterNPOTScale.None;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.maxTextureSize = 1024;
        imp.SaveAndReimport();
    }
}
