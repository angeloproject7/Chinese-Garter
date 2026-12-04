using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// In-game pause: a round pause button in the HUD and a modal card with
/// RESUME / RESTART / volume rows / MAIN MENU. Freezes the game with Time.timeScale
/// and reports IsPaused so GameManager can block jump input.
/// Restart and Main Menu reuse GameManager's existing scene actions.
/// The Android back button (Escape) and the app going to the background also pause.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    public bool IsPaused { get; private set; }

    private GameManager game;
    private GameObject scrim;
    private GameObject card;
    private Button pauseButton;
    private TMP_Text title;

    public void Build(GameManager owner, Canvas canvas, RectTransform safeArea)
    {
        game = owner;

        pauseButton = UITheme.EnsureIconButton(safeArea, "PauseButton", "UI/Icons/Icon_Pause", Pause);
        UITheme.Place(pauseButton.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(-95f, -120f), new Vector2(140f, 140f));

        scrim = UITheme.CreateScrim(canvas.transform, "PauseScrim");

        Image panel = UITheme.EnsureImage(canvas.transform, "PausePanel", UIKitStyle.Panel);
        UITheme.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(940f, 1420f));
        panel.raycastTarget = true;
        card = panel.gameObject;

        title = UITheme.EnsureText(card.transform, "Title", "PAUSED", 104f, UITheme.Orange, 0.22f);
        UITheme.StyleTitle(title, 104f, UITheme.Orange);
        UITheme.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(860f, 170f));

        Button resume = UITheme.EnsureButton(card.transform, "ResumeButton", UIKitStyle.Primary, "RESUME", 74f, Resume);
        UITheme.Place(resume.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0f, -370f), new Vector2(680f, 190f));

        Button restart = UITheme.EnsureButton(card.transform, "RestartButton", UIKitStyle.Secondary, "RESTART", 60f, Restart);
        UITheme.Place(restart.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0f, -575f), new Vector2(600f, 160f));

        SettingsUI.BuildVolumeRows(card.transform, -150f, -320f);

        Button menu = UITheme.EnsureButton(card.transform, "MenuButton", UIKitStyle.Arrow, "MAIN MENU", 50f, GoToMainMenu);
        UITheme.Place(menu.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(0f, 140f), new Vector2(560f, 150f));

        card.SetActive(false);
    }

    private void Update()
    {
        // Android back button arrives as Escape.
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused) Resume();
            else Pause();
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
            Pause();
    }

    public void Pause()
    {
        if (IsPaused || game == null || !game.CanPause)
            return;

        IsPaused = true;
        Time.timeScale = 0f;
        UITheme.ShowModal(scrim, card);
        Debug.Log("[PauseMenu] Paused");
    }

    public void Resume()
    {
        if (!IsPaused)
            return;

        IsPaused = false;
        Time.timeScale = 1f;
        UITheme.HideModal(scrim, card);
        Debug.Log("[PauseMenu] Resumed");
    }

    private void Restart()
    {
        IsPaused = false;
        game.RestartGame(); // resets timeScale and reloads the run
    }

    private void GoToMainMenu()
    {
        IsPaused = false;
        game.ReturnToMainMenu();
    }

    /// <summary>The pause button is hidden while an end/round card owns the screen.</summary>
    public void SetButtonVisible(bool visible)
    {
        if (pauseButton != null)
            pauseButton.gameObject.SetActive(visible);
    }
}
