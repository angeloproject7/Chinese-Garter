using System.Collections.Generic;
using NUnit.Framework;

/// <summary>
/// EditMode tests for the local player profile (PT5 / AS3). They use an in-memory storage
/// backend, so they never touch the real PlayerPrefs of the editor or device.
/// Run: Window > General > Test Runner > EditMode, or Tools > Chinese Garter > Run EditMode Tests.
/// </summary>
public class PlayerProfileTests
{
    class MemoryStorage : PlayerProfile.IStorage
    {
        public readonly Dictionary<string, string> Values = new Dictionary<string, string>();
        public string Read(string key) { string v; return Values.TryGetValue(key, out v) ? v : null; }
        public void Write(string key, string value) { Values[key] = value; }
        public void Delete(string key) { Values.Remove(key); }
    }

    MemoryStorage store;

    [SetUp]
    public void SetUp()
    {
        store = new MemoryStorage();
        PlayerProfile.UseStorage(store);
    }

    [TearDown]
    public void TearDown()
    {
        PlayerProfile.UseStorage(null);
    }

    // ---------- Loading ----------
    [Test]
    public void TC_P01_MissingData_CreatesDefaultProfile()
    {
        Assert.AreEqual(PlayerProfile.LoadStatus.Created, PlayerProfile.Load());
        Assert.AreEqual(PlayerProfile.DefaultName, PlayerProfile.Current.displayName);
        Assert.AreEqual(0, PlayerProfile.Current.bestScore);
        Assert.IsFalse(string.IsNullOrEmpty(PlayerProfile.Current.id));
        Assert.IsTrue(store.Values.ContainsKey(PlayerProfile.StorageKey), "new profile is saved");
    }

    [Test]
    public void TC_P02_SavedProfile_RoundTrips()
    {
        PlayerProfile.Load();
        PlayerProfile.SetDisplayName("Ana");
        PlayerProfile.RecordRun(GameDifficulty.Normal, 300, 3, 5, false);
        string id = PlayerProfile.Current.id;

        PlayerProfile.UseStorage(store); // forget the cached copy, keep the stored data
        Assert.AreEqual(PlayerProfile.LoadStatus.Loaded, PlayerProfile.Load());
        Assert.AreEqual("ANA", PlayerProfile.Current.displayName);
        Assert.AreEqual(300, PlayerProfile.Current.bestScore);
        Assert.AreEqual(3, PlayerProfile.Current.highestRound);
        Assert.AreEqual("Normal", PlayerProfile.Current.bestDifficulty);
        Assert.AreEqual(id, PlayerProfile.Current.id);
    }

    [TestCase("this is not json")]
    [TestCase("{\"schemaVersion\":1,\"bestScore\":")]
    [TestCase("{\"schemaVersion\":99}")]
    [TestCase("   ")]
    public void TC_P03_CorruptedData_IsReplacedAndKept(string raw)
    {
        store.Values[PlayerProfile.StorageKey] = raw;
        PlayerProfile.LoadStatus status = PlayerProfile.Load();
        if (string.IsNullOrWhiteSpace(raw))
            Assert.AreEqual(PlayerProfile.LoadStatus.Created, status);
        else
        {
            Assert.AreEqual(PlayerProfile.LoadStatus.Corrupted, status);
            Assert.AreEqual(raw, store.Values[PlayerProfile.CorruptKey], "unreadable text kept for inspection");
            StringAssert.Contains("could not be read", PlayerProfile.LastMessage);
        }
        Assert.AreEqual(PlayerProfile.DefaultName, PlayerProfile.Current.displayName);
        Assert.AreEqual(0, PlayerProfile.Current.bestScore);
    }

    [Test]
    public void TC_P04_OutOfRangeValues_AreRepaired()
    {
        store.Values[PlayerProfile.StorageKey] =
            "{\"schemaVersion\":1,\"id\":\"\",\"displayName\":\"<script>\",\"bestScore\":-500,\"highestRound\":999," +
            "\"bestDifficulty\":\"Insane\",\"gamesPlayed\":-3,\"wins\":7}";
        Assert.AreEqual(PlayerProfile.LoadStatus.Repaired, PlayerProfile.Load());
        PlayerProfile.Data d = PlayerProfile.Current;
        Assert.AreEqual(0, d.bestScore);
        Assert.AreEqual(PlayerProfile.MaxRounds, d.highestRound);
        Assert.AreEqual(PlayerProfile.DefaultName, d.displayName);
        Assert.AreEqual(0, d.gamesPlayed);
        Assert.AreEqual(0, d.wins);
        Assert.AreEqual("", d.bestDifficulty);
        Assert.IsFalse(string.IsNullOrEmpty(d.id));
        StringAssert.Contains("corrected", PlayerProfile.LastMessage);
    }

    [Test]
    public void TC_P05_ScoreNotMultipleOf100_IsRepaired()
    {
        store.Values[PlayerProfile.StorageKey] = "{\"schemaVersion\":1,\"id\":\"" + System.Guid.NewGuid().ToString("N") +
                                                 "\",\"displayName\":\"BEA\",\"bestScore\":250,\"bestDifficulty\":\"Easy\"}";
        Assert.AreEqual(PlayerProfile.LoadStatus.Repaired, PlayerProfile.Load());
        Assert.AreEqual(200, PlayerProfile.Current.bestScore);
    }

    // ---------- Names ----------
    [TestCase("", false)]
    [TestCase("    ", false)]
    [TestCase(null, false)]
    [TestCase("A", true)]
    [TestCase("SIXTEEN_CHARS_OK", true)]
    [TestCase("SEVENTEEN_CHARS_X", false)]
    [TestCase("bad<name>", false)]
    [TestCase("emoji\U0001F600", false)]
    public void TC_P06_NameValidation(string input, bool expected)
    {
        PlayerProfile.Result r = PlayerProfile.ValidateName(input);
        Assert.AreEqual(expected, r.Ok, r.Message);
        Assert.IsFalse(string.IsNullOrEmpty(r.Message), "every result explains itself");
    }

    [Test]
    public void TC_P07_NameIsCleaned()
    {
        PlayerProfile.Result r = PlayerProfile.ValidateName("  juan   dela  cruz ");
        Assert.IsTrue(r.Ok);
        Assert.AreEqual("JUAN DELA CRUZ", r.Value);
    }

    [Test]
    public void TC_P08_InvalidName_IsNotSaved()
    {
        PlayerProfile.Load();
        PlayerProfile.SetDisplayName("MARIA");
        PlayerProfile.Result r = PlayerProfile.SetDisplayName("   ");
        Assert.IsFalse(r.Ok);
        Assert.AreEqual("MARIA", PlayerProfile.Current.displayName);
        Assert.AreEqual("Please enter a name.", PlayerProfile.LastMessage);
    }

    // ---------- Recording results ----------
    [Test]
    public void TC_P09_BestScoreOnlyGoesUp()
    {
        PlayerProfile.Load();
        Assert.AreEqual("best", PlayerProfile.RecordRun(GameDifficulty.Easy, 400, 4, 4, true).Value);
        Assert.IsNull(PlayerProfile.RecordRun(GameDifficulty.Hard, 200, 2, 6, false).Value);
        Assert.AreEqual(400, PlayerProfile.Current.bestScore);
        Assert.AreEqual("Easy", PlayerProfile.Current.bestDifficulty);
        Assert.AreEqual("Hard", PlayerProfile.Current.lastDifficulty);
        Assert.AreEqual(4, PlayerProfile.Current.highestRound);
        Assert.AreEqual(2, PlayerProfile.Current.gamesPlayed);
        Assert.AreEqual(1, PlayerProfile.Current.wins);
    }

    [TestCase(-100, 0, 5, false)]   // negative score
    [TestCase(300, 6, 5, false)]    // round above the mode's rounds
    [TestCase(0, -1, 5, false)]     // negative round
    [TestCase(500, 3, 5, false)]    // score does not match rounds cleared
    [TestCase(300, 3, 5, true)]     // "win" without clearing every round
    [TestCase(0, 0, 0, false)]      // invalid round count for the mode
    public void TC_P10_ImpossibleResults_AreRefused(int score, int rounds, int roundsInMode, bool won)
    {
        PlayerProfile.Load();
        PlayerProfile.Result r = PlayerProfile.RecordRun(GameDifficulty.Normal, score, rounds, roundsInMode, won);
        Assert.IsFalse(r.Ok);
        StringAssert.StartsWith("Run not saved", r.Message);
        Assert.AreEqual(0, PlayerProfile.Current.gamesPlayed, "nothing recorded");
        Assert.AreEqual(0, PlayerProfile.Current.bestScore);
    }

    [Test]
    public void TC_P11_BoundaryResults_AreAccepted()
    {
        PlayerProfile.Load();
        Assert.IsTrue(PlayerProfile.RecordRun(GameDifficulty.Normal, 0, 0, 5, false).Ok, "lost on round 1");
        Assert.IsTrue(PlayerProfile.RecordRun(GameDifficulty.Hard, 600, 6, 6, true).Ok, "perfect Hard run");
        Assert.AreEqual(600, PlayerProfile.Current.bestScore);
        Assert.AreEqual(6, PlayerProfile.Current.highestRound);
    }

    // ---------- Reset ----------
    [Test]
    public void TC_P12_Reset_ClearsEverything()
    {
        PlayerProfile.Load();
        PlayerProfile.SetDisplayName("LITO");
        PlayerProfile.RecordRun(GameDifficulty.Normal, 500, 5, 5, true);
        string oldId = PlayerProfile.Current.id;
        store.Values[PlayerProfile.CorruptKey] = "old";

        PlayerProfile.ResetProfile();
        Assert.AreEqual(PlayerProfile.DefaultName, PlayerProfile.Current.displayName);
        Assert.AreEqual(0, PlayerProfile.Current.bestScore);
        Assert.AreEqual(0, PlayerProfile.Current.gamesPlayed);
        Assert.AreNotEqual(oldId, PlayerProfile.Current.id);
        Assert.IsFalse(store.Values.ContainsKey(PlayerProfile.CorruptKey));
    }

    // ---------- Game rules the profile depends on ----------
    [Test]
    public void TC_G01_DifficultyAssets_MatchDocumentedRules()
    {
        var expect = new[] { new { d = GameDifficulty.Easy, r = 4, l = 3 }, new { d = GameDifficulty.Normal, r = 5, l = 3 },
                             new { d = GameDifficulty.Hard, r = 6, l = 2 } };
        foreach (var e in expect)
        {
            DifficultySettings s = GameSession.Load(e.d);
            Assert.IsNotNull(s, e.d + " asset");
            Assert.AreEqual(e.r, s.rounds, e.d + " rounds");
            Assert.AreEqual(e.l, s.lives, e.d + " lives");
        }
    }

    [Test]
    public void TC_G02_EveryRoundIsClearableAtLowestSway()
    {
        // Measured standing jumps (feet rise, Play mode): Easy 2.549, Normal 2.92, Hard 3.239.
        // Band top at its lowest = round height + half the band thickness (0.11);
        // the player's feet start 1.49 below the band's zero line (ground top).
        var rise = new Dictionary<GameDifficulty, float> { { GameDifficulty.Easy, 2.549f }, { GameDifficulty.Normal, 2.92f }, { GameDifficulty.Hard, 3.239f } };
        foreach (var kv in rise)
        {
            DifficultySettings s = GameSession.Load(kv.Key);
            for (int round = 1; round <= s.rounds; round++)
            {
                float bandTop = s.HeightForRound(round) + 0.11f;
                float apexFeet = -1.49f + kv.Value;
                Assert.Greater(apexFeet, bandTop, kv.Key + " round " + round + " impossible at lowest sway");
            }
        }
    }

    [Test]
    public void TC_G03_TechniqueUnlocks_FollowBandHeight()
    {
        var go = new UnityEngine.GameObject("TechTest");
        try
        {
            JumpTechniques t = go.AddComponent<JumpTechniques>();
            t.UpdateUnlocks(0.50f * 3.98f, 3.98f);
            Assert.AreEqual(1, t.UnlockedCount, "only NORMAL below 55 %");
            t.UpdateUnlocks(0.56f * 3.98f, 3.98f);
            Assert.AreEqual(2, t.UnlockedCount, "SCISSOR at 55 %");
            t.UpdateUnlocks(0.63f * 3.98f, 3.98f);
            Assert.AreEqual(3, t.UnlockedCount, "CARTWHEEL at 62 %");
            t.UpdateUnlocks(0.70f * 3.98f, 3.98f);
            Assert.AreEqual(4, t.UnlockedCount, "SIRKO at 68 %");

            t.Select(JumpTechniques.Technique.Sirko);
            t.UpdateUnlocks(0.50f * 3.98f, 3.98f);
            Assert.AreEqual(JumpTechniques.Technique.Normal, t.Selected, "locked selection falls back to NORMAL");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
