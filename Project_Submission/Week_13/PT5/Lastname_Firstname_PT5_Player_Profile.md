# PT5 – Player Data Component: Local Player Profile

**Week:** 13 · **Assessment:** PT5
**Student:** _[Lastname, Firstname]_. Rename this file before submission.

## 1. What was built

The component is an offline, validated **local player profile** with menu UI.

| Part | File |
|---|---|
| Data, validation, storage, reset | `Assets/Scripts/PlayerProfile.cs` |
| Menu chip, PLAYER card (name entry, stats, reset), CREDITS card | `Assets/Scripts/ProfileUI.cs` (built by `MainMenu.ApplyTheme`) |
| Recording finished runs | `GameManager.RecordRunInProfile` (called by `FinishRun` and on the last life) |
| Automated tests | `Assets/Scripts/Editor/Tests/PlayerProfileTests.cs` (run with *Tools > Chinese Garter > Run EditMode Tests*) |

### Stored fields (PlayerPrefs key `cg.profile.v1`, JSON)

| Field | Rule |
|---|---|
| `id` | Random GUID created on this device. It is not linked to a person or an account. |
| `displayName` | 1–16 characters: A–Z, 0–9, space, `-`, `_`, `.`. Trimmed, single spaces, upper case. Default `PLAYER`. |
| `bestScore` | 0 … 5000, a multiple of 100 (each clear = 100). |
| `highestRound` | 0 … 50 (rounds cleared). |
| `bestDifficulty`, `lastDifficulty` | `Easy`, `Normal`, `Hard` or empty. |
| `gamesPlayed`, `wins` | ≥ 0, and wins ≤ games. |
| `createdUtc`, `updatedUtc`, `schemaVersion` | Bookkeeping. The schema version must be 1. |

## 2. Validation and error handling

| Situation | Behaviour | Message shown / logged | Test |
|---|---|---|---|
| No saved profile | New default profile, saved | "New player profile created." | TC_P01 |
| Saved text is empty or whitespace | Treated as missing (defect DEF-03, fixed) | as above | TC_P03 ("   ") |
| Saved text is not JSON / truncated / unknown version | Raw text kept in `cg.profile.v1.corrupt`; new profile | "Saved profile could not be read (…). A new profile was started." Shown on the PLAYER card. | TC_P03 |
| Negative score, round too high, bad name, unknown difficulty, wins > games, score not a multiple of 100 | Values clamped or reset, then saved | "Some saved values were out of range and were corrected (…)." | TC_P04, TC_P05 |
| Empty name | Refused, old name kept | "Please enter a name." | TC_P06, TC_P08 |
| Name too long / bad characters | Refused (the input field also filters as you type) | "Name is too long (max 16 characters)." / "Use letters, numbers, spaces, - _ or . only." | TC_P06 |
| Impossible run result (negative score, round outside 0…rounds, score ≠ rounds×100, a "win" without all rounds) | Refused, nothing saved | "Run not saved: …" | TC_P10 |
| Valid boundary results (0 on round 1; perfect Hard 600) | Saved | "NEW BEST: …" / "BEST: …" | TC_P11 |
| Storage write fails | Game continues; message kept | "Could not save the profile on this device (…)." | not automated (needs a failing storage backend) |
| RESET PROFILE | Needs two taps within 3 s; deletes the profile and the corrupt backup; new id | "This deletes your name and best scores." then "Profile reset." | TC_P12 |

## 3. Evidence

- `../../Week_15/AS3/evidence/editmode_test_results.txt`: latest run, **30 passed, 0 failed** (Unity 6000.3.23f1, 2026-12-05).
- `../../Week_15/AS3/evidence/editmode_test_results_run1_before_DEF-03_fix.txt`: first run, 29 passed and 1 failed. This is the real defect DEF-03, fixed afterwards.
- `evidence/profile_ui_playmode_editor.png`: Play-mode screenshots (editor, 540×960 render): menu chip, empty-name error, saved name, Credits card, Settings card with CREDITS and version.

## 4. Security notes

- **No credentials.** There is no login, password, API key, token, service project ID or server. None were invented or configured.
- **Data minimisation.** Only a nickname and game statistics are stored. The UI says: "Saved only on this device. No account, no internet."
- **Integrity, not secrecy.** PlayerPrefs is plain text on the device. A player can edit it. The validation stops edited values from crashing the game or producing impossible values, but it does not prevent cheating on one's own device. That is acceptable because there is no shared leaderboard.
- **Input handling.** The name is whitelisted, so no markup or control characters reach TextMesh Pro (rich-text tags such as `<b>` are refused).
- **Deletion.** The player can delete their data at any time (RESET PROFILE). Uninstalling the app also removes PlayerPrefs.

## 5. Responsible development disclosure

The profile component, its UI and its tests were written with an AI coding assistant (Claude Code), directed and reviewed by the student. See `../../AI_AND_THIRD_PARTY_DISCLOSURE.md`. The student should be able to explain every rule in the tables above.
