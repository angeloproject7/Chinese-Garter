# PT5 – Player Profile Service Component (Local Player Profile)

| | |
|---|---|
| Student | Chris Angelo T. Cauilan (student number: _to be added_) |
| Course / instructor | MOBILE DEV 002 / Jayson S. Nacorda, MIT |
| Game / theme | Chinese Garter / Philippine Games and Sports |
| Week / assessment | Week 13 / PT5 (module deadline: Friday, 30 October 2026) |
| Component commit | `8feccb3` "PT5: local player profile with validation, reset and credits card" (2026-12-04); current build `16dd60c`, tag `v1.0.0-rc1` |
| Document status | Updated 2026-12-05. Test results are from real runs on 2026-12-05 (EditMode suite 20:50; Play-mode session 20:51). |

## 1. Chosen identity approach

**Local profile, no account.** The device generates a random id, and the player chooses a nickname. There is no login,
password, e-mail or server. This is proportionate for an offline single-player game (see SA5 section 7). The module allows
"an offline game may use a local profile and protected save design".

## 2. Player profile architecture

| Part | File | Responsibility |
|---|---|---|
| Data + rules | `Assets/Scripts/PlayerProfile.cs` (static class) | Load, validate, repair, save, record a run, reset; `LastMessage` for the UI; `Changed` event |
| Storage abstraction | `PlayerProfile.IStorage` → `PlayerPrefsStorage` (game) / in-memory store (tests) | Read / Write / Delete one key; swapped with `UseStorage(...)` |
| User interface | `Assets/Scripts/ProfileUI.cs` (built by `MainMenu.ApplyTheme`) | Menu chip, PLAYER card (name entry, stats, RESET PROFILE with confirmation), CREDITS card |
| Game integration | `GameManager.RecordRunInProfile` | Called from `FinishRun` (win) and when the last heart is lost |
| Tests | `Assets/Scripts/Editor/Tests/PlayerProfileTests.cs` | 30 EditMode tests (run: *Tools > Chinese Garter > Run EditMode Tests*) |

![PT5 component and integration](../Evidence/W13_D_PT5_service_integration.png)

*Figure 1 – Service Integration Diagram (drawn from the classes above).*

## 3. Data fields (PlayerPrefs key `cg.profile.v1`, JSON)

| Field | Rule |
|---|---|
| `schemaVersion` | Must be 1; anything else = unreadable |
| `id` | Random GUID created on this device; not linked to a person |
| `displayName` | 1–16 characters, A–Z 0–9 space `- _ .`; trimmed, single spaces, upper case; default `PLAYER` |
| `bestScore` | 0 … 5000, multiple of 100 |
| `highestRound` | 0 … 50 |
| `bestDifficulty`, `lastDifficulty` | `Easy`, `Normal`, `Hard` or empty (always Normal in 1.0.0) |
| `gamesPlayed`, `wins` | ≥ 0, wins ≤ games |
| `createdUtc`, `updatedUtc` | ISO time stamps |

Actual stored record from the Play-mode test (the random id is hidden here):
```
{"schemaVersion":1,"id":"<random device id hidden>","displayName":"TESTER ONE","bestScore":0,"highestRound":0,
 "bestDifficulty":"","lastDifficulty":"","gamesPlayed":0,"wins":0,
 "createdUtc":"2026-12-05T12:51:00.7809696Z","updatedUtc":"2026-12-05T12:51:10.4460842Z"}
```

## 4. Storage, save and load behaviour

- **Load** on first use (`PlayerProfile.Current`). Missing or blank → new default profile. Unreadable → raw text copied to `cg.profile.v1.corrupt`, then a new profile. Out-of-range values → repaired and saved.
- **Save** after every change (name, run, reset) with `PlayerPrefs.Save()`. A storage exception is caught: the game continues and the message "Could not save the profile on this device (…)" is kept.
- **Offline behaviour:** the component never uses the network, so it behaves the same with or without a connection.
- **Reset:** RESET PROFILE needs a second tap within 3 seconds. It deletes both keys and starts a new id. Uninstalling the app also removes the data.

## 5. Input validation and error handling

| Situation | Behaviour / message | Verified by |
|---|---|---|
| No saved profile | New profile: "New player profile created." | TC_P01; Play mode (E02) |
| Whitespace only, not JSON, truncated, wrong schema | Backup kept, new profile: "Saved profile could not be read (…). A new profile was started." | TC_P03 (4 cases); Play mode (E05) |
| Negative score, round too high, missing id, wins > games | Repaired: "Some saved values were out of range and were corrected (…)." | TC_P04, TC_P05; Play mode log |
| Empty name | Refused: "Please enter a name." | TC_P06, TC_P08; Play mode (E03) |
| Name longer than 16 characters | Refused: "Name is too long (max 16 characters)." | TC_P06; Play mode log |
| Markup / symbols (`<b>HI</b>`, emoji) | Refused: "Use letters, numbers, spaces, - _ or . only." | TC_P06; Play mode log |
| Impossible run (e.g. 7 levels in a 5-level game) | Not saved: "Run not saved: invalid round 7." | TC_P10 (6 cases); Play mode log |
| Valid boundary runs (0 points; perfect run) | Saved: "NEW BEST: …" / "BEST: …" | TC_P11 |

## 6. Unauthorized access protection and security measures

| Measure | Detail |
|---|---|
| No secrets | No API keys, tokens, passwords, keystores or service IDs exist in the repository or code. The APK is signed with Unity's default debug key, which is not stored in the repository. `.Aura/project.json` (an AI-tool account binding) is excluded by `.gitignore`. |
| Access to other players' records | There are no other players' records: one profile per device, kept in the app's private storage (Android app sandbox). Other apps cannot read it on a normal (non-rooted) phone. |
| Data minimisation | Only a nickname and game statistics are stored. The card says "Saved only on this device. No account, no internet." |
| Integrity | Validation and repair stop edited or corrupted values from crashing the game or producing impossible values. PlayerPrefs is not encrypted, so a player can change their own score on their own device. That is acceptable because nothing is shared. |
| Injection | The name whitelist blocks TextMesh Pro rich-text tags and control characters. |
| Deletion | RESET PROFILE (with confirmation) or uninstall. |

## 7. Testing: successful and failed operations

**Automated (EditMode, in-memory storage):** `../../Week_15/Evidence/editmode_test_results.txt`. Run 2026-12-05 20:50:09:
**30 passed, 0 failed, 0 skipped**. The earlier run `W15_editmode_test_results_run1_before_DEF-03_fix.txt` shows the real
failure that led to defect DEF-03.

**Play mode (Unity editor, real PlayerPrefs; the developer's own profile was saved before the test and restored afterwards):**
`../Evidence/W13_playmode_session_log_part1_2026-12-05.txt`.

| ID | Operation | Expected | Actual (logged) | Result |
|---|---|---|---|---|
| PT5-PM1 | Delete the profile, then load | New default profile | `Created \| New player profile created. \| name=PLAYER` | PASS |
| PT5-PM2 | Save the name "   " | Refused | `Please enter a name.` name stays PLAYER | PASS |
| PT5-PM3 | Validate `<b>HI</b>` | Refused | `Use letters, numbers, spaces, - _ or . only.` | PASS |
| PT5-PM4 | Save "SEVENTEEN_CHARS_X" | Refused | `Name is too long (max 16 characters).` | PASS |
| PT5-PM5 | Save "TESTER ONE" | Saved | `Name saved.` JSON written (section 3) | PASS |
| PT5-PM6 | Reload (simulated restart) | Same data | `Loaded \| name=TESTER ONE` | PASS |
| PT5-PM7 | Store "this is not json", then load | Recovered, backup kept | `Corrupted \| Saved profile could not be read (not a profile record)… backupKept=True` | PASS |
| PT5-PM8 | Store bestScore −300, highestRound 999, wins 5 > games 1, no id | Repaired | `Repaired \| … (missing id, negative score, round too high, more wins than games)` | PASS |
| PT5-PM9 | Record an impossible run (7 levels of 5) | Refused | `Run not saved: invalid round 7.` | PASS |
| PT5-PM10 | RESET PROFILE | Profile and backup deleted, new default | `corruptExists=False msg=Profile reset. name=PLAYER best=0` | PASS |
| PT5-PM11 | Game integration: finish a five-level run | Run recorded | Profile games count increased after the win and after the game over (W15 log part 2) | PASS |

Network failure / interrupted service tests: **not applicable**. The component has no network communication.

## 8. Security Test Results (summary)

| Check | Result |
|---|---|
| Repository scan for secrets: `git grep -I -i` for password, api key, secret, token, keystore password, private key over the 548 tracked files (2026-12-05) | No secrets. Only matches: a code comment in `PlayerProfile.cs` ("no password, no credentials") and two **empty** Unity default fields in `ProjectSettings.asset` (`ps4NPTitleSecret`, `metroCertificatePassword`). No keystore, `google-services` or `.env` file is tracked; `androidUseCustomKeystore: 0`. |
| `.gitignore` excludes Library, Temp, Logs, UserSettings, the AI-tool account file `.Aura/project.json` and the student's signature image | Verified |
| Corrupted / out-of-range / impossible data | Recovered or refused (PT5-PM7 … PM9, TC_P03 … P05, P10) |
| Input injection via nickname | Refused (PT5-PM3, TC_P06) |
| Data leaves the device | No: no network code; the APK permissions INTERNET / BILLING come from unused packages (SA5 section 10) |

## 9. Service Evidence Index

| Evidence | What was examined | Result | Why it matters |
|---|---|---|---|
| `../Evidence/W13_E02_profile_new_default.jpg` | PLAYER card after deleting the saved profile | Default PLAYER profile, empty stats | Missing data does not crash the game |
| `../Evidence/W13_E03_profile_empty_name_error.jpg` | Saving a blank name | Red message "Please enter a name." | Invalid input is refused with a useful message |
| `../Evidence/W13_E04_profile_name_saved.jpg` | Saving "TESTER ONE" | Green "Name saved.", chip shows the name | Successful save |
| `../Evidence/W13_E05_profile_corrupt_data_recovered.jpg` | Loading the corrupted record | Message explains that a new profile was started | Recovery from corrupted storage |
| `../Evidence/W13_E06_credits_card.jpg` | CREDITS card | Developer, engine, font licence, AI disclosure, audio "to be confirmed" | Responsible-development record inside the app |
| `../Evidence/W13_playmode_session_log_part1_2026-12-05.txt` | Every PT5-PM step | Raw values as listed in section 7 | Traceable proof of each result |
| `../../Week_15/Evidence/editmode_test_results.txt` | 30 automated tests | 30/30 PASS | Repeatable verification |

![New default profile](../Evidence/W13_E02_profile_new_default.jpg)

*E02 – Missing data: a new default profile was created (Unity editor Play mode, 1920×1080 render, 2026-12-05).*

![Empty name refused](../Evidence/W13_E03_profile_empty_name_error.jpg)

*E03 – A blank name is refused with "Please enter a name."; the old name is kept.*

![Name saved](../Evidence/W13_E04_profile_name_saved.jpg)

*E04 – A valid name is saved and shown on the chip (top right).*

![Corrupted data recovered](../Evidence/W13_E05_profile_corrupt_data_recovered.jpg)

*E05 – A corrupted record is backed up and replaced; the card explains what happened.*

## 10. Third-party dependencies

The component uses only Unity's `PlayerPrefs` and `JsonUtility` and TextMesh Pro for its UI. It has no external service, SDK or
library. The installed Unity Analytics and Purchasing packages are **not** used by the component.

## 11. AI and Third-Party Disclosure Record (PT5)

| Item | Tool / source | What it produced | Student verification |
|---|---|---|---|
| `PlayerProfile.cs`, `ProfileUI.cs`, `PlayerProfileTests.cs` | Claude Code (Anthropic), directed by the student | Code and tests | Compiled; 30/30 tests; Play-mode checks above. The student must be able to explain every rule in section 5. |
| This document and diagrams | Claude Code | Draft text from the code and logs | Student to review |
| Earlier Drive PT5 package (reference `LocalPlayerProfileStore.cs`) | ChatGPT (OpenAI), Nov 2026 | Proposed code | **Not used** in the project. It is superseded by `PlayerProfile.cs`. |

The full register is in `../../Shared/Cauilan_ChrisAngelo_AI_and_Third_Party_Disclosure.md`.
