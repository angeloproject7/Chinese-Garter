using System;
using System.Text;
using UnityEngine;

/// <summary>
/// Saved player data (PT5): one local, offline player profile on this device.
///
/// What is stored (PlayerPrefs key "cg.profile.v1", JSON):
///   id               random local identifier (Guid) - not linked to any account or person
///   displayName      1-16 characters chosen by the player (letters, digits, space, - _ .)
///   bestScore        best score of any finished run (0 .. rounds x 100)
///   highestRound     highest round cleared in any run (0 .. rounds of that difficulty)
///   bestDifficulty   difficulty of the best score
///   lastDifficulty   difficulty of the last finished run
///   gamesPlayed, wins, createdUtc, updatedUtc
///
/// Rules (see Project_Submission/Week_13/PT5):
/// - No online service, no account, no password, no credentials, no personal data beyond a nickname.
/// - Every value read from disk is validated. Missing data -> a new default profile. Unreadable or
///   tampered data -> the raw text is kept under "cg.profile.v1.corrupt" for inspection, a new
///   default profile is started and LastMessage explains what happened. Out-of-range numbers are
///   clamped and reported ("repaired").
/// - Results are only recorded from GameManager's real end of run and are validated against the
///   rules (score must be a multiple of 100 and fit the rounds cleared).
/// </summary>
public static class PlayerProfile
{
    public const string StorageKey = "cg.profile.v1";
    public const string CorruptKey = "cg.profile.v1.corrupt";
    public const int SchemaVersion = 1;
    public const int MinNameLength = 1;
    public const int MaxNameLength = 16;
    public const int MaxRounds = 50;          // far above any difficulty (Hard = 6)
    public const int PointsPerRound = 100;    // GameManager: each clear = +100
    public const string DefaultName = "PLAYER";

    public enum LoadStatus { NotLoaded, Created, Loaded, Repaired, Corrupted }

    /// <summary>Storage backend (PlayerPrefs on device, in-memory in tests).</summary>
    public interface IStorage
    {
        string Read(string key);           // null when missing
        void Write(string key, string value);
        void Delete(string key);
    }

    public sealed class PlayerPrefsStorage : IStorage
    {
        public string Read(string key) { return PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null; }
        public void Write(string key, string value) { PlayerPrefs.SetString(key, value); PlayerPrefs.Save(); }
        public void Delete(string key) { PlayerPrefs.DeleteKey(key); PlayerPrefs.Save(); }
    }

    [Serializable]
    public class Data
    {
        public int schemaVersion = SchemaVersion;
        public string id = "";
        public string displayName = DefaultName;
        public int bestScore;
        public int highestRound;
        public string bestDifficulty = "";
        public string lastDifficulty = "";
        public int gamesPlayed;
        public int wins;
        public string createdUtc = "";
        public string updatedUtc = "";

        public Data Clone() { return (Data)MemberwiseClone(); }
    }

    /// <summary>Result of a check: Ok, the cleaned value, and a message a player can read.</summary>
    public struct Result
    {
        public bool Ok;
        public string Message;
        public string Value;
        public static Result Fail(string message) { return new Result { Ok = false, Message = message }; }
        public static Result Success(string message, string value = null) { return new Result { Ok = true, Message = message, Value = value }; }
    }

    static IStorage storage = new PlayerPrefsStorage();
    static Data current;

    public static LoadStatus Status { get; private set; }

    /// <summary>Last message for the player (what was loaded, repaired, saved or refused).</summary>
    public static string LastMessage { get; private set; } = "";

    /// <summary>Raised after any change (HUD / menu refresh).</summary>
    public static event Action Changed;

    /// <summary>The loaded profile (loads on first use). Treat as read-only; use the methods to change it.</summary>
    public static Data Current
    {
        get
        {
            if (current == null)
                Load();
            return current;
        }
    }

    /// <summary>Tests swap in an in-memory backend; null restores PlayerPrefs.</summary>
    public static void UseStorage(IStorage backend)
    {
        storage = backend ?? new PlayerPrefsStorage();
        current = null;
        Status = LoadStatus.NotLoaded;
        LastMessage = "";
    }

    // ------------------------------------------------------------------
    // Load / save
    // ------------------------------------------------------------------
    public static LoadStatus Load()
    {
        string raw = null;
        try
        {
            raw = storage.Read(StorageKey);
        }
        catch (Exception e)
        {
            Debug.LogWarning("[PlayerProfile] Could not read saved profile: " + e.Message);
        }

        if (string.IsNullOrWhiteSpace(raw)) // nothing usable saved = missing, not corrupted
        {
            current = NewProfile();
            Status = LoadStatus.Created;
            LastMessage = "New player profile created.";
            Save();
            Debug.Log("[PlayerProfile] No saved profile - created " + current.id);
            Notify();
            return Status;
        }

        Data parsed;
        string problem;
        bool repaired;
        if (!TryParse(raw, out parsed, out repaired, out problem))
        {
            // Keep the unreadable text for inspection, start fresh, tell the player.
            TryWrite(CorruptKey, raw);
            current = NewProfile();
            Status = LoadStatus.Corrupted;
            LastMessage = "Saved profile could not be read (" + problem + "). A new profile was started.";
            Save();
            Debug.LogWarning("[PlayerProfile] " + LastMessage);
            Notify();
            return Status;
        }

        current = parsed;
        Status = repaired ? LoadStatus.Repaired : LoadStatus.Loaded;
        LastMessage = repaired ? "Some saved values were out of range and were corrected (" + problem + ")." : "";
        if (repaired)
        {
            Save();
            Debug.LogWarning("[PlayerProfile] " + LastMessage);
        }
        Notify();
        return Status;
    }

    /// <summary>
    /// Parses and validates saved JSON. False = unusable (corrupted). repaired = usable after
    /// clamping / fixing fields; problem describes the first issue found.
    /// </summary>
    public static bool TryParse(string json, out Data data, out bool repaired, out string problem)
    {
        data = null;
        repaired = false;
        problem = "";

        if (string.IsNullOrWhiteSpace(json))
        {
            problem = "empty data";
            return false;
        }

        string trimmed = json.Trim();
        if (!trimmed.StartsWith("{") || !trimmed.EndsWith("}"))
        {
            problem = "not a profile record";
            return false;
        }

        try
        {
            data = JsonUtility.FromJson<Data>(trimmed);
        }
        catch (Exception e)
        {
            problem = "invalid JSON: " + e.Message;
            data = null;
            return false;
        }

        if (data == null)
        {
            problem = "invalid JSON";
            return false;
        }

        if (data.schemaVersion > SchemaVersion || data.schemaVersion < 1)
        {
            problem = "unknown save version " + data.schemaVersion;
            data = null;
            return false;
        }

        // Field-by-field validation; fix what can be fixed safely.
        var issues = new StringBuilder();

        Guid parsedId;
        if (string.IsNullOrEmpty(data.id) || !Guid.TryParse(data.id, out parsedId))
        {
            data.id = Guid.NewGuid().ToString("N");
            Note(issues, "missing id");
        }

        Result name = ValidateName(data.displayName);
        if (!name.Ok)
        {
            data.displayName = DefaultName;
            Note(issues, "invalid name");
        }
        else if (name.Value != data.displayName)
        {
            data.displayName = name.Value;
            Note(issues, "name cleaned");
        }

        if (data.bestScore < 0) { data.bestScore = 0; Note(issues, "negative score"); }
        if (data.bestScore > MaxRounds * PointsPerRound) { data.bestScore = MaxRounds * PointsPerRound; Note(issues, "score too high"); }
        if (data.bestScore % PointsPerRound != 0) { data.bestScore -= data.bestScore % PointsPerRound; Note(issues, "score not a multiple of " + PointsPerRound); }

        if (data.highestRound < 0) { data.highestRound = 0; Note(issues, "negative round"); }
        if (data.highestRound > MaxRounds) { data.highestRound = MaxRounds; Note(issues, "round too high"); }

        if (data.gamesPlayed < 0) { data.gamesPlayed = 0; Note(issues, "negative games"); }
        if (data.wins < 0) { data.wins = 0; Note(issues, "negative wins"); }
        if (data.wins > data.gamesPlayed) { data.wins = data.gamesPlayed; Note(issues, "more wins than games"); }

        if (!IsDifficultyName(data.bestDifficulty)) { data.bestDifficulty = ""; if (data.bestScore > 0) Note(issues, "unknown difficulty"); }
        if (!IsDifficultyName(data.lastDifficulty)) data.lastDifficulty = "";

        repaired = issues.Length > 0;
        problem = issues.ToString();
        return true;
    }

    public static void Save()
    {
        if (current == null)
            return;
        current.updatedUtc = DateTime.UtcNow.ToString("o");
        TryWrite(StorageKey, JsonUtility.ToJson(current));
    }

    static void TryWrite(string key, string value)
    {
        try
        {
            storage.Write(key, value);
        }
        catch (Exception e)
        {
            LastMessage = "Could not save the profile on this device (" + e.Message + ").";
            Debug.LogWarning("[PlayerProfile] " + LastMessage);
        }
    }

    // ------------------------------------------------------------------
    // Changes
    // ------------------------------------------------------------------

    /// <summary>Checks a nickname. Value = the cleaned name (trimmed, single spaces, upper case).</summary>
    public static Result ValidateName(string input)
    {
        if (input == null)
            return Result.Fail("Please enter a name.");

        // Collapse whitespace and trim.
        var sb = new StringBuilder();
        bool space = false;
        foreach (char c in input.Trim())
        {
            if (char.IsWhiteSpace(c))
            {
                if (!space) sb.Append(' ');
                space = true;
                continue;
            }
            space = false;
            sb.Append(c);
        }
        string name = sb.ToString().ToUpperInvariant();

        if (name.Length < MinNameLength)
            return Result.Fail("Please enter a name.");
        if (name.Length > MaxNameLength)
            return Result.Fail("Name is too long (max " + MaxNameLength + " characters).");

        foreach (char c in name)
        {
            bool ok = (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == ' ' || c == '-' || c == '_' || c == '.';
            if (!ok)
                return Result.Fail("Use letters, numbers, spaces, - _ or . only.");
        }

        return Result.Success("Name OK.", name);
    }

    public static Result SetDisplayName(string input)
    {
        Result r = ValidateName(input);
        if (!r.Ok)
        {
            LastMessage = r.Message;
            Notify();
            return r;
        }

        Current.displayName = r.Value;
        Save();
        LastMessage = "Name saved.";
        Debug.Log("[PlayerProfile] Display name set to " + r.Value);
        Notify();
        return Result.Success(LastMessage, r.Value);
    }

    /// <summary>
    /// Records a finished run. Refuses impossible results instead of saving them:
    /// negative score, round outside 0..roundsInMode, score that does not match the rounds cleared.
    /// Message says whether it was a new best.
    /// </summary>
    public static Result RecordRun(GameDifficulty difficulty, int score, int roundsCleared, int roundsInMode, bool won)
    {
        if (roundsInMode < 1 || roundsInMode > MaxRounds)
            return Refuse("Run not saved: invalid number of rounds (" + roundsInMode + ").");
        if (score < 0)
            return Refuse("Run not saved: negative score.");
        if (roundsCleared < 0 || roundsCleared > roundsInMode)
            return Refuse("Run not saved: invalid round " + roundsCleared + ".");
        if (score != roundsCleared * PointsPerRound)
            return Refuse("Run not saved: score " + score + " does not match " + roundsCleared + " rounds cleared.");
        if (won && roundsCleared != roundsInMode)
            return Refuse("Run not saved: a win must clear every round.");

        Data d = Current;
        d.gamesPlayed++;
        if (won) d.wins++;
        d.lastDifficulty = difficulty.ToString();

        bool newBest = score > d.bestScore;
        if (newBest)
        {
            d.bestScore = score;
            d.bestDifficulty = difficulty.ToString();
        }
        if (roundsCleared > d.highestRound)
            d.highestRound = roundsCleared;

        Save();
        LastMessage = newBest ? "NEW BEST: " + score : "BEST: " + d.bestScore;
        Debug.Log("[PlayerProfile] Run recorded (" + difficulty + ", score " + score + ", rounds " + roundsCleared +
                  (won ? ", won" : "") + ") " + LastMessage);
        Notify();
        return Result.Success(LastMessage, newBest ? "best" : null);
    }

    /// <summary>Deletes the saved profile and starts a fresh one (new id, default name, no scores).</summary>
    public static void ResetProfile()
    {
        try
        {
            storage.Delete(StorageKey);
            storage.Delete(CorruptKey);
        }
        catch (Exception e)
        {
            Debug.LogWarning("[PlayerProfile] Reset could not delete saved data: " + e.Message);
        }

        current = NewProfile();
        Status = LoadStatus.Created;
        Save();
        LastMessage = "Profile reset.";
        Debug.Log("[PlayerProfile] Profile reset - new id " + current.id);
        Notify();
    }

    /// <summary>One-line summary for the menu.</summary>
    public static string Summary()
    {
        Data d = Current;
        string best = d.bestScore > 0 ? d.bestScore + (string.IsNullOrEmpty(d.bestDifficulty) ? "" : " (" + d.bestDifficulty.ToUpperInvariant() + ")") : "-";
        return "BEST " + best + "   ROUND " + d.highestRound + "   GAMES " + d.gamesPlayed;
    }

    // ------------------------------------------------------------------
    static Data NewProfile()
    {
        string now = DateTime.UtcNow.ToString("o");
        return new Data
        {
            id = Guid.NewGuid().ToString("N"),
            displayName = DefaultName,
            createdUtc = now,
            updatedUtc = now,
        };
    }

    static Result Refuse(string message)
    {
        LastMessage = message;
        Debug.LogWarning("[PlayerProfile] " + message);
        Notify();
        return Result.Fail(message);
    }

    static bool IsDifficultyName(string s)
    {
        return s == "Easy" || s == "Normal" || s == "Hard";
    }

    static void Note(StringBuilder sb, string issue)
    {
        if (sb.Length > 0) sb.Append(", ");
        sb.Append(issue);
    }

    static void Notify()
    {
        if (Changed != null)
            Changed();
    }
}
