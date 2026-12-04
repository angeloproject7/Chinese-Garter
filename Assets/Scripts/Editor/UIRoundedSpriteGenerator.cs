using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Generates the "Chinese Garter" rounded 9-slice UI kit as PNG sprites.
/// Run from the menu Tools/Chinese Garter/Regenerate UI Kit, or via UIRoundedSpriteGenerator.Execute().
/// </summary>
public static class UIRoundedSpriteGenerator
{
    const string Dir = "Assets/Resources/UI/Kit";

    struct Spec
    {
        public string name;
        public int w, h;
        public float radius;
        public Color fill, stroke, shadow;
        public float strokeWidth, shadowDy, margin;
    }

    public static void Execute()
    {
        EnsureFolder(Dir);

        // Primary (warm yellow) button - PLAY / JUMP / PLAY AGAIN
        Make(new Spec
        {
            name = "Btn_Primary", w = 120, h = 124, radius = 34,
            fill = Hex("FFD24A"), stroke = Hex("5A360F"), strokeWidth = 6.5f,
            shadow = Hex("C98A16"), shadowDy = 11f, margin = 3f
        });

        // Secondary (wooden brown) button - HOW TO PLAY / RETRY / GOT IT
        Make(new Spec
        {
            name = "Btn_Secondary", w = 120, h = 124, radius = 34,
            fill = Hex("8A5A2B"), stroke = Hex("43280F"), strokeWidth = 6.5f,
            shadow = Hex("5C3A17"), shadowDy = 11f, margin = 3f
        });

        // Movement arrow button - rounder dark brown
        Make(new Spec
        {
            name = "Btn_Arrow", w = 110, h = 110, radius = 40,
            fill = Hex("7A5026"), stroke = Hex("43280F"), strokeWidth = 6f,
            shadow = Hex("5C3A17"), shadowDy = 9f, margin = 3f
        });

        // Cream card with wooden border - panels / how-to-play / end screens
        Make(new Spec
        {
            name = "Panel_Cream", w = 170, h = 170, radius = 42,
            fill = Hex("FFF6DC"), stroke = Hex("7A5026"), strokeWidth = 6.5f,
            shadow = Hex("5C3A17"), shadowDy = 12f, margin = 4f
        });

        // Brown wooden banner - LEVEL chip / NICE JUMP badge
        Make(new Spec
        {
            name = "Banner_Brown", w = 200, h = 120, radius = 38,
            fill = Hex("7E4E23"), stroke = Hex("3F2510"), strokeWidth = 6.5f,
            shadow = Hex("4E2F14"), shadowDy = 11f, margin = 3f
        });

        // Cream score chip with wooden border (dark brown numbers)
        Make(new Spec
        {
            name = "Chip_Score", w = 170, h = 104, radius = 30,
            fill = Hex("FFF6DC"), stroke = Hex("7A5026"), strokeWidth = 6f,
            shadow = Hex("5C3A17"), shadowDy = 10f, margin = 3f
        });

        // Red ribbon strip - menu subtitle / level subtitle
        Make(new Spec
        {
            name = "Ribbon_Red", w = 170, h = 92, radius = 28,
            fill = Hex("E23A33"), stroke = Hex("8E1A17"), strokeWidth = 6f,
            shadow = Hex("6B1210"), shadowDy = 9f, margin = 3f
        });

        // Red circle badge - numbered how-to-play steps
        Make(new Spec
        {
            name = "Circle_Red", w = 116, h = 116, radius = 58,
            fill = Hex("E23A33"), stroke = Hex("8E1A17"), strokeWidth = 6f,
            shadow = Hex("6B1210"), shadowDy = 7f, margin = 3f
        });

        // Soft cream pill - difficulty picker / step rows
        Make(new Spec
        {
            name = "Pill_White", w = 150, h = 108, radius = 34,
            fill = Hex("FFFDF3"), stroke = Hex("C9A778"), strokeWidth = 5.5f,
            shadow = Hex("B08A4F"), shadowDy = 9f, margin = 3f
        });

        // Red elastic garter band - used in world space by the gameplay scene
        Make(new Spec
        {
            name = "Band_Red", w = 200, h = 52, radius = 24,
            fill = Hex("E23A33"), stroke = Hex("8E1A17"), strokeWidth = 4.5f,
            shadow = Hex("6B1210"), shadowDy = 7f, margin = 2f
        });

        AssetDatabase.Refresh();
        Debug.Log("[UIRoundedSpriteGenerator] UI kit generated in " + Dir);
    }

    static void Make(Spec s)
    {
        int w = s.w, h = s.h;
        Color[] buf = new Color[w * h];
        for (int i = 0; i < buf.Length; i++) buf[i] = new Color(0f, 0f, 0f, 0f);

        float bodyBottom = s.margin + s.shadowDy;
        Rect body = new Rect(s.margin, bodyBottom, w - s.margin * 2f, h - s.margin - bodyBottom);
        if (s.shadow.a > 0f)
        {
            Rect shadow = new Rect(body.x, body.y - s.shadowDy, body.width, body.height);
            DrawRoundedBox(buf, w, h, shadow, s.radius, s.shadow, new Color(0, 0, 0, 0), 0f);
        }
        DrawRoundedBox(buf, w, h, body, s.radius, s.fill, s.stroke, s.strokeWidth);

        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.SetPixels(buf);
        tex.Apply();

        string path = Dir + "/" + s.name + ".png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        TextureImporter ti = (TextureImporter)AssetImporter.GetAtPath(path);
        if (ti == null)
        {
            Debug.LogError("[UIRoundedSpriteGenerator] Could not get TextureImporter for " + path);
            return;
        }

        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spritePixelsPerUnit = 100f;
        ti.mipmapEnabled = false;
        ti.filterMode = FilterMode.Bilinear;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.alphaIsTransparency = true;
        ti.npotScale = TextureImporterNPOTScale.None;

        TextureImporterSettings settings = new TextureImporterSettings();
        ti.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        settings.spriteExtrude = 0;
        settings.spriteAlignment = (int)SpriteAlignment.Center;

        int b = Mathf.CeilToInt(s.radius + s.strokeWidth + 6f);
        b = Mathf.Min(b, Mathf.Min(w, h) / 2 - 1);
        settings.spriteBorder = new Vector4(b, b, b, b);
        ti.SetTextureSettings(settings);

        ti.SaveAndReimport();
    }

    static void DrawRoundedBox(Color[] buf, int w, int h, Rect box, float radius, Color fill, Color stroke, float strokeWidth)
    {
        Vector2 c = box.center;
        Vector2 half = box.size * 0.5f;
        float r = Mathf.Min(radius, Mathf.Min(half.x, half.y));
        Vector2 inner = new Vector2(half.x - r, half.y - r);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f) - c;
                Vector2 q = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y)) - inner;
                float outside = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude;
                float d = outside + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - r;

                float a = Mathf.Clamp01(0.5f - d);
                if (a <= 0.001f) continue;

                Color col = (strokeWidth > 0f && d > -strokeWidth) ? stroke : fill;
                int i = y * w + x;
                buf[i] = AlphaBlend(new Color(col.r, col.g, col.b, col.a * a), buf[i]);
            }
        }
    }

    static Color AlphaBlend(Color src, Color dst)
    {
        float sa = src.a;
        float da = dst.a;
        float oa = sa + da * (1f - sa);
        if (oa <= 0.0001f) return new Color(0, 0, 0, 0);
        float r = (src.r * sa + dst.r * da * (1f - sa)) / oa;
        float g = (src.g * sa + dst.g * da * (1f - sa)) / oa;
        float b = (src.b * sa + dst.b * da * (1f - sa)) / oa;
        return new Color(r, g, b, oa);
    }

    static Color Hex(string hex)
    {
        Color c;
        if (ColorUtility.TryParseHtmlString("#" + hex, out c)) return c;
        return Color.magenta;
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
