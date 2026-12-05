using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Main menu rebuilt to the illustrated reference sheet: playground backdrop,
/// big two-line logo over a red subtitle ribbon, hero boy, chunky yellow PLAY /
/// wooden HOW TO PLAY buttons, difficulty picker, the three-step how-to card and
/// a settings card (music / sound volume).
///
/// Scene wiring kept from the original project:
///   StartButton -> StartGame, HowToPlayButton -> ShowHowToPlay, BackButton -> HideHowToPlay.
///
/// ApplyTheme() is idempotent and Edit-mode safe: Tools > Chinese Garter > Bake Scenes runs it
/// and saves MainMenu.unity, so the editor shows the same menu as Play mode. At runtime Start()
/// runs it again (restyle only) and re-wires the code listeners a saved scene cannot keep.
/// </summary>
public class MainMenu : MonoBehaviour
{
    public GameObject howToPlayPanel;

    private Canvas canvas;
    private RectTransform safeArea;
    private GameObject howToScrim;
    private GameObject settingsScrim;
    private GameObject settingsPanel;
    private bool loading;
    private TMP_Text settingsTitle;
    private ProfileUI profileUI;

    private void Start()
    {
        ApplyTheme();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (!IsModalOpen())
            {
                Debug.Log("[MainMenu] Enter pressed - starting game");
                StartGame();
            }
        }

        // Android back button: close whichever card is open.
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (profileUI != null && profileUI.CloseTop())
                return;
            if (settingsPanel != null && settingsPanel.activeSelf)
                HideSettings();
            else if (howToPlayPanel != null && howToPlayPanel.activeSelf)
                HideHowToPlay();
        }
    }

    private bool IsModalOpen()
    {
        return (profileUI != null && profileUI.IsOpen) ||
               (settingsPanel != null && settingsPanel.activeSelf) ||
               (howToPlayPanel != null && howToPlayPanel.activeSelf);
    }

    public void ApplyTheme()
    {
        canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[MainMenu] No Canvas found - menu theme not applied");
            return;
        }

        UITheme.EnsureCanvasScale(canvas);
        safeArea = SafeAreaFitter.Ensure(canvas);

        BuildBackground();
        BuildTitle();
        BuildHero();
        StyleMenuButtons();
        BuildDifficultyRow();
        BuildSettings();
        StyleHowToPlayPanel();

        // Local player profile chip + card and the Credits card (PT5 / PT7).
        profileUI = GetComponent<ProfileUI>();
        if (profileUI == null)
            profileUI = gameObject.AddComponent<ProfileUI>();
        profileUI.Build(canvas, safeArea);

        if (!Application.isPlaying)
        {
            // Saved scene state: every card closed.
            if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
            if (howToScrim != null) howToScrim.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (settingsScrim != null) settingsScrim.SetActive(false);
        }

        Debug.Log("[MainMenu] Illustrated reference menu built");
        UITheme.LogApplied("MainMenu");
    }

    // ---------- Background ----------
    private void BuildBackground()
    {
        Image flat = FindImage("Background");
        if (flat != null)
            flat.enabled = false; // replaced by the illustrated playground backdrop

        Image art = FindChildImage(canvas.transform, "BackgroundArt");
        if (art == null)
        {
            // Landscape backdrop: the painting next to its mirror image (never stretched).
            Sprite sprite = UITheme.LoadSprite("Art/BG_Menu_Wide");
            if (sprite == null)
                sprite = UITheme.LoadSprite("Art/BG_Menu");
            if (sprite == null)
                return;
            art = UITheme.CreateBackground(canvas.transform, sprite);
        }

        Sprite wide = UITheme.LoadSprite("Art/BG_Menu_Wide");
        if (wide != null && art.sprite != wide)
            art.sprite = wide;

        UITheme.FitCover(art);
        art.transform.SetAsFirstSibling();
    }

    // Landscape layout: logo, ribbon, difficulty, PLAY and HOW TO PLAY in a left column;
    // the hero scene (holders, band, boy) on the right; profile chip / gear in the top corners.
    const float LeftColumnX = -470f;
    const float HeroX = 470f;

    // ---------- Title + subtitle ribbon ----------
    private void BuildTitle()
    {
        TMP_Text title = FindText("TitleText");
        if (title == null)
        {
            Debug.LogWarning("[MainMenu] TitleText missing - creating one");
            title = UITheme.CreateText(safeArea, "TitleText", "CHINESE\nGARTER", 170f, UITheme.Yellow);
        }

        title.transform.SetParent(safeArea, false);
        title.text = "CHINESE\nGARTER";
        title.gameObject.SetActive(true);
        UITheme.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(LeftColumnX, -225f), new Vector2(880f, 340f));
        UITheme.StyleTitle(title, 150f, UITheme.Yellow, 0.22f, 0.32f);
        title.lineSpacing = -34f;

        Image ribbon = FindChildImage(safeArea, "TitleRibbon");
        if (ribbon == null)
            ribbon = UITheme.CreateImage(safeArea, "TitleRibbon", UIKitStyle.Ribbon);

        UITheme.Place(ribbon.rectTransform, new Vector2(0.5f, 1f), new Vector2(LeftColumnX, -450f), new Vector2(820f, 104f));

        TMP_Text ribbonText = FindChildText(ribbon.transform, "RibbonText");
        if (ribbonText == null)
            ribbonText = UITheme.CreateText(ribbon.transform, "RibbonText", "A PLAYGROUND JUMP CHALLENGE", 38f, UITheme.CreamSoft);

        ribbonText.text = "A PLAYGROUND JUMP CHALLENGE";
        UITheme.Place(ribbonText.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(780f, 90f));
        UITheme.StyleLabel(ribbonText, 36f, UITheme.CreamSoft, 0.1f);
    }

    // ---------- Hero: the elastic held by two kids, the player ready in front ----------
    private void BuildHero()
    {
        RectTransform group = EnsureRect(safeArea, "HeroGroup");
        // Right half, standing on the playground's dirt yard; clear of the left column.
        UITheme.Place(group, new Vector2(0.5f, 0.5f), new Vector2(HeroX, -40f), new Vector2(900f, 760f));
        group.SetSiblingIndex(Mathf.Min(1, group.parent.childCount - 1));

        BuildGarterScene(group, 520f, 285f, -300f, 540f, "UI/Icons/Boy_Idle", false);
    }

    /// <summary>
    /// Two holders (Holder_Full, the right one mirrored), the red band between their fists and
    /// the boy. groundY is the feet line inside the container. With jumping = true the boy
    /// floats just above the band (How To Play step 3); otherwise he stands in front of it.
    /// </summary>
    public static void BuildGarterScene(RectTransform group, float holderHeight, float holderX,
                                        float groundY, float boyHeight, string boyPath, bool jumping)
    {
        // Holder_Full / Boy_* share a 1024x1536 canvas: measured feet and fist positions.
        const float holderFeet = 81f / 1536f;               // feet above the canvas bottom
        const float fistX = 900f / 1024f - 0.5f;            // fist, from the canvas centre
        const float fistY = 1f - 222f / 1536f;              // fist, from the canvas bottom
        const float boyFeetIdle = 48f / 1536f;
        const float boyFeetJump = 88f / 1536f;

        float holderWidth = holderHeight * 1024f / 1536f;
        float holderBottom = groundY - holderFeet * holderHeight;
        float handY = holderBottom + fistY * holderHeight;
        float handX = holderX - fistX * holderWidth;

        Sprite holder = UITheme.LoadSprite("Art/Holder_Full");

        Image band = EnsureChildImage(group, "HeroBand");
        UITheme.StylePanel(band, UIKitStyle.Band);
        UITheme.Place(band.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, handY),
                      new Vector2(handX * 2f + 20f, Mathf.Max(10f, holderHeight * 0.05f)));

        for (int side = 0; side < 2; side++)
        {
            Image img = EnsureChildImage(group, side == 0 ? "HolderLeft" : "HolderRight");
            img.sprite = holder;
            img.type = Image.Type.Simple;
            img.preserveAspect = true;
            img.raycastTarget = false;
            img.color = Color.white;
            float x = side == 0 ? -holderX : holderX;
            UITheme.Place(img.rectTransform, new Vector2(0.5f, 0.5f),
                          new Vector2(x, holderBottom + holderHeight * 0.5f), new Vector2(holderWidth, holderHeight));
            img.rectTransform.localScale = new Vector3(side == 0 ? 1f : -1f, 1f, 1f);
        }


        band.transform.SetSiblingIndex(0);

        Image boy = EnsureChildImage(group, "HeroBoy");
        boy.sprite = UITheme.LoadSprite(boyPath);
        boy.type = Image.Type.Simple;
        boy.preserveAspect = true;
        boy.raycastTarget = false;
        boy.color = Color.white;
        float feet = jumping ? handY + holderHeight * 0.06f : groundY;
        float bottom = feet - (jumping ? boyFeetJump : boyFeetIdle) * boyHeight;
        UITheme.Place(boy.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, bottom + boyHeight * 0.5f),
                      new Vector2(boyHeight * 1024f / 1536f, boyHeight));
        boy.rectTransform.localScale = Vector3.one;
        boy.transform.SetAsLastSibling();
    }

    private static RectTransform EnsureRect(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        if (t != null)
            return (RectTransform)t;
        return UITheme.CreateUI(name, parent);
    }

    private static Image EnsureChildImage(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        Image img = t != null ? t.GetComponent<Image>() : null;
        if (img == null)
        {
            RectTransform rt = t != null ? (RectTransform)t : UITheme.CreateUI(name, parent);
            img = rt.gameObject.AddComponent<Image>();
        }
        img.raycastTarget = false;
        return img;
    }

    // ---------- Buttons ----------
    private void StyleMenuButtons()
    {
        Button play = FindButton("StartButton");
        if (play != null)
        {
            play.transform.SetParent(safeArea, false);
            UITheme.StyleButton(play, UIKitStyle.Primary, "PLAY");
            UITheme.Place(play.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(LeftColumnX, 330f), new Vector2(620f, 180f));
            TMP_Text label = play.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                UITheme.StyleLabel(label, 92f, UITheme.DeepBrown);
                UITheme.Place(label.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600f, 180f));
            }
        }
        else
        {
            Debug.LogWarning("[MainMenu] StartButton not found");
        }

        Button howTo = FindButton("HowToPlayButton");
        if (howTo != null)
        {
            howTo.transform.SetParent(safeArea, false);
            UITheme.StyleButton(howTo, UIKitStyle.Secondary, "HOW TO PLAY");
            UITheme.Place(howTo.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(LeftColumnX, 150f), new Vector2(540f, 132f));
            TMP_Text label = howTo.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                UITheme.StyleLabel(label, 52f, UITheme.CreamSoft, 0.1f);
                UITheme.Place(label.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520f, 132f));
            }
        }
        else
        {
            Debug.LogWarning("[MainMenu] HowToPlayButton not found");
        }
    }

    // ---------- Difficulty picker ----------
    private void BuildDifficultyRow()
    {
        if (canvas == null)
            return;

        // Release 1.0.0: one fixed five-level game (the Normal settings: 5 rounds, 3 lives).
        // The old EASY / NORMAL / HARD picker is removed from the menu (and from saved scenes).
        Transform oldRow = safeArea.Find("DifficultyRow");
        if (oldRow != null)
            UITheme.DestroySafe(oldRow.gameObject);

        if (GameSession.Difficulty != GameDifficulty.Normal)
            GameSession.Select(GameDifficulty.Normal);
    }

    private Button CreateDifficultyButton(Transform parent, GameDifficulty difficulty, float x)
    {
        string objectName = "Difficulty_" + difficulty;
        Transform existing = parent.Find(objectName);
        Button button = existing != null ? existing.GetComponent<Button>() : null;

        if (button == null)
        {
            Image img = UITheme.CreateImage(parent, objectName, UIKitStyle.Pill);
            button = img.gameObject.AddComponent<Button>();
            button.targetGraphic = img;
            UITheme.CreateText(img.transform, "Label", difficulty.ToString().ToUpperInvariant(), 46f, UITheme.DeepBrown);
        }

        UITheme.StyleButton(button, UIKitStyle.Pill, difficulty.ToString().ToUpperInvariant());
        GameDifficulty captured = difficulty;
        UITheme.Wire(button, () => SelectDifficulty(captured));
        UITheme.Place(button.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(x, 0f), new Vector2(266f, 104f));

        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
        {
            UITheme.StyleLabel(label, 44f, UITheme.DeepBrown);
            UITheme.Place(label.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(236f, 104f));
        }

        return button;
    }

    public void SelectDifficulty(GameDifficulty difficulty)
    {
        GameSession.Select(difficulty);
        RefreshDifficultyVisuals();
        Debug.Log("[MainMenu] Difficulty chosen: " + difficulty);
    }

    private void RefreshDifficultyVisuals()
    {
        if (safeArea == null)
            return;

        Transform row = safeArea.Find("DifficultyRow");
        if (row == null)
            return;

        foreach (GameDifficulty difficulty in System.Enum.GetValues(typeof(GameDifficulty)))
        {
            Transform child = row.Find("Difficulty_" + difficulty);
            if (child == null)
                continue;

            bool selected = GameSession.Difficulty == difficulty;

            Image img = child.GetComponent<Image>();
            if (img != null)
                img.color = selected ? (Color)UITheme.Yellow : Color.white; // same warm yellow as PLAY

            // Not colour alone: the chosen mode is also larger and carries a check-style marker.
            child.localScale = selected ? new Vector3(1.08f, 1.08f, 1f) : Vector3.one;

            TMP_Text label = child.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                string name = difficulty.ToString().ToUpperInvariant();
                label.richText = false; // "<" and ">" are literal markers here, not tags
                label.enableAutoSizing = true;
                label.fontSizeMin = 30f;
                label.fontSizeMax = 46f;
                label.text = selected ? "> " + name + " <" : name;
                label.alpha = selected ? 1f : 0.75f;
            }
        }
    }

    // ---------- Settings card (music / sound volume) ----------
    private void BuildSettings()
    {
        Button gear = UITheme.EnsureIconButton(safeArea, "SettingsButton", "UI/Icons/Icon_Gear", ShowSettings);
        UITheme.Place(gear.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(-88f, -88f), new Vector2(130f, 130f));

        settingsScrim = UITheme.CreateScrim(canvas.transform, "SettingsScrim");

        Image panel = UITheme.EnsureImage(canvas.transform, "SettingsPanel", UIKitStyle.Panel);
        panel.raycastTarget = true;
        UITheme.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1300f, 800f));
        bool wasOpen = panel.gameObject.activeSelf && Application.isPlaying;
        settingsPanel = panel.gameObject;

        settingsTitle = UITheme.EnsureText(settingsPanel.transform, "Title", "SETTINGS", 96f, UITheme.Orange, 0.2f);
        UITheme.Place(settingsTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -115f), new Vector2(1000f, 150f));
        UITheme.StyleTitle(settingsTitle, 96f, UITheme.Orange);

        SettingsUI.BuildVolumeRows(settingsPanel.transform, 145f, -20f);

        TMP_Text note = UITheme.EnsureText(settingsPanel.transform, "Note", "Saved on this device  -  version " + Application.version, 34f, UITheme.Brown, 0f);
        UITheme.Place(note.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -135f), new Vector2(1100f, 56f));
        UITheme.StyleLabelNoOutline(note, 34f, UITheme.Brown);

        Button credits = UITheme.EnsureButton(settingsPanel.transform, "CreditsButton", UIKitStyle.Pill, "CREDITS", 48f,
            () => { if (profileUI != null) profileUI.ShowCredits(); });
        UITheme.Place(credits.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(-250f, 105f), new Vector2(420f, 124f));

        Button done = UITheme.EnsureButton(settingsPanel.transform, "DoneButton", UIKitStyle.Secondary, "DONE", 66f, HideSettings);
        UITheme.Place(done.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(250f, 105f), new Vector2(440f, 150f));

        settingsPanel.SetActive(wasOpen);
    }

    public void ShowSettings()
    {
        if (loading || settingsPanel == null)
            return;

        UITheme.ShowModal(settingsScrim, settingsPanel);
        Debug.Log("[MainMenu] Settings card shown");
    }

    public void HideSettings()
    {
        UITheme.HideModal(settingsScrim, settingsPanel);
        Debug.Log("[MainMenu] Settings card hidden");
    }

    // ---------- How to play card (three illustrated steps) ----------
    private void StyleHowToPlayPanel()
    {
        if (howToPlayPanel == null)
            howToPlayPanel = GameObject.Find("HowToPlayPanel");

        if (howToPlayPanel == null)
        {
            Debug.LogWarning("[MainMenu] HowToPlayPanel not found");
            return;
        }

        Image card = howToPlayPanel.GetComponent<Image>();
        if (card == null)
            card = howToPlayPanel.AddComponent<Image>();
        UITheme.StylePanel(card, UIKitStyle.Panel);
        card.raycastTarget = true;
        // Landscape card: the three steps side by side.
        UITheme.Place(howToPlayPanel.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1720f, 900f));

        // The card is modal: it must cover the menu buttons and the hero underneath it.
        howToScrim = UITheme.CreateScrim(canvas.transform, "HowToScrim");
        if (howToPlayPanel.activeSelf && Application.isPlaying)
            UITheme.ShowModal(howToScrim, howToPlayPanel);

        TMP_Text header = FindText("HowToPlayText");
        if (header != null)
        {
            header.transform.SetParent(howToPlayPanel.transform, false);
            header.text = "HOW TO PLAY";
            UITheme.Place(header.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -95f), new Vector2(1400f, 120f));
            UITheme.StyleLabel(header, 80f, UITheme.DeepBrown, 0.08f);
        }

        BuildStepRow(0, "WATCH THE GARTER", "The holders bounce it up and down. Watch its height.", "UI/Icons/Boy_Idle");
        BuildStepRow(1, "MOVE AND JUMP", "Drag the joystick to move. Tap JUMP at the right moment.", "UI/Icons/Boy_Jump");
        BuildStepRow(2, "CLEAR THE BAND", "Higher bands unlock SCISSOR, CARTWHEEL and SIRKO. Don't touch the garter!", null);

        // Anything beyond the three illustrated steps is stale and gets hidden.
        for (int stale = 3; stale < 8; stale++)
        {
            Transform extra = howToPlayPanel.transform.Find("Step" + (stale + 1));
            if (extra != null)
                extra.gameObject.SetActive(false);
        }

        // One short line about the real controls and rules (arrows exist, hearts are lives).
        TMP_Text hint = FindChildText(howToPlayPanel.transform, "Hint");
        if (hint == null)
            hint = UITheme.CreateText(howToPlayPanel.transform, "Hint", "", 34f, UITheme.Brown, 0f);
        hint.richText = false;
        hint.text = "Back up and run in for a higher jump" + UITheme.Bullet + "Hearts are lives";
        UITheme.Place(hint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 178f), new Vector2(1500f, 56f));
        UITheme.StyleLabelNoOutline(hint, 34f, UITheme.Brown);

        Button gotIt = FindButton("BackButton");
        if (gotIt != null)
        {
            UITheme.StyleButton(gotIt, UIKitStyle.Secondary, "GOT IT");
            UITheme.Place(gotIt.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0f, 82f), new Vector2(480f, 124f));
            TMP_Text label = gotIt.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                UITheme.StyleLabel(label, 60f, UITheme.CreamSoft, 0.1f);
                UITheme.Place(label.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460f, 124f));
            }
        }
        else
        {
            Debug.LogWarning("[MainMenu] BackButton not found");
        }

        Debug.Log("[MainMenu] How-to-play card styled with 3 illustrated steps");
    }

    private void BuildStepRow(int index, string title, string caption, string iconPath)
    {
        string rowName = "Step" + (index + 1);
        Transform existing = howToPlayPanel.transform.Find(rowName);

        Image row = existing != null ? existing.GetComponent<Image>() : null;
        if (row == null)
            row = UITheme.CreateImage(howToPlayPanel.transform, rowName, UIKitStyle.Pill);

        row.gameObject.SetActive(true);
        // Tile i of three, left to right: number badge, picture, title, caption.
        float x = (index - 1) * 540f;
        UITheme.Place(row.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x, 25f), new Vector2(500f, 520f));

        Image circle = FindChildImage(row.transform, "Number");
        if (circle == null)
            circle = UITheme.CreateImage(row.transform, "Number", UIKitStyle.Circle);
        UITheme.StylePanel(circle, UIKitStyle.Circle);
        UITheme.Place(circle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-180f, 190f), new Vector2(100f, 100f));

        TMP_Text number = FindChildText(circle.transform, "NumberText");
        if (number == null)
            number = UITheme.CreateText(circle.transform, "NumberText", (index + 1).ToString(), 54f, UITheme.White);
        number.text = (index + 1).ToString();
        UITheme.Place(number.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(100f, 100f));
        UITheme.StyleLabel(number, 54f, UITheme.White, 0.12f);

        TMP_Text titleText = FindChildText(row.transform, "Title");
        if (titleText == null)
            titleText = UITheme.CreateText(row.transform, "Title", title, 48f, UITheme.DeepBrown, 0.04f);
        titleText.text = title;
        UITheme.Place(titleText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -82f), new Vector2(460f, 70f));
        UITheme.StyleLabel(titleText, 48f, UITheme.DeepBrown, 0.04f);
        titleText.textWrappingMode = TextWrappingModes.NoWrap;
        titleText.enableAutoSizing = true;
        titleText.fontSizeMin = 34f;
        titleText.fontSizeMax = 46f;

        TMP_Text captionText = FindChildText(row.transform, "Caption");
        if (captionText == null)
            captionText = UITheme.CreateText(row.transform, "Caption", caption, 34f, UITheme.Brown, 0f);
        captionText.text = caption;
        UITheme.Place(captionText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -185f), new Vector2(450f, 130f));
        UITheme.StyleLabelNoOutline(captionText, 28f, UITheme.Brown);
        captionText.textWrappingMode = TextWrappingModes.Normal;
        captionText.enableAutoSizing = true;
        captionText.fontSizeMin = 22f;
        captionText.fontSizeMax = 28f;

        if (iconPath == null)
        {
            // Step 3: the player jumping over the garter held by the two kids.
            Image oldIcon = FindChildImage(row.transform, "Icon");
            if (oldIcon != null)
                UITheme.DestroySafe(oldIcon.gameObject);

            RectTransform scene = EnsureRect(row.transform, "IconScene");
            UITheme.Place(scene, new Vector2(0.5f, 0.5f), new Vector2(0f, 90f), new Vector2(400f, 260f));
            BuildGarterScene(scene, 180f, 140f, -120f, 220f, "UI/Icons/Boy_Jump", true);
            return;
        }

        Sprite icon = UITheme.LoadSprite(iconPath);
        if (icon != null)
        {
            Image iconImage = FindChildImage(row.transform, "Icon");
            if (iconImage == null)
                iconImage = UITheme.CreateSpriteImage(row.transform, "Icon", icon);
            iconImage.sprite = icon;
            UITheme.Place(iconImage.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 90f), new Vector2(175f, 260f));
        }
    }

    // ---------- Lookups ----------
    private TMP_Text FindText(string objectName)
    {
        TMP_Text[] texts = FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (TMP_Text text in texts)
        {
            if (text.gameObject.name == objectName)
                return text;
        }
        return null;
    }

    private Image FindImage(string objectName)
    {
        GameObject obj = GameObject.Find(objectName);
        return obj == null ? null : obj.GetComponent<Image>();
    }

    private Image FindChildImage(Transform parent, string childName)
    {
        Transform child = parent.Find(childName);
        return child == null ? null : child.GetComponent<Image>();
    }

    private Button FindChildButton(Transform parent, string childName)
    {
        Transform child = parent.Find(childName);
        return child == null ? null : child.GetComponent<Button>();
    }

    private TMP_Text FindChildText(Transform parent, string childName)
    {
        TMP_Text[] texts = parent.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text text in texts)
        {
            if (text.gameObject.name == childName)
                return text;
        }
        return null;
    }

    private Button FindButton(string objectName)
    {
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Button button in buttons)
        {
            if (button.gameObject.name == objectName)
                return button;
        }
        return null;
    }

    // ---------- Actions (wired in the MainMenu scene) ----------
    public void StartGame()
    {
        // A double tap on PLAY must not queue two scene loads.
        if (loading)
            return;

        loading = true;
        Time.timeScale = 1f;
        Debug.Log("[MainMenu] PLAY pressed - loading Game scene (" + GameSession.Difficulty + ")");
        SceneManager.LoadScene("Game");
    }

    public void ShowHowToPlay()
    {
        if (loading || howToPlayPanel == null)
            return;

        UITheme.ShowModal(howToScrim, howToPlayPanel);
        Debug.Log("[MainMenu] How-to-play card shown");
    }

    public void HideHowToPlay()
    {
        if (howToPlayPanel == null)
            return;

        UITheme.HideModal(howToScrim, howToPlayPanel);
        Debug.Log("[MainMenu] How-to-play card hidden");
    }
}
