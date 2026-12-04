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

    /// <summary>Adds the MUSIC and SOUND FX rows to a card, centred at the given y offsets.</summary>
    public static void BuildVolumeRows(Transform card, float musicY, float sfxY)
    {
        BuildRow(card, "MusicRow", "MUSIC", musicY,
                 () => AudioManager.MusicVolume, AudioManager.SetMusicVolume);
        BuildRow(card, "SfxRow", "SOUND FX", sfxY,
                 () => AudioManager.SfxVolume, AudioManager.SetSfxVolume);
    }

    static void BuildRow(Transform card, string rowName, string label, float y,
                         Func<float> get, Action<float> set)
    {
        // Idempotent: a row saved in the scene is restyled and its buttons re-wired
        // (code listeners are never saved with a scene).
        Image row = UITheme.EnsureImage(card, rowName, UIKitStyle.Pill);
        UITheme.Place(row.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(820f, 150f));

        TMP_Text name = UITheme.EnsureText(row.transform, "Name", label, 46f, UITheme.DeepBrown, 0.04f);
        UITheme.Place(name.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-215f, 4f), new Vector2(340f, 110f));
        name.alignment = TextAlignmentOptions.Left;

        TMP_Text value = UITheme.EnsureText(row.transform, "Value", "", 46f, UITheme.DeepBrown, 0.04f);
        UITheme.Place(value.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(205f, 4f), new Vector2(150f, 110f));

        Action refresh = () =>
        {
            if (value == null) return;
            int percent = Mathf.RoundToInt(get() * 100f);
            // Text, not just colour, tells the player the channel is muted.
            value.text = percent <= 0 ? "OFF" : percent + "%";
        };

        Button minus = UITheme.EnsureButton(row.transform, "Minus", UIKitStyle.Arrow, "-", 70f,
            () => { set(Snap(get() - Step)); refresh(); });
        UITheme.Place(minus.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(65f, 4f), new Vector2(120f, 120f));

        Button plus = UITheme.EnsureButton(row.transform, "Plus", UIKitStyle.Arrow, "+", 70f,
            () => { set(Snap(get() + Step)); refresh(); });
        UITheme.Place(plus.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(345f, 4f), new Vector2(120f, 120f));

        refresh();
    }

    static float Snap(float v)
    {
        return Mathf.Clamp01(Mathf.Round(v / Step) * Step);
    }
}
