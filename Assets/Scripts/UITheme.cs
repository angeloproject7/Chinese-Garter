using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Which generated 9-slice sprite from the UI kit to use.</summary>
public enum UIKitStyle { Primary, Secondary, Arrow, Panel, Banner, Chip, Ribbon, Circle, Pill, Band, ChipDark }

/// <summary>
/// Shared "Chinese Garter" visual language: palette, generated 9-slice kit sprites
/// and helpers used by both the main menu and the in-game HUD.
/// </summary>
public static class UITheme
{
    // ---------- Palette (sampled from the illustrated reference sheet) ----------
    public static readonly Color32 Sky = new Color32(121, 200, 238, 255);
    public static readonly Color32 Cream = new Color32(255, 246, 220, 255);
    public static readonly Color32 CreamSoft = new Color32(255, 253, 243, 255);
    public static readonly Color32 Brown = new Color32(138, 90, 43, 255);
    public static readonly Color32 DeepBrown = new Color32(67, 40, 15, 255);
    public static readonly Color32 Orange = new Color32(255, 159, 46, 255);
    public static readonly Color32 Red = new Color32(226, 58, 51, 255);
    public static readonly Color32 Yellow = new Color32(255, 210, 74, 255);
    public static readonly Color32 White = new Color32(255, 255, 255, 255);
    public static readonly Color32 Green = new Color32(92, 184, 72, 255);
    public static readonly Color32 SkyDeep = new Color32(64, 150, 222, 255);
    public static readonly Color32 Pink = new Color32(255, 120, 170, 255);

    static readonly string[] KitNames =
    {
        "Btn_Primary", "Btn_Secondary", "Btn_Arrow", "Panel_Cream",
        "Banner_Brown", "Chip_Score", "Ribbon_Red", "Circle_Red", "Pill_White",
        "Band_Red", "Chip_Dark"
    };

    static Sprite[] cache;
    static bool logged;
    static string bullet;

    /// <summary>
    /// Separator used in HUD chips ("LEVEL 1 • EASY"). The project only ships the
    /// default TMP font, so fall back to ASCII when the bullet glyph is not in its atlas.
    /// </summary>
    public static string Bullet
    {
        get
        {
            if (bullet != null)
                return bullet;

            TMP_FontAsset font = TMP_Settings.defaultFontAsset;
            bullet = (font != null && font.HasCharacter('\u2022')) ? "  \u2022  " : "  -  ";
            return bullet;
        }
    }

    public static Sprite KitSprite(UIKitStyle kit)
    {
        if (cache == null) cache = new Sprite[KitNames.Length];

        int i = (int)kit;
        if (cache[i] == null)
        {
            cache[i] = Resources.Load<Sprite>("UI/Kit/" + KitNames[i]);
            if (cache[i] == null)
                Debug.LogWarning("[UITheme] Missing kit sprite at Resources/UI/Kit/" + KitNames[i]);
        }
        return cache[i];
    }

    public static void LogApplied(string where)
    {
        if (logged) return;
        logged = true;
        Debug.Log("[UITheme] Reference-sheet theme applied in " + where);
    }

    // ---------- Styling ----------
    public static Image StylePanel(Image img, UIKitStyle kit)
    {
        if (img == null) return null;
        img.sprite = KitSprite(kit);
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 1f;
        img.color = Color.white;
        img.raycastTarget = false;
        return img;
    }

    public static void StyleButton(Button btn, UIKitStyle kit, string label)
    {
        if (btn == null) return;

        Image img = btn.GetComponent<Image>();
        if (img == null) img = btn.gameObject.AddComponent<Image>();
        StylePanel(img, kit);
        img.raycastTarget = true;

        ColorBlock colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(0.96f, 0.96f, 0.96f, 1f);
        colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(1f, 1f, 1f, 0.5f);
        colors.fadeDuration = 0.1f;
        btn.colors = colors;
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.ColorTint;

        // Every themed button clicks audibly; remove first so repeated styling never stacks listeners.
        btn.onClick.RemoveListener(AudioManager.PlayButtonAction);
        btn.onClick.AddListener(AudioManager.PlayButtonAction);

        // Physical "squash" on press so every themed button visibly reacts to a touch.
        if (btn.GetComponent<ButtonPressFeedback>() == null)
            btn.gameObject.AddComponent<ButtonPressFeedback>();

        TMP_Text text = btn.GetComponentInChildren<TMP_Text>(true);
        if (text != null)
        {
            if (!string.IsNullOrEmpty(label))
                text.text = label;

            StyleLabel(text, text.fontSize > 0 ? text.fontSize : 54f, GetTextColor(kit));

            // Labels inherited from the old layout come with tiny rects that wrap the text;
            // stretch them over the button and keep single-line.
            RectTransform trt = text.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            text.textWrappingMode = TextWrappingModes.NoWrap;
        }
    }

    static Color32 GetTextColor(UIKitStyle kit)
    {
        // Light surfaces get dark lettering, dark surfaces get cream lettering.
        if (kit == UIKitStyle.Primary || kit == UIKitStyle.Pill ||
            kit == UIKitStyle.Chip || kit == UIKitStyle.Panel)
            return DeepBrown;

        return CreamSoft;
    }

    public static TMP_Text StyleLabel(TMP_Text text, float size, Color32 color, float outline = 0.14f)
    {
        if (text == null) return null;
        EnsureFontAsset(text);
        text.fontSize = size;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.characterSpacing = 1.5f;
        ApplyOutline(text, outline);
        return text;
    }

    /// <summary>
    /// Big cartoon heading: bright face, thick dark outline, slightly fattened letters so the
    /// outline frames the colour instead of eating into it (the reference's chunky titles).
    /// Call after the object is active; TMP only wires its material once enabled.
    /// </summary>
    public static TMP_Text StyleTitle(TMP_Text text, float size, Color32 color, float outline = 0.2f, float dilate = 0.3f)
    {
        if (text == null) return null;
        EnsureFontAsset(text);
        text.fontSize = size;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.characterSpacing = 1.5f;
        ApplyOutline(text, outline, dilate);
        return text;
    }

    public static TMP_Text StyleLabelNoOutline(TMP_Text text, float size, Color32 color)
    {
        if (text == null) return null;
        EnsureFontAsset(text);
        text.fontSize = size;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.characterSpacing = 1f;
        ApplyOutline(text, 0f);
        return text;
    }

    /// <summary>
    /// Outlines come from a few shared preset materials (Resources/UI/FontMaterials) instead of
    /// per-label material instances. That way the look is identical in Edit mode, in Play mode
    /// and in saved scenes (instances made in Edit mode are not saved with the scene), and it
    /// works on objects that have never been enabled. The TMP SDF shaders only draw the outline
    /// when the OUTLINE_ON keyword is on, which the presets enable.
    /// </summary>
    static void ApplyOutline(TMP_Text text, float outline, float dilate = 0f)
    {
        if (text.font == null)
            return;

        Material preset = FontPreset(text.font, outline, dilate);
        if (preset != null && text.fontSharedMaterial != preset)
            text.fontSharedMaterial = preset;
    }

    public const string FontMaterialFolder = "UI/FontMaterials/";
    static readonly System.Collections.Generic.Dictionary<string, Material> presets =
        new System.Collections.Generic.Dictionary<string, Material>();

    /// <summary>Name of the shared material for an outline width / face dilate pair.</summary>
    public static string PresetName(float outline, float dilate)
    {
        return "Label_O" + Mathf.RoundToInt(outline * 100f).ToString("00") +
               "_D" + Mathf.RoundToInt(dilate * 100f).ToString("00");
    }

    public static Material FontPreset(TMP_FontAsset font, float outline, float dilate)
    {
        if (font == null || font.material == null)
            return null;

        string name = PresetName(outline, dilate);
        Material mat;
        if (presets.TryGetValue(name, out mat) && mat != null)
            return mat;

        mat = Resources.Load<Material>(FontMaterialFolder + name);

        if (mat == null)
        {
            mat = new Material(font.material);
            mat.name = name;
            ConfigurePreset(mat, outline, dilate);
#if UNITY_EDITOR
            // Saved as an asset so scenes baked in Edit mode keep the reference.
            if (!Application.isPlaying)
            {
                const string dir = "Assets/Resources/UI/FontMaterials";
                if (!System.IO.Directory.Exists(dir))
                    System.IO.Directory.CreateDirectory(dir);
                UnityEditor.AssetDatabase.CreateAsset(mat, dir + "/" + name + ".mat");
            }
#endif
        }

        presets[name] = mat;
        return mat;
    }

    public static void ConfigurePreset(Material mat, float outline, float dilate)
    {
        if (outline > 0f) mat.EnableKeyword("OUTLINE_ON");
        else mat.DisableKeyword("OUTLINE_ON");

        if (mat.HasProperty("_OutlineWidth")) mat.SetFloat("_OutlineWidth", outline);
        if (mat.HasProperty("_OutlineColor")) mat.SetColor("_OutlineColor", (Color)DeepBrown);
        if (mat.HasProperty("_FaceDilate")) mat.SetFloat("_FaceDilate", dilate);
        ShaderUtilities.GetShaderPropertyIDs();
        ShaderUtilities.UpdateShaderRatios(mat);
    }

    // ---------- Edit-mode safe helpers (scene baking) ----------

    /// <summary>Destroy that also works while building in Edit mode.</summary>
    public static void DestroySafe(Object obj)
    {
        if (obj == null) return;
        if (Application.isPlaying) Object.Destroy(obj);
        else Object.DestroyImmediate(obj);
    }

    /// <summary>
    /// Code listeners (AddListener) are never saved with a scene, so every builder re-wires
    /// its buttons through this at runtime. Clears runtime listeners only; persistent ones set
    /// in the scene (JUMP, PlayAgainButton, ...) are untouched. Keeps the click sound first.
    /// </summary>
    public static void Wire(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(AudioManager.PlayButtonAction);
        if (action != null)
            button.onClick.AddListener(action);
    }

    /// <summary>Direct child image by name, created once, always restyled.</summary>
    public static Image EnsureImage(Transform parent, string name, UIKitStyle kit)
    {
        Transform t = parent.Find(name);
        Image img = t != null ? t.GetComponent<Image>() : null;
        if (img == null) img = CreateImage(parent, name, kit);
        return StylePanel(img, kit);
    }

    /// <summary>Direct child label by name, created once, always restyled.</summary>
    public static TMP_Text EnsureText(Transform parent, string name, string content, float size, Color32 color, float outline = 0.14f)
    {
        Transform t = parent.Find(name);
        TMP_Text text = t != null ? t.GetComponent<TMP_Text>() : null;
        if (text == null) text = CreateText(parent, name, content, size, color, outline);
        text.text = content;
        return StyleLabel(text, size, color, outline);
    }

    /// <summary>Direct child themed button by name: created once, restyled and re-wired every time.</summary>
    public static Button EnsureButton(Transform parent, string name, UIKitStyle kit, string label,
                                      float fontSize, UnityEngine.Events.UnityAction onClick)
    {
        Transform t = parent.Find(name);
        Button button = t != null ? t.GetComponent<Button>() : null;
        if (button == null)
            return CreateButton(parent, name, kit, label, fontSize, onClick);

        StyleButton(button, kit, label);
        Wire(button, onClick);
        TMP_Text text = button.GetComponentInChildren<TMP_Text>(true);
        if (text != null)
            StyleLabel(text, fontSize, GetTextColor(kit), 0.1f);
        return button;
    }

    public static Button EnsureIconButton(Transform parent, string name, string iconPath,
                                          UnityEngine.Events.UnityAction onClick)
    {
        Transform t = parent.Find(name);
        Button button = t != null ? t.GetComponent<Button>() : null;
        if (button == null)
            return CreateIconButton(parent, name, iconPath, onClick);

        StyleButton(button, UIKitStyle.Arrow, null);
        Wire(button, onClick);
        return button;
    }

    /// <summary>Finds a direct or nested child by name (inactive included).</summary>
    public static Transform FindDeep(Transform parent, string name)
    {
        if (parent == null) return null;
        foreach (Transform t in parent.GetComponentsInChildren<Transform>(true))
            if (t.name == name && t != parent)
                return t;
        return null;
    }

    /// <summary>
    /// Texts carried over from the original scenes can arrive with a null font asset,
    /// which makes TMP throw when outlineWidth is touched. Fall back to the project default.
    /// </summary>
    static void EnsureFontAsset(TMP_Text text)
    {
        if (text.font != null && text.fontSharedMaterial != null) return;

        TMP_FontAsset fallback = TMP_Settings.defaultFontAsset;
        if (fallback != null)
            text.font = fallback;
    }

    // ---------- Layout / creation helpers ----------
    public static RectTransform CreateUI(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    public static void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    public static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    public static Image CreateImage(Transform parent, string name, UIKitStyle kit)
    {
        RectTransform rt = CreateUI(name, parent);
        Image img = rt.gameObject.AddComponent<Image>();
        StylePanel(img, kit);
        return img;
    }

    public static Image CreateSpriteImage(Transform parent, string name, Sprite sprite)
    {
        RectTransform rt = CreateUI(name, parent);
        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = Color.white;
        img.raycastTarget = false;
        img.preserveAspect = true;
        return img;
    }

    public static TMP_Text CreateText(Transform parent, string name, string content, float size, Color32 color, float outline = 0.14f)
    {
        RectTransform rt = CreateUI(name, parent);
        var text = rt.gameObject.AddComponent<TextMeshProUGUI>();
        text.text = content;
        StyleLabel(text, size, color, outline);
        return text;
    }

    /// <summary>Full-screen background art placed behind every other Canvas element.</summary>
    public static Image CreateBackground(Transform canvas, Sprite sprite)
    {
        RectTransform rt = CreateUI("BackgroundArt", canvas);
        rt.SetAsFirstSibling();

        Image img = rt.gameObject.AddComponent<Image>();
        img.sprite = sprite;
        img.color = Color.white;
        img.raycastTarget = false;
        img.preserveAspect = false;
        Stretch(rt);
        return img;
    }

    /// <summary>
    /// Makes a Canvas background image cover the whole canvas at any aspect ratio without
    /// stretching: an EnvelopeParent fitter keeps the art's proportions and crops the overflow.
    /// </summary>
    public static void FitCover(Image img)
    {
        if (img == null || img.sprite == null) return;

        Rect r = img.sprite.rect;
        img.preserveAspect = false;
        Place(img.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, Reference);

        AspectRatioFitter fitter = img.GetComponent<AspectRatioFitter>();
        if (fitter == null)
            fitter = img.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = r.width / r.height;
    }

    /// <summary>Creates a themed, clickable button with a centred label.</summary>
    public static Button CreateButton(Transform parent, string name, UIKitStyle kit, string label,
                                      float fontSize, UnityEngine.Events.UnityAction onClick)
    {
        Image img = CreateImage(parent, name, kit);
        Button button = img.gameObject.AddComponent<Button>();
        button.targetGraphic = img;

        if (!string.IsNullOrEmpty(label))
            CreateText(img.transform, "Label", label, fontSize, GetTextColor(kit), 0.1f);

        StyleButton(button, kit, label);
        Wire(button, onClick);

        TMP_Text text = button.GetComponentInChildren<TMP_Text>(true);
        if (text != null)
            StyleLabel(text, fontSize, GetTextColor(kit), 0.1f);

        return button;
    }

    /// <summary>Round wooden button showing an icon sprite (pause, settings).</summary>
    public static Button CreateIconButton(Transform parent, string name, string iconPath,
                                          UnityEngine.Events.UnityAction onClick)
    {
        Button button = CreateButton(parent, name, UIKitStyle.Arrow, null, 0f, onClick);

        Sprite icon = LoadSprite(iconPath);
        if (icon != null)
        {
            Image iconImage = CreateSpriteImage(button.transform, "Icon", icon);
            iconImage.rectTransform.anchorMin = new Vector2(0.2f, 0.24f);
            iconImage.rectTransform.anchorMax = new Vector2(0.8f, 0.86f);
            iconImage.rectTransform.offsetMin = Vector2.zero;
            iconImage.rectTransform.offsetMax = Vector2.zero;
        }

        return button;
    }

    /// <summary>
    /// Full-screen dim used behind modal cards. It catches touches so nothing underneath
    /// (JUMP, arrows, menu buttons) can be pressed while the card is open.
    /// </summary>
    public static GameObject CreateScrim(Transform canvas, string name)
    {
        Transform existing = canvas.Find(name);
        if (existing != null)
            return existing.gameObject;

        RectTransform rt = CreateUI(name, canvas);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = new Color(0.08f, 0.05f, 0.03f, 0.55f);
        img.raycastTarget = true;
        Stretch(rt);
        rt.gameObject.SetActive(false);
        return rt.gameObject;
    }

    /// <summary>Shows a modal card with its scrim directly behind it, above everything else.</summary>
    public static void ShowModal(GameObject scrim, GameObject card)
    {
        if (card == null) return;

        if (scrim != null)
        {
            scrim.transform.SetAsLastSibling();
            scrim.SetActive(true);
        }

        card.transform.SetAsLastSibling();
        card.SetActive(true);
    }

    public static void HideModal(GameObject scrim, GameObject card)
    {
        if (card != null) card.SetActive(false);
        if (scrim != null) scrim.SetActive(false);
    }

    public static Sprite LoadSprite(string resourcePath)
    {
        Sprite s = Resources.Load<Sprite>(resourcePath);
        if (s == null)
        {
            // Sprite sheets are imported as Multiple, so grab the first sub-sprite.
            Sprite[] all = Resources.LoadAll<Sprite>(resourcePath);
            if (all != null && all.Length > 0)
                s = all[0];
        }

        if (s == null)
            Debug.LogWarning("[UITheme] Missing sprite at Resources/" + resourcePath);
        return s;
    }

    /// <summary>Landscape reference resolution of every canvas (the game is landscape only).</summary>
    public static readonly Vector2 Reference = new Vector2(1920f, 1080f);

    /// <summary>
    /// Ensures a CanvasScaler built on the 1920x1080 landscape reference.
    /// Expand mode guarantees the canvas is at least 1920 wide AND 1080 tall, so on wide
    /// phones (19.5:9, 20:9) the canvas just gets wider (corner-anchored controls move out,
    /// centred cards keep their size) and on 4:3 / 16:10 tablets it gets taller - nothing
    /// is ever clipped or stretched.
    /// </summary>
    public static void EnsureCanvasScale(Canvas canvas)
    {
        if (canvas == null) return;
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = Reference;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
    }

    /// <summary>
    /// Size of the canvas (in reference units) for a screen of the given aspect ratio under the
    /// Expand rule above. Edit mode has no real screen, so callers pass the reference aspect.
    /// </summary>
    public static Vector2 CanvasSizeFor(float aspect)
    {
        float refAspect = Reference.x / Reference.y;
        return aspect >= refAspect ? new Vector2(Reference.y * aspect, Reference.y)
                                   : new Vector2(Reference.x, Reference.x / Mathf.Max(0.01f, aspect));
    }
}
