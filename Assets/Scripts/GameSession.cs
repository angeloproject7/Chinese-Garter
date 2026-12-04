using UnityEngine;

public enum GameDifficulty
{
    Easy = 0,
    Normal = 1,
    Hard = 2
}

/// <summary>
/// Survives the MainMenu -> Game scene switch: the menu writes the picked
/// difficulty, GameManager reads it. Falls back to Normal (and to built-in
/// defaults) when the Game scene is played directly from the editor.
/// </summary>
public static class GameSession
{
    public const string ResourceFolder = "Difficulty/";

    static GameDifficulty difficulty = GameDifficulty.Normal;
    static DifficultySettings cached;

    public static GameDifficulty Difficulty
    {
        get { return difficulty; }
    }

    /// <summary>The settings asset for the current difficulty (never null).</summary>
    public static DifficultySettings Selected
    {
        get
        {
            if (cached == null)
                cached = Load(difficulty);

            return cached;
        }
    }

    public static void Select(GameDifficulty value)
    {
        difficulty = value;
        cached = null;

        Debug.Log("[GameSession] Difficulty set to " + value);
    }

    public static void Select(GameDifficulty value, DifficultySettings settings)
    {
        difficulty = value;
        cached = settings != null ? settings : Load(value);

        Debug.Log("[GameSession] Difficulty set to " + value +
                  (settings != null ? " (" + settings.label + ")" : " (loaded from Resources)"));
    }

    public static DifficultySettings Load(GameDifficulty value)
    {
        DifficultySettings settings = Resources.Load<DifficultySettings>(ResourceFolder + value);

        if (settings != null)
            return settings;

        Debug.LogWarning("[GameSession] No Difficulty asset for " + value +
                         " - using built-in fallback values");

        // Fallback keeps the game playable if the assets are missing.
        settings = ScriptableObject.CreateInstance<DifficultySettings>();
        settings.label = value.ToString();
        settings.startHeight = 0.45f + 0.2f * (int)value;
        settings.heightStep = 0.1f + 0.03f * (int)value;
        settings.rounds = 4 + (int)value;
        settings.lives = 5 - 2 * (int)value;
        settings.maxHeight = 1.5f;
        settings.jumpForce = 11f;
        settings.gravityScale = 2f;
        return settings;
    }
}
