using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the volume controls shared by the main-menu Settings card and the in-game Pause card.
/// Each row is "LABEL   [-]  70%  [+]" with big touch targets; values go straight to
/// AudioManager, which applies and saves them.
/// </summary>
public static class SettingsUI
{
    public const float Step = 0.1f;

    /// <summary>Adds the MUSIC and SOUND FX rows to a card, centred at (x, y), each <paramref name="width"/> wide.</summary>
    public static void BuildVolumeRows(Transform card, float musicY, float sfxY, float x = 0f, float width = 820f)
    {
        BuildRow(card, "MusicRow", "MUSIC", new Vector2(x, musicY), width,
                 () => AudioManager.MusicVolume, AudioManager.SetMusicVolume);
        BuildRow(card, "SfxRow", "SOUND FX", new Vector2(x, sfxY), width,
                 () => AudioManager.SfxVolume, AudioManager.SetSfxVolume);
    }

    static void BuildRow(Transform card, string rowName, string label, Vector2 at, float width,
                         Func<float> get, Action<float> set)
    {
        // Idempotent: a row saved in the scene is restyled and its buttons re-wired
        // (code listeners are never saved with a scene).
        // Layout from the right edge: [+] 120, value 120, [-] 120, the name fills the rest.
        float half = width * 0.5f;
        float plusX = half - 75f;
        float valueX = plusX - 125f;
        float minusX = valueX - 125f;
        float nameLeft = -half + 36f;
        float nameRight = minusX - 70f;

        Image row = UITheme.EnsureImage(card, rowName, UIKitStyle.Pill);
        UITheme.Place(row.rectTransform, new Vector2(0.5f, 0.5f), at, new Vector2(width, 150f));

        TMP_Text name = UITheme.EnsureText(row.transform, "Name", label, 46f, UITheme.DeepBrown, 0.04f);
        UITheme.Place(name.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((nameLeft + nameRight) * 0.5f, 4f),
                      new Vector2(nameRight - nameLeft, 110f));
        name.alignment = TextAlignmentOptions.Left;
        name.textWrappingMode = TextWrappingModes.NoWrap;
        name.enableAutoSizing = true;
        name.fontSizeMin = 30f;
        name.fontSizeMax = 46f;

        TMP_Text value = UITheme.EnsureText(row.transform, "Value", "", 46f, UITheme.DeepBrown, 0.04f);
        UITheme.Place(value.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(valueX, 4f), new Vector2(130f, 110f));

        Action refresh = () =>
        {
            if (value == null) return;
            int percent = Mathf.RoundToInt(get() * 100f);
            // Text, not just colour, tells the player the channel is muted.
            value.text = percent <= 0 ? "OFF" : percent + "%";
        };

        Button minus = UITheme.EnsureButton(row.transform, "Minus", UIKitStyle.Arrow, "-", 70f,
            () => { set(Snap(get() - Step)); refresh(); });
        UITheme.Place(minus.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(minusX, 4f), new Vector2(120f, 120f));

        Button plus = UITheme.EnsureButton(row.transform, "Plus", UIKitStyle.Arrow, "+", 70f,
            () => { set(Snap(get() + Step)); refresh(); });
        UITheme.Place(plus.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(plusX, 4f), new Vector2(120f, 120f));

        refresh();
    }

    static float Snap(float v)
    {
        return Mathf.Clamp01(Mathf.Round(v / Step) * Step);
    }
}
