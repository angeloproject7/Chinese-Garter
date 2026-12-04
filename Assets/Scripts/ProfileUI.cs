using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Main-menu UI for the local player profile (PT5) and the Credits card (PT7).
///
///   ProfileChip  (top-left, in SafeArea)  name + best score; tap = open the PLAYER card
///   ProfilePanel (modal card)             name entry + SAVE, stats, status/error line, RESET (tap twice), DONE
///   CreditsPanel (modal card)             text from Resources/Credits.txt, DONE
///
/// Built by MainMenu.ApplyTheme (idempotent, Edit-mode safe: find before create, re-wire at runtime).
/// All data comes from PlayerProfile; this class only shows it and forwards the player's actions.
/// </summary>
[DisallowMultipleComponent]
public class ProfileUI : MonoBehaviour
{
    public const string CreditsResource = "Credits";

    GameObject profileScrim, profilePanel, creditsScrim, creditsPanel;
    TMP_Text chipName, chipBest, stats, message, resetLabel;
    TMP_InputField nameInput;
    float resetArmedUntil = -1f;

    public bool IsOpen
    {
        get { return (profilePanel != null && profilePanel.activeSelf) || (creditsPanel != null && creditsPanel.activeSelf); }
    }

    /// <summary>Finds or creates every piece; safe to call repeatedly and in Edit mode.</summary>
    public void Build(Canvas canvas, RectTransform safeArea)
    {
        BuildChip(safeArea);
        BuildProfileCard(canvas.transform);
        BuildCreditsCard(canvas.transform);

        if (!Application.isPlaying)
        {
            profilePanel.SetActive(false); profileScrim.SetActive(false);
            creditsPanel.SetActive(false); creditsScrim.SetActive(false);
        }
        Refresh();
    }

    void OnEnable() { PlayerProfile.Changed += Refresh; }
    void OnDisable() { PlayerProfile.Changed -= Refresh; }

    void Update()
    {
        if (resetArmedUntil > 0f && Time.unscaledTime > resetArmedUntil)
        {
            resetArmedUntil = -1f;
            if (resetLabel != null) resetLabel.text = "RESET PROFILE";
        }
    }

    // ------------------------------------------------------------------
    void BuildChip(RectTransform safeArea)
    {
        Transform t = safeArea.Find("ProfileChip");
        Button chip = t != null ? t.GetComponent<Button>() : null;
        if (chip == null)
        {
            Image img = UITheme.CreateImage(safeArea, "ProfileChip", UIKitStyle.ChipDark);
            chip = img.gameObject.AddComponent<Button>();
            chip.targetGraphic = img;
        }
        UITheme.StyleButton(chip, UIKitStyle.ChipDark, null);
        UITheme.Wire(chip, ShowProfile);
        UITheme.Place(chip.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(245f, -95f), new Vector2(420f, 140f));

        chipName = UITheme.EnsureText(chip.transform, "Name", PlayerProfile.DefaultName, 44f, UITheme.Yellow, 0f);
        UITheme.Place(chipName.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 24f), new Vector2(380f, 60f));
        UITheme.StyleLabelNoOutline(chipName, 44f, UITheme.Yellow);
        chipName.enableAutoSizing = true; chipName.fontSizeMin = 26f; chipName.fontSizeMax = 44f;

        chipBest = UITheme.EnsureText(chip.transform, "Best", "BEST -", 32f, UITheme.CreamSoft, 0f);
        UITheme.Place(chipBest.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -30f), new Vector2(380f, 46f));
        UITheme.StyleLabelNoOutline(chipBest, 32f, UITheme.CreamSoft);
    }

    void BuildProfileCard(Transform canvas)
    {
        profileScrim = UITheme.CreateScrim(canvas, "ProfileScrim");
        Image panel = UITheme.EnsureImage(canvas, "ProfilePanel", UIKitStyle.Panel);
        panel.raycastTarget = true;
        UITheme.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(940f, 1400f));
        profilePanel = panel.gameObject;
        bool wasOpen = profilePanel.activeSelf && Application.isPlaying;
        Transform p = profilePanel.transform;

        TMP_Text title = UITheme.EnsureText(p, "Title", "PLAYER", 96f, UITheme.Orange, 0.2f);
        UITheme.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -140f), new Vector2(860f, 150f));
        UITheme.StyleTitle(title, 96f, UITheme.Orange);

        TMP_Text nameLabel = UITheme.EnsureText(p, "NameLabel", "YOUR NAME", 40f, UITheme.Brown, 0f);
        UITheme.Place(nameLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 400f), new Vector2(760f, 56f));
        UITheme.StyleLabelNoOutline(nameLabel, 40f, UITheme.Brown);

        nameInput = EnsureInput(p, "NameInput");
        UITheme.Place((RectTransform)nameInput.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, 310f), new Vector2(760f, 130f));

        Button save = UITheme.EnsureButton(p, "SaveNameButton", UIKitStyle.Primary, "SAVE NAME", 52f, SaveName);
        UITheme.Place(save.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0f, 160f), new Vector2(520f, 140f));

        Image statsBg = UITheme.EnsureImage(p, "StatsBox", UIKitStyle.Pill);
        UITheme.Place(statsBg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -40f), new Vector2(820f, 220f));
        stats = UITheme.EnsureText(statsBg.transform, "Stats", "", 40f, UITheme.DeepBrown, 0f);
        UITheme.Place(stats.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(760f, 200f));
        UITheme.StyleLabelNoOutline(stats, 40f, UITheme.DeepBrown);
        stats.lineSpacing = -6f;

        message = UITheme.EnsureText(p, "Message", "", 34f, UITheme.Red, 0f);
        UITheme.Place(message.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -205f), new Vector2(840f, 100f));
        UITheme.StyleLabelNoOutline(message, 34f, UITheme.Red);
        message.enableAutoSizing = true; message.fontSizeMin = 24f; message.fontSizeMax = 34f;

        Button reset = UITheme.EnsureButton(p, "ResetProfileButton", UIKitStyle.Secondary, "RESET PROFILE", 44f, ResetPressed);
        UITheme.Place(reset.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0f, -340f), new Vector2(600f, 130f));
        resetLabel = reset.GetComponentInChildren<TMP_Text>(true);

        TMP_Text note = UITheme.EnsureText(p, "Note", "Saved only on this device. No account, no internet.", 30f, UITheme.Brown, 0f);
        UITheme.Place(note.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -445f), new Vector2(840f, 50f));
        UITheme.StyleLabelNoOutline(note, 30f, UITheme.Brown);

        Button done = UITheme.EnsureButton(p, "DoneButton", UIKitStyle.Secondary, "DONE", 66f, HideProfile);
        UITheme.Place(done.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0f, 120f), new Vector2(520f, 150f));

        profilePanel.SetActive(wasOpen);
    }

    void BuildCreditsCard(Transform canvas)
    {
        creditsScrim = UITheme.CreateScrim(canvas, "CreditsScrim");
        Image panel = UITheme.EnsureImage(canvas, "CreditsPanel", UIKitStyle.Panel);
        panel.raycastTarget = true;
        UITheme.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(960f, 1560f));
        creditsPanel = panel.gameObject;
        bool wasOpen = creditsPanel.activeSelf && Application.isPlaying;
        Transform p = creditsPanel.transform;

        TMP_Text title = UITheme.EnsureText(p, "Title", "CREDITS", 96f, UITheme.Orange, 0.2f);
        UITheme.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -130f), new Vector2(860f, 150f));
        UITheme.StyleTitle(title, 96f, UITheme.Orange);

        TextAsset credits = Resources.Load<TextAsset>(CreditsResource);
        string body = credits != null ? credits.text : "Credits file missing (Resources/Credits.txt).";
        TMP_Text text = UITheme.EnsureText(p, "Body", body, 30f, UITheme.DeepBrown, 0f);
        UITheme.Place(text.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(840f, 1120f));
        UITheme.StyleLabelNoOutline(text, 30f, UITheme.DeepBrown);
        text.alignment = TextAlignmentOptions.Top;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.enableAutoSizing = true; text.fontSizeMin = 18f; text.fontSizeMax = 30f;
        text.richText = true;

        Button done = UITheme.EnsureButton(p, "DoneButton", UIKitStyle.Secondary, "DONE", 66f, HideCredits);
        UITheme.Place(done.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(520f, 150f));

        creditsPanel.SetActive(wasOpen);
    }

    TMP_InputField EnsureInput(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        TMP_InputField input = t != null ? t.GetComponent<TMP_InputField>() : null;
        if (input == null)
        {
            GameObject go = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
            go.name = name;
            go.transform.SetParent(parent, false);
            input = go.GetComponent<TMP_InputField>();
        }

        Image bg = input.GetComponent<Image>();
        UITheme.StylePanel(bg, UIKitStyle.Pill);
        input.characterLimit = PlayerProfile.MaxNameLength;
        input.lineType = TMP_InputField.LineType.SingleLine;
        input.contentType = TMP_InputField.ContentType.Standard;
        input.characterValidation = TMP_InputField.CharacterValidation.None;

        foreach (TMP_Text label in input.GetComponentsInChildren<TMP_Text>(true))
        {
            bool placeholder = label.gameObject.name == "Placeholder";
            UITheme.StyleLabelNoOutline(label, 52f, placeholder ? UITheme.Brown : UITheme.DeepBrown);
            label.alignment = TextAlignmentOptions.Center;
            if (placeholder)
            {
                label.text = "TYPE A NICKNAME";
                label.fontStyle = FontStyles.Normal;
                label.alpha = 0.55f;
            }
        }
        input.pointSize = 52f;
        RectTransform area = input.textViewport;
        if (area != null)
        {
            area.anchorMin = Vector2.zero; area.anchorMax = Vector2.one;
            area.offsetMin = new Vector2(30f, 10f); area.offsetMax = new Vector2(-30f, -10f);
        }

        // Upper-case and filter as the player types (the same rule PlayerProfile.ValidateName applies).
        input.onValidateInput = (string current, int index, char c) =>
        {
            c = char.ToUpperInvariant(c);
            bool ok = (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == ' ' || c == '-' || c == '_' || c == '.';
            return ok ? c : '\0';
        };
        return input;
    }

    // ------------------------------------------------------------------
    public void ShowProfile()
    {
        if (profilePanel == null) return;
        if (nameInput != null) nameInput.text = PlayerProfile.Current.displayName;
        resetArmedUntil = -1f;
        if (resetLabel != null) resetLabel.text = "RESET PROFILE";
        // Show what happened when the profile was loaded (e.g. corrupted data was replaced).
        if (message != null)
            message.text = PlayerProfile.Status == PlayerProfile.LoadStatus.Corrupted ||
                           PlayerProfile.Status == PlayerProfile.LoadStatus.Repaired ? PlayerProfile.LastMessage : "";
        Refresh();
        UITheme.ShowModal(profileScrim, profilePanel);
        Debug.Log("[ProfileUI] Profile card shown");
    }

    public void HideProfile()
    {
        UITheme.HideModal(profileScrim, profilePanel);
    }

    public void ShowCredits()
    {
        if (creditsPanel == null) return;
        UITheme.ShowModal(creditsScrim, creditsPanel);
        Debug.Log("[ProfileUI] Credits card shown");
    }

    public void HideCredits()
    {
        UITheme.HideModal(creditsScrim, creditsPanel);
    }

    /// <summary>Back button: closes the top card. True if one was open.</summary>
    public bool CloseTop()
    {
        if (creditsPanel != null && creditsPanel.activeSelf) { HideCredits(); return true; }
        if (profilePanel != null && profilePanel.activeSelf) { HideProfile(); return true; }
        return false;
    }

    void SaveName()
    {
        PlayerProfile.Result r = PlayerProfile.SetDisplayName(nameInput != null ? nameInput.text : "");
        if (message != null)
        {
            message.color = r.Ok ? (Color)UITheme.Green : (Color)UITheme.Red;
            message.text = r.Message;
        }
        if (r.Ok && nameInput != null)
            nameInput.text = r.Value;
    }

    void ResetPressed()
    {
        // Two taps: the first arms the reset for 3 seconds, the second deletes the profile.
        if (resetArmedUntil < 0f)
        {
            resetArmedUntil = Time.unscaledTime + 3f;
            if (resetLabel != null) resetLabel.text = "TAP AGAIN TO RESET";
            if (message != null) { message.color = UITheme.Red; message.text = "This deletes your name and best scores."; }
            return;
        }

        resetArmedUntil = -1f;
        PlayerProfile.ResetProfile();
        if (resetLabel != null) resetLabel.text = "RESET PROFILE";
        if (nameInput != null) nameInput.text = PlayerProfile.Current.displayName;
        if (message != null) { message.color = UITheme.Green; message.text = PlayerProfile.LastMessage; }
    }

    void Refresh()
    {
        if (!Application.isPlaying)
        {
            // Edit mode: never touch PlayerPrefs from the scene builder.
            if (chipName != null) chipName.text = PlayerProfile.DefaultName;
            if (chipBest != null) chipBest.text = "BEST -";
            if (stats != null) stats.text = "BEST SCORE  -\nHIGHEST ROUND  0\nGAMES  0   WINS  0";
            return;
        }

        PlayerProfile.Data d = PlayerProfile.Current;
        if (chipName != null) chipName.text = d.displayName;
        if (chipBest != null) chipBest.text = "BEST " + (d.bestScore > 0 ? d.bestScore.ToString() : "-");
        if (stats != null)
        {
            string diff = string.IsNullOrEmpty(d.bestDifficulty) ? "" : " (" + d.bestDifficulty.ToUpperInvariant() + ")";
            stats.text = "BEST SCORE  " + (d.bestScore > 0 ? d.bestScore + diff : "-") +
                         "\nHIGHEST ROUND  " + d.highestRound +
                         "\nGAMES  " + d.gamesPlayed + "   WINS  " + d.wins;
        }
    }
}
