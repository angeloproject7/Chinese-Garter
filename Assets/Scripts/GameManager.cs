using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// In-game manager + HUD, styled to the reference sheet:
/// brown LEVEL banner, dark SCORE chip, hearts, chunky control buttons, the
/// "NICE JUMP! / ROUND CLEARED" card (CONTINUE), the "YOU WIN!" card and the
/// "TRY AGAIN! / YOU HIT THE GARTER" card, plus pause and hit feedback.
///
/// Game rules (score, rounds, lives, garter height) live in the Gameplay region and are
/// driven only by GarterDetector (one verdict per jump); every UI element just reflects that state.
///
/// The themed scene is built by ApplyTheme(), which is idempotent and safe in Edit mode:
/// Tools > Chinese Garter > Bake Scenes runs it and saves the result into Game.unity, so the
/// editor, Play mode and builds all show the same objects. At runtime Start() runs it again
/// (it only finds/restyles what is already there) and re-wires code listeners, which Unity
/// never saves with a scene.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int currentLevel = 1;
    public int lives = 3;

    public Transform player;
    public Transform garter;
    public Transform ground;

    public TMP_Text levelText;
    public TMP_Text livesText;
    public TMP_Text scoreText;
    public int score = 0;

    // Actual heart UI objects
    public GameObject heart1;
    public GameObject heart2;
    public GameObject heart3;

    public GameObject gameOverPanel;
    public GameObject winPanel;

    private TMP_Text winScoreText;
    private TMP_Text loseScoreText;

    private TMP_Text winTitleText;
    private TMP_Text loseTitleText;
    private Color32 winTitleColor = UITheme.Yellow;
    private Color32 loseTitleColor = UITheme.Red;

    private Vector3 playerStartPosition;
    private bool gameFinished = false;
    private bool roundBusy = false;
    private bool inputEnabled = true;
    private int totalRounds = 3;
    private DifficultySettings settings;
    private GameObject feedbackBadge;
    private TMP_Text feedbackText;
    private Coroutine feedbackRoutine;
    private SpriteRenderer groundRenderer;
    private GarterController garterController;
    private GarterDetector detector;
    private PlayerJump playerJump;
    private PlayerMovement playerMovement;
    private float inputLockedUntil;
    private JumpTechniques techniques;
    private HolderAnimator[] holderAnims = new HolderAnimator[0];
    private Button[] techniqueButtons = new Button[4]; // [0] = JUMP, then SCISSOR, CARTWHEEL, SIRKO
    private RectTransform roundPips;
    private const int MaxPips = 8;
    private Image momentumFill;
    private GameObject momentumMeter;
    private TMP_Text momentumLabel;
    private TMP_Text toastText;
    private GameObject toast;
    private float toastUntil;
    private bool shownBuweloTip;

    // Round-cleared card (NICE JUMP! / ROUND CLEARED / CONTINUE)
    private GameObject roundClearedPanel;
    private TMP_Text roundTitleText;
    private TMP_Text roundSubText;
    private TMP_Text roundScoreText;
    private TMP_Text winSubText;
    private TMP_Text loseSubText;

    private RectTransform safeArea;
    private GameObject modalScrim;
    private ConfettiBurst confetti;
    private PauseMenu pauseMenu;
    private PlayerArtState playerArt;
    private bool sceneLoading = false;

    public const string ReasonHitGarter = "YOU HIT THE GARTER";
    private string lastFailReason = ReasonHitGarter;

    // Playfield layout (world units). The ground top is y = -1.5.
    public const float HolderX = 2.7f;            // holders stand at +/- this (room for a run-up)
    public const float HolderScale = 0.29f;       // Holder_Body / Holder_Arm art -> world
    public const float PlayerArtScale = 0.2695f;  // Boy_* art (1024x1536) -> world (~4.1 tall)
    public const float BoyFeetOffset = 7.20f;     // Boy art: canvas centre to feet, in art units
    public const float PlayerLimitX = 1.45f;      // walking range: Buwelo run-up room, inside the band span
    public const float PlayerMoveSpeed = 3f;      // walking speed; holding a direction accelerates to sprint
    public const float HeroHeight = 3.98f;        // drawn height of the hero (Boy art figure) in world units
    const float MinHalfWidth = 3.95f;             // both holders (outer edge ~3.85) stay in view
    const float GroundScreenFraction = 0.16f;     // landscape: ground line low, the controls sit in the corners
    const float HudScreenFraction = 0.82f;        // below the level chip and round pips
    const float HighestHead = 6.0f;               // hero's head at the top of a Hard jump (world y)
    const float ControlReserve = 600f;            // canvas units kept free at each side for the joystick / skill buttons

    /// <summary>
    /// False while a round/end card is up, while paused, while the holders raise the garter,
    /// for a moment after a hit, and after the run has ended.
    /// </summary>
    public bool InputEnabled
    {
        get
        {
            return inputEnabled && !gameFinished && !sceneLoading &&
                   (pauseMenu == null || !pauseMenu.IsPaused) &&
                   (garterController == null || !garterController.IsRaising) &&
                   Time.time >= inputLockedUntil;
        }
    }

    /// <summary>Pausing only makes sense during live play, not over a result card.</summary>
    public bool CanPause { get { return !gameFinished && !roundBusy && !sceneLoading; } }

    void Awake()
    {
        Instance = this;

        FindUIReferences();
        FindHeartReferences();
    }

    void Start()
    {
        Time.timeScale = 1f;

        settings = GameSession.Selected;
        totalRounds = Mathf.Max(1, settings.rounds);
        lives = Mathf.Clamp(settings.lives, 1, 3);
        currentLevel = 1;
        score = 0;

        Debug.Log("[GameManager] Run start - difficulty " + settings.label +
                  ", " + totalRounds + " rounds, " + lives + " lives");

        ApplyTheme();
        ApplyJumpForce();

        if (garterController != null)
            garterController.SetRound(settings, currentLevel, false);
        LogRoundPlan();
        RefreshTechniqueUnlocks(false);

        if (playerJump != null)
            playerJump.Jumped += OnPlayerJumped;
        if (techniques != null)
            techniques.Changed += RefreshTechniqueSelector; // keys 1-4 also update the highlight
        foreach (HolderAnimator h in holderAnims)
            if (h != null) h.Capture();

        RespawnPlayer();
        UpdateUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (winPanel != null)
            winPanel.SetActive(false);
    }

    // ------------------------------------------------------------------
    // Reference lookups
    // ------------------------------------------------------------------
    void FindUIReferences()
    {
        TMP_Text[] texts = FindObjectsByType<TMP_Text>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (TMP_Text text in texts)
        {
            if (text.gameObject.name == "LevelText")
                levelText = text;

            if (text.gameObject.name == "LivesText")
                livesText = text;

            if (text.gameObject.name == "ScoreText")
                scoreText = text;
        }

        GameObject[] objects = FindObjectsByType<GameObject>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (GameObject obj in objects)
        {
            if (obj.name == "GameOverPanel")
                gameOverPanel = obj;

            if (obj.name == "WinPanel")
                winPanel = obj;
        }
    }

    void FindHeartReferences()
    {
        GameObject[] objects = FindObjectsByType<GameObject>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (GameObject obj in objects)
        {
            if (obj.name == "Heart1")
                heart1 = obj;

            if (obj.name == "Heart2")
                heart2 = obj;

            if (obj.name == "Heart3")
                heart3 = obj;
        }
    }

    // ------------------------------------------------------------------
    // Gameplay
    // ------------------------------------------------------------------
    public void LevelCleared()
    {
        if (gameFinished || roundBusy)
            return;

        // Lock first: the score below can only ever be added once per round.
        roundBusy = true;
        inputEnabled = false;

        score += 100;
        AudioManager.PlaySuccess();

        Debug.Log("[GameManager] Round " + currentLevel + " / " + totalRounds +
                  " cleared - score " + score);

        if (currentLevel >= totalRounds)
        {
            FinishRun();
            return;
        }

        ShowRoundCleared();
    }

    /// <summary>NICE JUMP! card. The run waits here until CONTINUE is pressed.</summary>
    void ShowRoundCleared()
    {
        UpdateUI();
        HideFeedback();

        if (playerArt != null)
            playerArt.Hold(PlayerArtState.Pose.Celebrate);

        if (roundClearedPanel == null)
        {
            // No card available - fall back to advancing straight away.
            ContinueToNextRound();
            return;
        }

        SetHolderMood(HolderAnimator.Mood.Celebrating);

        if (roundSubText != null)
            roundSubText.text = "ROUND " + currentLevel + " CLEARED";

        ShowEndCard(roundClearedPanel, roundTitleText, UITheme.Yellow);
        if (confetti != null)
            confetti.Play();

        Debug.Log("[GameManager] ROUND CLEARED card shown");
    }

    /// <summary>CONTINUE: raise the garter for the next round and hand control back.</summary>
    public void ContinueToNextRound()
    {
        // Only valid while a cleared round is waiting; ignores repeated taps.
        if (!roundBusy || gameFinished || sceneLoading)
            return;

        HideEndCard(roundClearedPanel);

        currentLevel++;
        ResetDetector();
        RespawnPlayer();

        // The holders raise the band to the new round height; InputEnabled stays false
        // (no jumping) until they have finished. The base height never moves mid-jump.
        SetLevelHeight(true);
        SetHolderMood(HolderAnimator.Mood.Raising);
        RefreshTechniqueUnlocks(true);
        UpdateUI();

        if (playerArt != null)
            playerArt.ClearPose();

        inputEnabled = true;
        roundBusy = false;

        Debug.Log("[GameManager] Round " + currentLevel + " / " + totalRounds + " started");
    }

    void FinishRun()
    {
        gameFinished = true;
        inputEnabled = false;
        SetHolderMood(HolderAnimator.Mood.Celebrating);

        UpdateUI();
        HideFeedback();

        if (playerArt != null)
            playerArt.Hold(PlayerArtState.Pose.Celebrate);

        string profileNote = RecordRunInProfile(true);
        if (winSubText != null)
            winSubText.text = "ALL " + totalRounds + " ROUNDS CLEARED" + profileNote;

        ShowEndCard(winPanel, winTitleText, winTitleColor);
        if (confetti != null)
            confetti.Play();

        Debug.Log("[GameManager] All " + totalRounds +
                  " rounds cleared - victory panel shown (score " + score + ")");
    }

    /// <summary>
    /// Saves the finished run in the local player profile (PT5). Uses the real score and rounds;
    /// PlayerProfile refuses impossible values. Returns a short line for the result card.
    /// </summary>
    string RecordRunInProfile(bool won)
    {
        int roundsCleared = score / PlayerProfile.PointsPerRound;
        PlayerProfile.Result r = PlayerProfile.RecordRun(GameSession.Difficulty, score, roundsCleared, totalRounds, won);
        if (!r.Ok)
            return "";
        return r.Value == "best" && score > 0 ? "  -  NEW BEST!" : "  -  BEST " + PlayerProfile.Current.bestScore;
    }

    public void LoseLife()
    {
        LoseLife(ReasonHitGarter);
    }

    /// <summary>Same rules as before; the reason only changes the words shown to the player.</summary>
    public void LoseLife(string reason)
    {
        if (gameFinished || roundBusy)
            return;

        lives--;
        lastFailReason = string.IsNullOrEmpty(reason) ? ReasonHitGarter : reason;

        AudioManager.PlayFail();
        UpdateUI();

        Debug.Log("[GameManager] Life lost (" + lastFailReason + ") - lives remaining: " + lives);

        if (lives <= 0)
        {
            gameFinished = true;
            inputEnabled = false;

            HideFeedback();

            if (playerArt != null)
                playerArt.Hold(PlayerArtState.Pose.Sad);

            SetHolderMood(HolderAnimator.Mood.Concerned);

            string profileNote = RecordRunInProfile(false);
            if (loseSubText != null)
                loseSubText.text = lastFailReason + profileNote;

            ShowEndCard(gameOverPanel, loseTitleText, loseTitleColor);

            Debug.Log("[GameManager] Out of lives - TRY AGAIN panel shown");
        }
        else
        {
            // The player has already landed; stay put, show the hit and pause input briefly.
            inputLockedUntil = Time.time + 0.7f;
            ShowHitFeedback();
            foreach (HolderAnimator h in holderAnims)
                if (h != null) h.PlayFor(HolderAnimator.Mood.Concerned, 1.4f, HolderAnimator.Mood.Holding);
            ResetDetector();
            StopPlayer();
        }
    }

    void StopPlayer()
    {
        if (player == null)
            return;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = new Vector2(0f, Mathf.Min(0f, rb.linearVelocity.y));

        if (playerMovement != null)
            playerMovement.StopMobileMove();
    }

    /// <summary>Puts the player back on the ground in the middle, standing still.</summary>
    void RespawnPlayer()
    {
        if (player == null)
            return;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        player.rotation = Quaternion.identity;

        float respawnY = player.position.y;
        Collider2D playerCollider = player.GetComponent<Collider2D>();
        if (playerCollider != null)
            respawnY = GroundTop() + playerCollider.bounds.extents.y + 0.01f;

        player.position = new Vector3(0f, respawnY, player.position.z);
        if (rb != null)
            rb.position = new Vector2(0f, respawnY);

        if (playerMovement != null)
            playerMovement.StopMobileMove();
    }

    float GroundTop()
    {
        if (ground != null)
        {
            Collider2D groundCollider = ground.GetComponent<Collider2D>();
            if (groundCollider != null)
                return groundCollider.bounds.max.y;
        }
        return -1.5f;
    }

    void SetLevelHeight(bool animate)
    {
        if (garterController == null)
        {
            Debug.LogWarning("[GameManager] GarterController missing - height not applied");
            return;
        }

        garterController.SetRound(settings, currentLevel, animate);

        Debug.Log("[GameManager] Round " + currentLevel + " garter height " +
                  settings.HeightForRound(currentLevel).ToString("0.00") + " (sway +" +
                  settings.SwayForRound(currentLevel).ToString("0.00") + ")" +
                  (animate ? " - holders raising the band" : ""));
    }

    /// <summary>
    /// Logs, per round, how far the player's feet get above the band at its lowest and
    /// highest sway, from the real jump force and gravity. Warns if a round is impossible.
    /// </summary>
    void LogRoundPlan()
    {
        if (settings == null || player == null)
            return;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        float g = Mathf.Abs(Physics2D.gravity.y) * (rb != null ? rb.gravityScale : 1f);
        float apex = settings.jumpForce * settings.jumpForce / (2f * g); // continuous estimate
        float half = garterController != null ? garterController.thickness * 0.5f : 0.11f;
        float groundTop = GroundTop();

        for (int r = 1; r <= totalRounds; r++)
        {
            float lowTop = settings.HeightForRound(r) + half;
            float sway = settings.SwayForRound(r);
            float margin = groundTop + apex - lowTop;
            string line = "[GameManager] Plan round " + r + ": band " + settings.HeightForRound(r).ToString("0.00") +
                          " (+" + sway.ToString("0.00") + " sway), feet apex " + (groundTop + apex).ToString("0.00") +
                          ", margin at lowest " + margin.ToString("0.00") +
                          ", at highest " + (margin - sway).ToString("0.00");
            if (margin <= 0.05f)
                Debug.LogWarning(line + " - NOT CLEARABLE");
            else
                Debug.Log(line);
        }
    }

    void ApplyJumpForce()
    {
        if (player == null || settings == null)
            return;

        PlayerJump jump = player.GetComponent<PlayerJump>();
        if (jump == null)
            return;

        jump.jumpForce = settings.jumpForce;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.gravityScale = settings.gravityScale;

        Debug.Log("[GameManager] Jump force " + jump.jumpForce + " with gravityScale " +
                  (rb != null ? rb.gravityScale : 0f));
    }

    void ResetDetector()
    {
        if (detector != null)
        {
            detector.ResetDetector();
        }
    }

    void UpdateUI()
    {

        if (levelText != null)
        {
            // One fixed five-level game: "LEVEL 2 OF 5" (the pips below show the same progress).
            levelText.text = "LEVEL " + currentLevel + " OF " + totalRounds;
        }

        if (livesText != null)
            livesText.text = "LIVES:";

        if (scoreText != null)
        {
            scoreText.text =
                "<size=34>SCORE</size>\n<size=74>" + score.ToString("000") + "</size>";
        }

        UpdateEndPanelScores();
        RefreshRoundPips();

        // Show/hide actual heart images
        if (heart1 != null)
            heart1.SetActive(lives >= 1);

        if (heart2 != null)
            heart2.SetActive(lives >= 2);

        if (heart3 != null)
            heart3.SetActive(lives >= 3);
    }

    void UpdateEndPanelScores()
    {
        string value = "<size=34>SCORE</size>\n<size=66>" + score.ToString("000") + "</size>";

        if (winScoreText != null)
            winScoreText.text = value;

        if (loseScoreText != null)
            loseScoreText.text = value;

        if (roundScoreText != null)
            roundScoreText.text = value;
    }

    // ------------------------------------------------------------------
    // Theme
    // ------------------------------------------------------------------
    /// <summary>
    /// Builds / restyles the whole Game scene: world art, holders, garter, player rig, HUD,
    /// result cards and pause card. Idempotent (finds before it creates) and safe in Edit
    /// mode, where the scene baker calls it and saves the result.
    /// </summary>
    public void ApplyTheme()
    {
        if (!Application.isPlaying)
        {
            FindUIReferences();
            FindHeartReferences();
        }

        if (settings == null)
            settings = GameSession.Selected;
        if (!Application.isPlaying && settings != null)
            totalRounds = Mathf.Max(1, settings.rounds); // baked HUD shows "LEVEL 1 OF 5" and five pips

        if (player == null) { GameObject go = GameObject.Find("Player"); if (go != null) player = go.transform; }
        if (garter == null) { GameObject go = GameObject.Find("Garter"); if (go != null) garter = go.transform; }
        if (ground == null) { GameObject go = GameObject.Find("Ground"); if (go != null) ground = go.transform; }

        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas != null)
            UITheme.EnsureCanvasScale(canvas);

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
            mainCamera.backgroundColor = UITheme.Sky;

        BuildPlayfield();
        if (!Application.isPlaying)
            RespawnPlayer(); // saved scene shows the hero standing on the ground, as in play
        BuildWorldBackground();
        FitWorldToScreen();
        BuildPlayerRig();
        BuildHolders();
        BuildGarter();

        if (canvas != null)
        {
            safeArea = SafeAreaFitter.Ensure(canvas);
            modalScrim = UITheme.CreateScrim(canvas.transform, "ModalScrim");
            BuildHud(canvas);
            StyleEndPanels(canvas);
            confetti = ConfettiBurst.Ensure(canvas.transform);

            pauseMenu = GetComponent<PauseMenu>();
            if (pauseMenu == null)
                pauseMenu = gameObject.AddComponent<PauseMenu>();
            pauseMenu.Build(this, canvas, safeArea);
        }
        else
        {
            Debug.LogWarning("[GameManager] No Canvas found - HUD not themed");
        }

        UITheme.LogApplied("Game");
        UpdateUI();
    }

    /// <summary>
    /// Landscape framing. The camera is sized so that
    ///  - a full Hard jump (head at HighestHead) fits between the ground line and the top HUD, and
    ///  - the whole playfield (both holders, MinHalfWidth) fits in the centre strip that the
    ///    bottom-left joystick and the bottom-right skill buttons leave free (ControlReserve each side),
    /// for the real screen aspect (Edit mode: the 1920x1080 reference). Computed from constants, so
    /// running it repeatedly (or baking it) never drifts. Physics is untouched.
    /// </summary>
    void FitCameraToPlayfield()
    {
        Camera cam = Camera.main;
        if (cam == null || !cam.orthographic)
            return;

        float aspect = CurrentAspect(cam);
        float groundTop = GroundTop();

        float tall = (HighestHead - groundTop) / (2f * (HudScreenFraction - GroundScreenFraction));
        Vector2 canvasSize = UITheme.CanvasSizeFor(aspect);
        float freeWidth = Mathf.Max(200f, canvasSize.x - 2f * ControlReserve);
        float wide = MinHalfWidth * canvasSize.y / freeWidth; // world half-height so the playfield fits the free strip
        float size = Mathf.Max(tall, wide);

        cam.orthographicSize = size;
        Vector3 p = cam.transform.position;
        cam.transform.position = new Vector3(0f, groundTop + size * (1f - 2f * GroundScreenFraction), p.z);
    }

    static float CurrentAspect(Camera cam)
    {
        return Application.isPlaying ? cam.aspect : UITheme.Reference.x / UITheme.Reference.y;
    }

    /// <summary>
    /// The playground floor. There is no "falling off" any more: the ground collider spans the
    /// whole view and the player is kept between the holders, so the only way to lose a life
    /// is to fail the jump over the garter. The old DeathZone and chalk mark are removed and
    /// the old flat ground strip / scatter props stop drawing (the backdrop shows the ground).
    /// </summary>
    void BuildPlayfield()
    {
        if (ground != null)
        {
            Vector3 gs = ground.localScale;
            if (gs.x < 20f)
                ground.localScale = new Vector3(24f, gs.y, gs.z);

            groundRenderer = ground.GetComponent<SpriteRenderer>();
            if (groundRenderer != null)
                groundRenderer.enabled = false;
        }

        GameObject deathZone = GameObject.Find("DeathZone");
        if (deathZone != null)
            UITheme.DestroySafe(deathZone);

        GameObject safeMark = GameObject.Find("SafeMark");
        if (safeMark != null)
            UITheme.DestroySafe(safeMark);

        GameObject decorations = GameObject.Find("Decorations");
        if (decorations != null)
            decorations.SetActive(false);
    }

    // BG_Game.png: pixel row (from the top) through the middle of its dirt path.
    const float BackdropDirtRow = 1090f;

    private SpriteRenderer backdrop;
    private Vector2Int fittedScreen;

    void BuildWorldBackground()
    {
        // Landscape backdrop: the original painting flanked by mirrored copies (never stretched).
        Sprite sprite = UITheme.LoadSprite("Art/BG_Game_Wide");
        if (sprite == null)
            sprite = UITheme.LoadSprite("Art/BG_Game");

        GameObject existing = GameObject.Find("BackgroundArt");
        if (existing != null)
        {
            backdrop = existing.GetComponent<SpriteRenderer>();
            if (backdrop != null && sprite != null)
                backdrop.sprite = sprite;
            return;
        }

        if (sprite == null)
            return;

        GameObject go = new GameObject("BackgroundArt");
        backdrop = go.AddComponent<SpriteRenderer>();
        backdrop.sprite = sprite;
        backdrop.sortingOrder = -100;
    }

    /// <summary>
    /// Frames the playfield for the current screen: widens the camera on narrow phones, then
    /// scales the backdrop so it covers the view with its dirt path sitting on the real ground
    /// top (where the holders' and the player's feet are). Re-runs if the screen size changes.
    /// </summary>
    void FitWorldToScreen()
    {
        fittedScreen = new Vector2Int(Screen.width, Screen.height);
        FitCameraToPlayfield();

        Camera cam = Camera.main;
        if (backdrop == null || backdrop.sprite == null || cam == null)
            return;

        Sprite sprite = backdrop.sprite;
        float ppu = sprite.pixelsPerUnit > 0f ? sprite.pixelsPerUnit : 100f;
        float heightPx = sprite.rect.height;
        float above = BackdropDirtRow / ppu;
        float below = (heightPx - BackdropDirtRow) / ppu;
        float width = sprite.rect.width / ppu;

        float groundTop = GroundTop();
        float aspect = CurrentAspect(cam);

        float camY = cam.transform.position.y;
        float half = cam.orthographicSize;
        float viewW = half * 2f * aspect;

        float scale = Mathf.Max(viewW / width,
                                (camY + half - groundTop) / above,
                                (groundTop - (camY - half)) / below) * 1.02f;

        backdrop.transform.localScale = new Vector3(scale, scale, 1f);
        backdrop.transform.position = new Vector3(
            cam.transform.position.x,
            groundTop + (BackdropDirtRow - heightPx * 0.5f) / ppu * scale,
            0f);
    }

    /// <summary>
    /// The illustrated, animated hero on top of the unchanged physics body:
    /// Player (Rigidbody2D + 1x1 collider) > PlayerArt (feet + size + facing) > Pose (Animator) > Sprite.
    /// </summary>
    void BuildPlayerRig()
    {
        if (player == null)
            return;

        SpriteRenderer rootRenderer = player.GetComponent<SpriteRenderer>();
        if (rootRenderer != null)
            rootRenderer.enabled = false; // old chibi art; the collider stays as tuned

        Transform artRoot = player.Find("PlayerArt");
        if (artRoot != null && artRoot.GetComponent<SpriteRenderer>() != null)
        {
            // Left over from the earlier runtime-only sprite swap: replace with the rig.
            UITheme.DestroySafe(artRoot.gameObject);
            artRoot = null;
        }

        if (artRoot == null)
        {
            artRoot = new GameObject("PlayerArt").transform;
            artRoot.SetParent(player, false);
        }

        Collider2D body = player.GetComponent<Collider2D>();
        BoxCollider2D box = body as BoxCollider2D;
        float feetLocal = box != null ? box.offset.y - box.size.y * 0.5f : -0.5f;
        float parentScale = Mathf.Max(0.0001f, Mathf.Abs(player.lossyScale.y));
        float k = PlayerArtScale / parentScale;

        artRoot.localPosition = new Vector3(0f, feetLocal, 0f);
        artRoot.localRotation = Quaternion.identity;
        artRoot.localScale = new Vector3(k, k, 1f);

        // Spin: visual-only rotation for CARTWHEEL / SIRKO (the physics body never rotates).
        Transform spinT = artRoot.Find("Spin");
        if (spinT == null)
        {
            spinT = new GameObject("Spin").transform;
            spinT.SetParent(artRoot, false);
        }
        spinT.localPosition = Vector3.zero;
        spinT.localRotation = Quaternion.identity;
        spinT.localScale = Vector3.one;

        Transform pose = spinT.Find("Pose");
        if (pose == null)
        {
            pose = artRoot.Find("Pose"); // older rig without Spin
            if (pose == null)
                pose = new GameObject("Pose").transform;
            pose.SetParent(spinT, false);
        }
        pose.localPosition = Vector3.zero;
        pose.localRotation = Quaternion.identity;
        pose.localScale = Vector3.one;

        Transform spriteT = pose.Find("Sprite");
        if (spriteT == null)
        {
            spriteT = new GameObject("Sprite").transform;
            spriteT.SetParent(pose, false);
        }
        spriteT.localPosition = new Vector3(0f, BoyFeetOffset, 0f);
        spriteT.localRotation = Quaternion.identity;
        spriteT.localScale = Vector3.one;

        SpriteRenderer art = spriteT.GetComponent<SpriteRenderer>();
        if (art == null)
            art = spriteT.gameObject.AddComponent<SpriteRenderer>();
        art.sprite = UITheme.LoadSprite("UI/Icons/Boy_Idle");
        art.sortingOrder = 5; // in front of the holders and the band

        Animator animator = pose.GetComponent<Animator>();
        if (animator == null)
            animator = pose.gameObject.AddComponent<Animator>();
        RuntimeAnimatorController controller = Resources.Load<RuntimeAnimatorController>(PlayerArtState.ControllerPath);
        if (controller != null)
            animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

        playerArt = player.GetComponent<PlayerArtState>();
        if (playerArt == null)
            playerArt = player.gameObject.AddComponent<PlayerArtState>();

        playerJump = player.GetComponent<PlayerJump>();
        playerMovement = player.GetComponent<PlayerMovement>();

        techniques = player.GetComponent<JumpTechniques>();
        if (techniques == null)
            techniques = player.gameObject.AddComponent<JumpTechniques>();
        // CARTWHEEL / SIRKO have their own movement (not the ordinary jump impulse).
        if (player.GetComponent<AcrobaticTechnique>() == null)
            player.gameObject.AddComponent<AcrobaticTechnique>();
        if (playerMovement != null)
        {
            playerMovement.limitX = PlayerLimitX;
            playerMovement.moveSpeed = PlayerMoveSpeed;
        }

        if (Application.isPlaying)
            playerArt.Init(player, artRoot, animator, art);
    }

    /// <summary>
    /// The two kids holding the elastic. The old mirrored holder objects are reused:
    /// body sprite on the holder, an aimable "Arm" child whose fist holds the band end.
    /// The right-hand kid is the left one mirrored.
    /// </summary>
    void BuildHolders()
    {
        GameObject holders = GameObject.Find("Holders");
        if (holders == null)
        {
            Debug.LogWarning("[GameManager] Holders object not found");
            return;
        }

        Sprite bodySprite = UITheme.LoadSprite("Art/Holder_Body");
        Sprite armSprite = UITheme.LoadSprite("Art/Holder_Arm");
        float groundTop = GroundTop();

        foreach (Transform holder in holders.transform)
        {
            bool right = holder.name.Contains("Right");

            SpriteRenderer sr = holder.GetComponent<SpriteRenderer>();
            if (sr == null)
                sr = holder.gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = bodySprite;
            sr.flipX = false;
            sr.color = Color.white;
            sr.sortingOrder = -11;

            holder.localRotation = Quaternion.identity;
            holder.localScale = new Vector3(right ? -HolderScale : HolderScale, HolderScale, 1f);
            holder.position = new Vector3(right ? HolderX : -HolderX, groundTop, 0f);

            Transform arm = holder.Find("Arm");
            if (arm == null)
            {
                arm = new GameObject("Arm").transform;
                arm.SetParent(holder, false);
            }

            SpriteRenderer armRenderer = arm.GetComponent<SpriteRenderer>();
            if (armRenderer == null)
                armRenderer = arm.gameObject.AddComponent<SpriteRenderer>();
            armRenderer.sprite = armSprite;
            armRenderer.sortingOrder = -10;

            GarterHolder rig = holder.GetComponent<GarterHolder>();
            if (rig == null)
                rig = holder.gameObject.AddComponent<GarterHolder>();
            rig.arm = arm;

            HolderAnimator anim = holder.GetComponent<HolderAnimator>();
            if (anim == null)
                anim = holder.gameObject.AddComponent<HolderAnimator>();
            anim.phase = right ? 0.37f : 0f;
            arm.localPosition = rig.shoulderLocal;
            arm.localScale = Vector3.one;
        }

        holderAnims = holders.GetComponentsInChildren<HolderAnimator>(true);
    }

    /// <summary>
    /// The elastic: the Garter object keeps its trigger collider and GarterDetector; a
    /// GarterController stretches the collider and the red band between the two fists.
    /// </summary>
    void BuildGarter()
    {
        if (garter == null)
        {
            Debug.LogWarning("[GameManager] Garter object not found");
            return;
        }

        SpriteRenderer oldBanner = garter.GetComponent<SpriteRenderer>();
        if (oldBanner != null)
            oldBanner.enabled = false; // the old bow banner; the band below replaces it

        GameObject oldBand = GameObject.Find("GarterBand");
        if (oldBand != null && oldBand.transform.parent != garter)
            UITheme.DestroySafe(oldBand);

        Transform bandT = garter.Find("Band");
        if (bandT == null)
        {
            bandT = new GameObject("Band").transform;
            bandT.SetParent(garter, false);
        }
        bandT.localRotation = Quaternion.identity;
        bandT.localScale = Vector3.one;

        SpriteRenderer band = bandT.GetComponent<SpriteRenderer>();
        if (band == null)
            band = bandT.gameObject.AddComponent<SpriteRenderer>();
        band.sprite = UITheme.KitSprite(UIKitStyle.Band);
        band.drawMode = SpriteDrawMode.Sliced;
        band.sortingOrder = -12;

        BoxCollider2D trigger = garter.GetComponent<BoxCollider2D>();
        if (trigger != null)
            trigger.isTrigger = true;

        garterController = garter.GetComponent<GarterController>();
        if (garterController == null)
            garterController = garter.gameObject.AddComponent<GarterController>();
        garterController.band = band;

        GameObject left = GameObject.Find("Holder_Left");
        GameObject rightHolder = GameObject.Find("Holder_Right");
        garterController.leftHolder = left != null ? left.GetComponent<GarterHolder>() : null;
        garterController.rightHolder = rightHolder != null ? rightHolder.GetComponent<GarterHolder>() : null;

        detector = garter.GetComponent<GarterDetector>();
        if (detector == null)
            detector = garter.gameObject.AddComponent<GarterDetector>();
        detector.garter = garterController;
        if (player != null)
            detector.playerJump = player.GetComponent<PlayerJump>();
        if (Application.isPlaying)
            detector.Bind();

        // Preview the first round of the selected difficulty (Normal in the editor).
        garterController.SetRound(settings, Application.isPlaying ? currentLevel : 1, false);
    }

    void BuildHud(Canvas canvas)
    {
        // Landscape HUD. Everything lives inside the safe area (notches / punch holes / gesture bars):
        //   top-left  : SCORE chip + hearts          top-centre: LEVEL chip + round pips    top-right: pause
        //   bottom-left: move joystick               bottom-right: JUMP + SCISSOR / CARTWHEEL / SIRKO
        // The camera keeps the playfield (hero, holders, band, full jump height) in the free centre strip.
        Transform ct = safeArea != null ? (Transform)safeArea : canvas.transform;

        // ---- LEVEL chip (LEVEL 1 • EASY) ----
        Image banner = EnsurePanel(ct, "LevelBanner", UIKitStyle.Banner);
        UITheme.Place(banner.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -72f), new Vector2(600f, 108f));

        if (levelText == null)
            levelText = UITheme.CreateText(banner.transform, "LevelText", "LEVEL 1", 48f, UITheme.CreamSoft);

        levelText.gameObject.SetActive(true);
        levelText.transform.SetParent(banner.transform, false);
        UITheme.Place(levelText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 4f), new Vector2(540f, 90f));
        UITheme.StyleLabel(levelText, 48f, UITheme.CreamSoft, 0.12f);
        levelText.textWrappingMode = TextWrappingModes.NoWrap;
        levelText.enableAutoSizing = true; // long labels (e.g. LEVEL 10 • NORMAL) shrink instead of spilling
        levelText.fontSizeMin = 30f;
        levelText.fontSizeMax = 48f;

        BuildRoundPips(ct);

        // ---- SCORE chip: dark rounded panel, SCORE stacked over the number ----
        Image chip = EnsurePanel(ct, "ScoreChip", UIKitStyle.ChipDark);
        UITheme.Place(chip.rectTransform, new Vector2(0f, 1f), new Vector2(165f, -88f), new Vector2(270f, 150f));

        if (scoreText == null)
            scoreText = UITheme.CreateText(chip.transform, "ScoreText", "SCORE\n000", 52f, UITheme.CreamSoft);

        scoreText.gameObject.SetActive(true);
        scoreText.transform.SetParent(chip.transform, false);
        UITheme.Place(scoreText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 6f), new Vector2(250f, 140f));
        UITheme.StyleLabel(scoreText, 52f, UITheme.CreamSoft, 0f);
        scoreText.lineSpacing = -18f;
        scoreText.textWrappingMode = TextWrappingModes.NoWrap;

        // ---- hearts (next to the score) ----
        StyleHearts(ct);

        if (livesText != null)
            livesText.gameObject.SetActive(false);

        // ---- hit feedback badge (OUCH! / YOU HIT THE GARTER / lives left) ----
        BuildFeedbackBadge(ct);

        // ---- controls: joystick + JUMP + three skill buttons ----
        StyleControls(ct);

        // ---- Buwelo meter, short tips ----
        BuildMomentumMeter(ct);
        BuildToast(ct);
    }

    /// <summary>One pip per round of the chosen difficulty: cleared = yellow, current = white, later = dark.</summary>
    void BuildRoundPips(Transform ct)
    {
        Transform existing = ct.Find("RoundPips");
        RectTransform row = existing != null ? (RectTransform)existing : UITheme.CreateUI("RoundPips", ct);
        UITheme.Place(row, new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(520f, 40f));
        roundPips = row;

        for (int i = 0; i < MaxPips; i++)
        {
            // White pill sprite drawn whole (not sliced), tinted per state below.
            Image pip = EnsurePanel(row, "Pip" + (i + 1), UIKitStyle.Pill);
            pip.type = Image.Type.Simple;
            pip.raycastTarget = false;
        }
        RefreshRoundPips();
    }

    void RefreshRoundPips()
    {
        if (roundPips == null)
            return;

        int count = Mathf.Clamp(totalRounds, 1, MaxPips);
        const float gap = 46f;
        for (int i = 0; i < MaxPips; i++)
        {
            Transform t = roundPips.Find("Pip" + (i + 1));
            if (t == null) continue;
            bool used = i < count;
            t.gameObject.SetActive(used);
            if (!used) continue;

            int round = i + 1;
            bool cleared = round < currentLevel || (round == currentLevel && gameFinished && lives > 0);
            bool current = round == currentLevel && !cleared;
            Image img = t.GetComponent<Image>();
            float size = current ? 36f : 26f;
            UITheme.Place(img.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((i - (count - 1) * 0.5f) * gap, 0f), new Vector2(size, size));
            // Cleared = yellow, current = white with a brown ring look (bigger), later = dark; size marks "now" too.
            img.color = cleared ? (Color)UITheme.Yellow : current ? Color.white : new Color(0.16f, 0.12f, 0.2f, 0.75f);
        }
    }

    void StyleHearts(Transform ct)
    {
        GameObject[] hearts = { heart1, heart2, heart3 };
        Sprite heartSprite = UITheme.LoadSprite("UI/Icons/Heart");

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null)
                continue;

            Image img = hearts[i].GetComponent<Image>();
            if (img != null)
            {
                if (img.sprite == null)
                    img.sprite = heartSprite;
                img.type = Image.Type.Simple;
                img.color = Color.white;
                img.raycastTarget = false;
            }

            RectTransform rt = hearts[i].GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.SetParent(ct, false);
                hearts[i].transform.SetAsLastSibling();
                UITheme.Place(rt, new Vector2(0f, 1f), new Vector2(355f + i * 84f, -88f), new Vector2(72f, 72f));
            }
        }
    }

    void BuildFeedbackBadge(Transform ct)
    {
        // Top centre under the level chip: after a hit the hero is standing, so this strip is empty sky.
        Image badge = EnsurePanel(ct, "FeedbackBadge", UIKitStyle.Banner);
        UITheme.Place(badge.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -315f), new Vector2(760f, 240f));

        feedbackText = EnsureChildText(badge.transform, "FeedbackText", "OUCH!", 44f, UITheme.CreamSoft, 0.12f);
        UITheme.Place(feedbackText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 4f), new Vector2(720f, 224f));
        feedbackText.lineSpacing = -10f;

        feedbackBadge = badge.gameObject;
        feedbackBadge.SetActive(false);
    }

    /// <summary>
    /// Short, non-blocking message after a lost life (not game over). Words and the sad pose
    /// carry the meaning, so it does not rely on colour alone.
    /// </summary>
    void ShowHitFeedback()
    {
        if (playerArt != null)
            playerArt.Hold(PlayerArtState.Pose.Sad, 1.1f);

        if (feedbackBadge == null)
            return;

        if (toast != null)
            toast.SetActive(false); // same strip of sky; the hit message wins

        if (feedbackRoutine != null)
            StopCoroutine(feedbackRoutine);
        feedbackRoutine = StartCoroutine(FeedbackRoutine());
    }

    IEnumerator FeedbackRoutine()
    {
        feedbackBadge.SetActive(true);
        feedbackBadge.transform.SetAsLastSibling();

        string livesLine = lives == 1 ? "1 LIFE LEFT" : lives + " LIVES LEFT";
        feedbackText.text =
            "<size=92><color=#FFD24A>OUCH!</color></size>\n" + lastFailReason + "\n<size=36>" + livesLine + "</size>";
        UITheme.StyleLabel(feedbackText, 44f, UITheme.CreamSoft, 0.12f);

        yield return new WaitForSecondsRealtime(1.3f);

        feedbackBadge.SetActive(false);
        feedbackRoutine = null;
    }

    void HideFeedback()
    {
        if (feedbackRoutine != null)
        {
            StopCoroutine(feedbackRoutine);
            feedbackRoutine = null;
        }

        if (feedbackBadge != null && feedbackBadge.activeSelf)
            feedbackBadge.SetActive(false);
    }

    void Update()
    {
        if (Screen.width != fittedScreen.x || Screen.height != fittedScreen.y)
            FitWorldToScreen();

        UpdateMomentumMeter();
        UpdateHolderMoodsDuringPlay();

        if (toast != null && toast.activeSelf && Time.unscaledTime >= toastUntil)
            toast.SetActive(false);

        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("[GameManager] R pressed - restarting run");
            RestartGame();
        }
    }

    // ------------------------------------------------------------------
    // Holders' reactions, Buwelo meter, techniques (presentation of real state)
    // ------------------------------------------------------------------
    void SetHolderMood(HolderAnimator.Mood mood)
    {
        foreach (HolderAnimator h in holderAnims)
            if (h != null) h.SetMood(mood);
    }

    /// <summary>
    /// Between cards: calm while the player is in the air (the garter stays steady for the
    /// attempt), cheering while the player builds a running start, holding otherwise.
    /// Celebrating / Concerned / Raising are set by the gameplay events themselves.
    /// </summary>
    void UpdateHolderMoodsDuringPlay()
    {
        if (holderAnims.Length == 0 || roundBusy || gameFinished || playerJump == null)
            return;

        HolderAnimator.Mood current = holderAnims[0] != null ? holderAnims[0].Current : HolderAnimator.Mood.Holding;
        if (current == HolderAnimator.Mood.Concerned || current == HolderAnimator.Mood.Celebrating)
            return; // timed reactions finish on their own

        HolderAnimator.Mood want;
        if (garterController != null && garterController.IsRaising)
            want = HolderAnimator.Mood.Raising;
        else if (!playerJump.IsGrounded)
            want = HolderAnimator.Mood.Holding;
        else if (playerMovement != null && playerMovement.Momentum > 0.2f)
            want = HolderAnimator.Mood.Cheering;
        else
            want = HolderAnimator.Mood.Holding;

        if (want != current)
            SetHolderMood(want);
    }

    /// <summary>Which techniques the current band height allows (relative to the hero's height).</summary>
    void RefreshTechniqueUnlocks(bool announce)
    {
        if (techniques == null || settings == null)
            return;

        float half = garterController != null ? garterController.thickness * 0.5f : 0.11f;
        float bandAboveGround = settings.HeightForRound(currentLevel) + half - GroundTop();
        int added = techniques.UpdateUnlocks(bandAboveGround, HeroHeight);

        Debug.Log("[GameManager] Round " + currentLevel + ": band top " + (bandAboveGround / HeroHeight * 100f).ToString("0") +
                  "% of the hero's height - " + techniques.UnlockedCount + " technique(s) available");

        RefreshTechniqueSelector();

        if (announce && added > 0)
            ShowToast("NEW MOVE: " + techniques.Label((JumpTechniques.Technique)(techniques.UnlockedCount - 1)) + "!", 2.6f);
        else if (!announce && !shownBuweloTip)
        {
            shownBuweloTip = true;
            ShowToast("TIP: back up, run in, then JUMP\nfor a RUNNING START", 3.2f);
        }
    }

    void OnPlayerJumped()
    {
        if (techniques != null && techniques.LastFumbled)
            ShowToast("TOO SLOW! RUN IN FIRST", 1.6f);
        else if (playerJump.LastMomentum >= 0.95f)
            ShowToast("RUNNING START!", 1.0f);
    }

    void BuildMomentumMeter(Transform ct)
    {
        // Bottom centre, under the hero's feet and between the two control clusters.
        Image bg = EnsurePanel(ct, "MomentumMeter", UIKitStyle.ChipDark);
        UITheme.Place(bg.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 62f), new Vector2(440f, 50f));
        momentumMeter = bg.gameObject;

        Transform fillT = bg.transform.Find("Fill");
        Image fill = fillT != null ? fillT.GetComponent<Image>() : null;
        if (fill == null)
        {
            fill = UITheme.CreateImage(bg.transform, "Fill", UIKitStyle.Pill);
            fill.type = Image.Type.Simple;
        }
        fill.sprite = null;
        fill.color = UITheme.Yellow;
        fill.raycastTarget = false;
        RectTransform fr = fill.rectTransform;
        fr.anchorMin = new Vector2(0f, 0f);
        fr.anchorMax = new Vector2(0f, 1f);
        fr.pivot = new Vector2(0f, 0.5f);
        fr.offsetMin = new Vector2(8f, 9f);
        fr.offsetMax = new Vector2(8f, -9f);
        momentumFill = fill;

        momentumLabel = EnsureChildText(bg.transform, "Label", "RUN-UP", 28f, UITheme.CreamSoft, 0.12f);
        UITheme.Place(momentumLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(430f, 50f));
        momentumLabel.textWrappingMode = TextWrappingModes.NoWrap;
        momentumMeter.SetActive(false);
    }

    /// <summary>Shows the Buwelo run-up only while one is being built; the mechanic never depends on it.</summary>
    void UpdateMomentumMeter()
    {
        if (momentumMeter == null || playerMovement == null || playerJump == null)
            return;

        float m = playerJump.IsGrounded && playerMovement.RunningTowardGarter ? playerMovement.Momentum : 0f;
        bool show = m > 0.02f && InputEnabled;
        if (momentumMeter.activeSelf != show)
            momentumMeter.SetActive(show);
        if (!show)
            return;

        momentumFill.rectTransform.sizeDelta = new Vector2(m * 424f, momentumFill.rectTransform.sizeDelta.y);
        bool ready = m >= 0.95f;
        momentumFill.color = ready ? (Color)UITheme.Green : (Color)UITheme.Yellow;
        string text = ready ? "RUNNING START!" : "RUN-UP";
        if (momentumLabel.text != text)
            momentumLabel.text = text;
    }

    static readonly string[] SkillHints = { "", "+ A LITTLE", "RUN IN FIRST", "FULL RUN-UP" };

    /// <summary>
    /// Locked moves stay visible but greyed and untappable ("LOCKED"), so the four buttons never
    /// jump around; a move armed with keys 1-4 is tinted yellow.
    /// </summary>
    void RefreshTechniqueSelector()
    {
        int unlocked = techniques != null ? techniques.UnlockedCount : 1;
        int armed = techniques != null ? (int)techniques.Selected : 0;

        for (int i = 1; i < techniqueButtons.Length; i++)
        {
            Button b = techniqueButtons[i];
            if (b == null) continue;

            bool available = i < unlocked;
            b.interactable = available;
            ColorBlock cb = b.colors;
            cb.disabledColor = Color.white; // the locked grey below stays solid (the default tint is 50 % alpha)
            b.colors = cb;
            Image img = b.GetComponent<Image>();
            if (img != null)
                img.color = !available ? new Color(0.42f, 0.40f, 0.38f, 1f)
                          : armed == i ? (Color)UITheme.Yellow : Color.white;

            TMP_Text label = b.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                string name = techniques != null ? techniques.Label((JumpTechniques.Technique)i) : SkillNames[i];
                string hint = available ? SkillHints[i] : "LOCKED";
                string text = name + "\n<size=62%>" + hint + "</size>";
                if (label.text != text)
                    label.text = text;
                label.alpha = available ? 1f : 0.85f;
            }
        }
    }

    static readonly string[] SkillNames = { "JUMP", "SCISSOR", "CARTWHEEL", "SIRKO" };

    void BuildToast(Transform ct)
    {
        Image badge = EnsurePanel(ct, "Toast", UIKitStyle.Ribbon);
        UITheme.Place(badge.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -250f), new Vector2(780f, 110f));
        toastText = EnsureChildText(badge.transform, "ToastText", "", 34f, UITheme.CreamSoft, 0.12f);
        UITheme.Place(toastText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(740f, 100f));
        toastText.enableAutoSizing = true;
        toastText.fontSizeMin = 22f;
        toastText.fontSizeMax = 34f;
        toastText.lineSpacing = -8f;
        toast = badge.gameObject;
        toast.SetActive(false);
    }

    /// <summary>Short non-blocking tip ("NEW MOVE", "RUNNING START!", "TOO SLOW").</summary>
    void ShowToast(string message, float seconds)
    {
        if (toast == null || !Application.isPlaying)
            return;
        toastText.text = message;
        toast.SetActive(true);
        toast.transform.SetAsLastSibling();
        UITheme.StyleLabel(toastText, 34f, UITheme.CreamSoft, 0.12f);
        toastUntil = Time.unscaledTime + seconds;
    }

    /// <summary>
    /// Bottom-left: drag joystick. Bottom-right: JUMP (normal jump, scene-wired to PlayerJump.Jump)
    /// and one button per move - SCISSOR, CARTWHEEL, SIRKO - each performing that move at once.
    /// The old portrait arrow buttons and MOVE list are retired (hidden / removed).
    /// </summary>
    void StyleControls(Transform ct)
    {
        Button jump = FindButton("JUMP");
        if (jump != null)
        {
            jump.transform.SetParent(ct, false);
            UITheme.StyleButton(jump, UIKitStyle.Primary, "JUMP!");
            UITheme.Place(jump.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(-170f, 150f), new Vector2(260f, 236f));
            TMP_Text label = jump.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                label.text = "JUMP!";
                UITheme.StyleLabel(label, 60f, UITheme.DeepBrown, 0.1f);
                UITheme.Place(label.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(240f, 220f));
                label.textWrappingMode = TextWrappingModes.NoWrap;
            }
            techniqueButtons[0] = jump;

            Transform cue = jump.transform.parent.Find("TapToJumpCue");
            if (cue != null)
                UITheme.DestroySafe(cue.gameObject);
        }
        else
        {
            Debug.LogWarning("[GameManager] JUMP button not found");
        }

        // SCISSOR (top), CARTWHEEL, SIRKO (bottom) in a column left of JUMP.
        float[] ys = { 0f, 338f, 222f, 106f };
        for (int i = 1; i < 4; i++)
        {
            JumpTechniques.Technique technique = (JumpTechniques.Technique)i;
            Button b = UITheme.EnsureButton(ct, "Skill_" + SkillNames[i], UIKitStyle.Secondary, SkillNames[i], 38f,
                () => { if (playerJump != null) playerJump.JumpWith(technique); });
            UITheme.Place(b.GetComponent<RectTransform>(), new Vector2(1f, 0f), new Vector2(-418f, ys[i]), new Vector2(220f, 104f));
            TMP_Text label = b.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                UITheme.StyleLabel(label, 38f, UITheme.CreamSoft, 0.1f);
                UITheme.Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(204f, 96f));
                label.richText = true;
                label.lineSpacing = -14f;
                label.textWrappingMode = TextWrappingModes.NoWrap;
                label.enableAutoSizing = true;
                label.fontSizeMin = 22f;
                label.fontSizeMax = 38f;
            }
            techniqueButtons[i] = b;
        }

        BuildJoystick(ct);

        // Retired portrait controls: the arrows are replaced by the joystick, the MOVE list by the buttons.
        foreach (string old in new[] { "LeftButton", "RightButton" })
        {
            Button arrow = FindButton(old);
            if (arrow != null)
                arrow.gameObject.SetActive(false);
        }
        Transform oldPanel = ct.Find("TechniquePanel");
        if (oldPanel != null)
            UITheme.DestroySafe(oldPanel.gameObject);

        RefreshTechniqueSelector();
    }

    void BuildJoystick(Transform ct)
    {
        // Zone = big transparent touch area; Track = the visible groove; Knob = the thumb.
        Transform existing = ct.Find("MoveJoystick");
        RectTransform zone = existing != null ? (RectTransform)existing : UITheme.CreateUI("MoveJoystick", ct);
        UITheme.Place(zone, new Vector2(0f, 0f), new Vector2(250f, 170f), new Vector2(440f, 300f));
        Image hit = zone.GetComponent<Image>();
        if (hit == null)
            hit = zone.gameObject.AddComponent<Image>();
        hit.sprite = null;
        hit.color = new Color(1f, 1f, 1f, 0f); // invisible, still catches touches
        hit.raycastTarget = true;

        Image track = EnsurePanel(zone, "Track", UIKitStyle.ChipDark);
        track.raycastTarget = false;
        UITheme.Place(track.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(380f, 128f));

        TMP_Text left = EnsureChildText(track.transform, "LeftMark", "<", 64f, UITheme.CreamSoft, 0.1f);
        UITheme.Place(left.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-150f, 4f), new Vector2(70f, 110f));
        TMP_Text right = EnsureChildText(track.transform, "RightMark", ">", 64f, UITheme.CreamSoft, 0.1f);
        UITheme.Place(right.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(150f, 4f), new Vector2(70f, 110f));
        left.richText = false;
        right.richText = false;
        left.raycastTarget = false;
        right.raycastTarget = false;

        Image knob = EnsurePanel(track.transform, "Knob", UIKitStyle.Arrow);
        knob.raycastTarget = false;
        UITheme.Place(knob.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150f, 150f));
        TMP_Text knobLabel = EnsureChildText(knob.transform, "Label", "MOVE", 30f, UITheme.CreamSoft, 0.1f);
        UITheme.Place(knobLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 4f), new Vector2(140f, 60f));
        knobLabel.raycastTarget = false;

        VirtualJoystick stick = zone.GetComponent<VirtualJoystick>();
        if (stick == null)
            stick = zone.gameObject.AddComponent<VirtualJoystick>();
        stick.track = track.rectTransform;
        stick.knob = knob.rectTransform;
        stick.radius = 115f;
        if (player != null)
            stick.playerMovement = player.GetComponent<PlayerMovement>();
    }

    /// <summary>Handles to the texts of one result card that change at runtime.</summary>
    class EndCard
    {
        public TMP_Text title;
        public TMP_Text sub;
        public TMP_Text score;
    }

    void StyleEndPanels(Canvas canvas)
    {
        if (winPanel == null) winPanel = GameObject.Find("WinPanel");
        if (gameOverPanel == null) gameOverPanel = GameObject.Find("GameOverPanel");

        // Final victory: shown only after the last round of the chosen difficulty.
        EndCard win = StyleEndPanel(
            winPanel, "WinText", "YOU WIN!", "ALL ROUNDS CLEARED",
            UITheme.Yellow, "UI/Icons/Boy_Celebrate",
            "PlayAgainButton", "PLAY AGAIN", UIKitStyle.Primary, true);
        if (win != null)
        {
            winTitleText = win.title;
            winSubText = win.sub;
            winScoreText = win.score;
            winTitleColor = UITheme.Yellow;
        }

        // Game over: shown only when the last life is lost.
        EndCard lose = StyleEndPanel(
            gameOverPanel, "GameOverText", "TRY AGAIN!", ReasonHitGarter,
            UITheme.Red, "UI/Icons/Boy_Sad",
            "RestartButton", "RETRY", UIKitStyle.Secondary, true);
        if (lose != null)
        {
            loseTitleText = lose.title;
            loseSubText = lose.sub;
            loseScoreText = lose.score;
            loseTitleColor = UITheme.Red;
        }

        // Round cleared: shown after every successful jump except the last one.
        roundClearedPanel = CreateRoundClearedPanel(canvas.transform);
        EndCard round = StyleEndPanel(
            roundClearedPanel, "RoundTitle", "NICE JUMP!", "ROUND CLEARED",
            UITheme.Yellow, "UI/Icons/Boy_Celebrate",
            "ContinueButton", "CONTINUE", UIKitStyle.Primary, false);
        if (roundClearedPanel != null)
            UITheme.Wire(FindButtonIn(roundClearedPanel.transform, "ContinueButton"), ContinueToNextRound);

        if (round != null)
        {
            roundTitleText = round.title;
            roundSubText = round.sub;
            roundScoreText = round.score;
        }

        UpdateEndPanelScores();
    }

    GameObject CreateRoundClearedPanel(Transform canvas)
    {
        Transform existing = canvas.Find("RoundClearedPanel");
        if (existing != null)
            return existing.gameObject;

        Image panel = UITheme.CreateImage(canvas, "RoundClearedPanel", UIKitStyle.Panel);
        UITheme.CreateText(panel.transform, "RoundTitle", "NICE JUMP!", 104f, UITheme.Yellow, 0.22f);
        UITheme.CreateButton(panel.transform, "ContinueButton", UIKitStyle.Primary, "CONTINUE", 74f, null);
        panel.gameObject.SetActive(false);
        return panel.gameObject;
    }

    /// <summary>Centre of the text / button column of the landscape result cards.</summary>
    const float RightColumnX = 235f;

    EndCard StyleEndPanel(
        GameObject panel, string titleObjectName, string title, string subtitle,
        Color32 titleColor, string iconPath,
        string buttonName, string buttonLabel, UIKitStyle buttonKit,
        bool addMenuButton)
    {
        if (panel == null)
        {
            Debug.LogWarning("[GameManager] Result panel for '" + title + "' not found");
            return null;
        }

        EndCard card = new EndCard();

        Image bg = panel.GetComponent<Image>();
        UITheme.StylePanel(bg, UIKitStyle.Panel);
        if (bg != null)
            bg.raycastTarget = true; // the card itself swallows stray taps
        // Landscape card: the hero's pose on the left, title / ribbon / score / buttons on the right.
        UITheme.Place(panel.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1500f, 840f));

        TMP_Text titleText = FindChildText(panel.transform, titleObjectName);
        if (titleText != null)
        {
            titleText.transform.SetParent(panel.transform, false);
            titleText.text = title;
            titleText.lineSpacing = -12f;
            UITheme.Place(titleText.rectTransform, new Vector2(0.5f, 1f), new Vector2(RightColumnX, -150f), new Vector2(900f, 180f));
            UITheme.StyleLabel(titleText, 104f, titleColor, 0.22f);
            card.title = titleText;
        }

        // Subtitle on a red ribbon, like the reference's "ROUND CLEARED" strip.
        Image ribbon = EnsurePanel(panel.transform, "SubRibbon", UIKitStyle.Ribbon);
        UITheme.Place(ribbon.rectTransform, new Vector2(0.5f, 1f), new Vector2(RightColumnX, -305f), new Vector2(760f, 106f));

        Transform oldSub = panel.transform.Find("SubText");
        if (oldSub != null && oldSub.parent != ribbon.transform)
            oldSub.SetParent(ribbon.transform, false);

        TMP_Text sub = EnsureChildText(ribbon.transform, "SubText", subtitle, 44f, UITheme.CreamSoft, 0.1f);
        UITheme.Place(sub.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 4f), new Vector2(730f, 96f));
        sub.textWrappingMode = TextWrappingModes.NoWrap;
        sub.enableAutoSizing = true;
        sub.fontSizeMin = 28f;
        sub.fontSizeMax = 44f;
        card.sub = sub;

        Sprite iconSprite = UITheme.LoadSprite(iconPath);
        if (iconSprite != null)
        {
            Transform existingIcon = panel.transform.Find("Icon");
            Image icon = existingIcon != null ? existingIcon.GetComponent<Image>() : null;
            if (icon == null)
                icon = UITheme.CreateSpriteImage(panel.transform, "Icon", iconSprite);
            icon.sprite = iconSprite;
            icon.preserveAspect = true;
            UITheme.Place(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-480f, -10f), new Vector2(400f, 600f));
        }

        Image chip = EnsurePanel(panel.transform, "PanelScoreChip", UIKitStyle.ChipDark);
        UITheme.Place(chip.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(RightColumnX, -30f), new Vector2(360f, 160f));

        TMP_Text scoreLabel = EnsureChildText(chip.transform, "PanelScore", "SCORE\n000", 44f, UITheme.CreamSoft, 0f);
        UITheme.Place(scoreLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 6f), new Vector2(340f, 150f));
        scoreLabel.lineSpacing = -18f;
        card.score = scoreLabel;

        Button button = FindButtonIn(panel.transform, buttonName);
        if (button != null)
        {
            UITheme.StyleButton(button, buttonKit, buttonLabel);
            // With a MAIN MENU button the two sit side by side; otherwise the action is centred.
            Vector2 at = addMenuButton ? new Vector2(RightColumnX - 220f, -240f) : new Vector2(RightColumnX, -240f);
            float width = addMenuButton ? 460f : 600f;
            UITheme.Place(button.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), at, new Vector2(width, 180f));
            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                float labelSize = addMenuButton ? 58f : 70f; // "PLAY AGAIN" must fit the 460-wide button
                UITheme.StyleLabel(label, labelSize, buttonKit == UIKitStyle.Primary ? UITheme.DeepBrown : UITheme.CreamSoft, 0.12f);
                UITheme.Place(label.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width - 20f, 180f));
                label.enableAutoSizing = false;
                label.textWrappingMode = TextWrappingModes.NoWrap;
            }
        }
        else
        {
            Debug.LogWarning("[GameManager] " + buttonName + " not found in " + panel.name);
        }

        if (addMenuButton)
        {
            // Both end screens also need a way back to the menu (design brief).
            Button menuButton = EnsurePanelButton(panel.transform, "MenuButton", "MAIN MENU", UIKitStyle.Arrow);
            UITheme.Place(menuButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(RightColumnX + 245f, -240f), new Vector2(400f, 160f));

            TMP_Text menuLabel = menuButton.GetComponentInChildren<TMP_Text>(true);
            if (menuLabel != null)
            {
                UITheme.StyleLabel(menuLabel, 48f, UITheme.CreamSoft, 0.1f);
                UITheme.Place(menuLabel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(380f, 160f));
            }
        }

        panel.SetActive(false);
        return card;
    }

    /// <summary>Opens a result card modally (dim behind it, pause button hidden).</summary>
    void ShowEndCard(GameObject panel, TMP_Text title, Color32 titleColor)
    {
        if (panel == null)
            return;

        UITheme.ShowModal(modalScrim, panel);

        // TMP outlines can only be applied once the object has been enabled.
        if (title != null)
            UITheme.StyleTitle(title, 104f, titleColor);

        if (pauseMenu != null)
            pauseMenu.SetButtonVisible(false);
    }

    void HideEndCard(GameObject panel)
    {
        UITheme.HideModal(modalScrim, panel);

        if (pauseMenu != null)
            pauseMenu.SetButtonVisible(true);
    }

    // ------------------------------------------------------------------
    // Small helpers
    // ------------------------------------------------------------------
    Image EnsurePanel(Transform parent, string childName, UIKitStyle kit)
    {
        Transform existing = parent.Find(childName);
        Image img = existing != null ? existing.GetComponent<Image>() : null;

        if (img == null)
            img = UITheme.CreateImage(parent, childName, kit);

        return UITheme.StylePanel(img, kit);
    }

    TMP_Text EnsureChildText(Transform parent, string childName, string content, float size, Color32 color, float outline)
    {
        Transform existing = parent.Find(childName);
        TMP_Text text = existing != null ? existing.GetComponent<TMP_Text>() : null;

        if (text == null)
            text = UITheme.CreateText(parent, childName, content, size, color, outline);

        text.gameObject.SetActive(true);
        text.text = content;
        return UITheme.StyleLabel(text, size, color, outline);
    }

    TMP_Text FindChildText(Transform parent, string childName)
    {
        TMP_Text[] texts = parent.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text text in texts)
        {
            if (text.gameObject.name == childName)
                return text;
        }
        return null;
    }

    Button FindButton(string objectName)
    {
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Button button in buttons)
        {
            if (button.gameObject.name == objectName)
                return button;
        }
        return null;
    }

    Button FindButtonIn(Transform parent, string objectName)
    {
        Button[] buttons = parent.GetComponentsInChildren<Button>(true);
        foreach (Button button in buttons)
        {
            if (button.gameObject.name == objectName)
                return button;
        }
        return null;
    }

    /// <summary>Creates (once) a themed button inside a panel and (re)wires it to the main menu.</summary>
    Button EnsurePanelButton(Transform parent, string childName, string label, UIKitStyle kit)
    {
        Transform existing = parent.Find(childName);
        Button button = existing != null ? existing.GetComponent<Button>() : null;

        if (button == null)
        {
            Image img = UITheme.CreateImage(parent, childName, kit);
            button = img.gameObject.AddComponent<Button>();
            button.targetGraphic = img;
            UITheme.CreateText(img.transform, "Label", label, 46f, UITheme.CreamSoft);
        }

        UITheme.StyleButton(button, kit, label);
        UITheme.Wire(button, ReturnToMainMenu); // code listeners are not saved with the scene
        return button;
    }

    // ------------------------------------------------------------------
    // Scene actions (wired to the end-panel buttons)
    // ------------------------------------------------------------------
    public void RestartGame()
    {
        if (!BeginSceneLoad())
            return;

        Debug.Log("[GameManager] RETRY pressed - reloading scene");
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void PlayAgain()
    {
        if (!BeginSceneLoad())
            return;

        Debug.Log("[GameManager] PLAY AGAIN pressed - reloading scene");
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ReturnToMainMenu()
    {
        if (!BeginSceneLoad())
            return;

        Debug.Log("[GameManager] MAIN MENU pressed - loading MainMenu scene");
        SceneManager.LoadScene("MainMenu");
    }

    /// <summary>One scene change per tap: repeated RETRY / MENU presses are ignored.</summary>
    bool BeginSceneLoad()
    {
        if (sceneLoading)
            return false;

        sceneLoading = true;
        inputEnabled = false;
        Time.timeScale = 1f;
        return true;
    }
}
