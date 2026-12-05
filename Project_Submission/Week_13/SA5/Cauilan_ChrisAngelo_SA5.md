# SA5 – Theme, Player and Advanced Game-Integration Analysis

| | |
|---|---|
| Student | Chris Angelo T. Cauilan (student number: _to be added_) |
| Course / instructor | MOBILE DEV 002 – Advanced Mobile Application Development / Jayson S. Nacorda, MIT |
| Game / theme | Chinese Garter / Philippine Games and Sports |
| Engine / platform | Unity 6000.3.23f1 (URP 2D, uGUI + TextMesh Pro) / Android, landscape only |
| Week / assessment | Week 13 / SA5 (module deadline: Friday, 30 October 2026) |
| Build analysed | 1.0.0 (versionCode 1), commit `16dd60c` (source of the APK), tag `v1.0.0-rc1` (`a346cb3`), branch `main` |
| Document status | Updated 2026-12-05 to match the actual project. Everything below is read from the source code, assets and Play-mode logs. |

## 1. Theme-to-Mechanics Justification

**Why the game fits the theme.** *Chinese garter* (luksong garter) is a traditional Filipino schoolyard game. Two children
stretch an elastic band between them, and a third jumps over it. After every successful jump the band goes up. The jumper
uses a running start (*buwelo*) and acrobatic moves (scissor kick, cartwheel, *sirko*) when it gets high. The game turns
each of these real elements into a rule, so the theme drives play rather than decorating it.

| Real playground element | Game mechanic (where it is implemented) | Status |
|---|---|---|
| Two "holders" stretch the garter between them | Two NPC holders (`GarterHolder`, `HolderAnimator`). `GarterController` aims both arms every frame so the fists stay on the band ends. | Implemented, verified (AS3 PM-07) |
| The band is raised after each successful jump | After **CONTINUE**, the holders raise the band smoothly (~0.9 s) to the next level height: `startHeight + (level-1) × heightStep` (`DifficultySettings`). Input is locked while it rises. | Implemented, verified (W15 log) |
| Holders bounce the band | The band sways upward only: `sway = A × (1 − cos 2πt/P) / 2`. The player must time the jump. | Implemented |
| Running start (*buwelo*) gives a higher jump | `PlayerMovement` builds momentum from run speed and distance toward the band. `PlayerJump` turns it into up to +0.35 extra height. | Implemented, verified (PM-06: 2.92 → 3.27) |
| Higher bands need moves | SCISSOR, CARTWHEEL and SIRKO unlock by real band height (55 %, 62 %, 68 % of the hero's height). CARTWHEEL and SIRKO have their own movement path (`AcrobaticTechnique`). | Implemented, verified (W15 log: CARTWHEEL clears level 3, SIRKO clears level 5) |
| Touching the garter means you are "out" | `GarterDetector` gives one verdict per jump. A hit costs a heart (3 hearts). | Implemented, verified |
| Holders react | Moods: Holding, Cheering (run-up), Celebrating (clear), Concerned (hit), Raising. | Implemented |

**Target players.** Filipino children and teenagers (about 8–16) who know the game from school, adults who played it as
children, and casual mobile players. *This is a design assumption that the PT6 playtests should check.*

**Intended experience.** A short, cheerful, nostalgic challenge: read the band's bounce, build a run-up, choose the right
move and feel the tension rise with every level.

**Player goal.** Clear the garter at all **five levels** without losing three hearts.

**Decisions and rules the player makes or meets.**
- When to jump: the band is lowest at the start of each sway cycle.
- Whether to take a run-up: back away from the middle, then run in. The RUN-UP meter shows the momentum.
- Which move to use: JUMP, or SCISSOR / CARTWHEEL / SIRKO once unlocked. CARTWHEEL and SIRKO without a run-up come out low (fumble penalty −0.15 / −0.25).
- A jump beside the band (not between the fists) gets no verdict, so stepping aside is safe.

**Feedback and consequences.**
- Clear: +100 score, NICE JUMP card, holders celebrate.
- Hit: band twang, OUCH badge, Hurt animation, −1 heart.
- Final results: YOU WIN after level 5; TRY AGAIN at 0 hearts.
- Sound effects play for jump, success, fail and buttons, with separate music and SFX volumes.

**How height progression expresses the theme.** In the real game the band climbs the body, and so does the in-game
band, measured against the hero's drawn height (3.98 world units):

| Level | Band centre (world y) | Band top above the ground, % of hero height | Extra sway (up) | Moves available | Intended playground tier (design) |
|---|---|---|---|---|---|
| 1 | 0.65 | 57 % | +0.60 | JUMP, SCISSOR | EASY – ankle and knee |
| 2 | 0.78 | 60 % | +0.65 | JUMP, SCISSOR | NORMAL – waist and hip |
| 3 | 0.91 | 63 % | +0.70 | + CARTWHEEL | HARD – chest and shoulder |
| 4 | 1.04 | 67 % | +0.75 | + CARTWHEEL | VERY HARD – head |
| 5 | 1.17 | 70 % | +0.80 | + SIRKO | EXTREME – "mother/father" jump |

Values are from `Assets/Resources/Difficulty/Normal.asset` and the game's own log (`[GameManager] Plan round n …`,
`Round n: band top …% of the hero's height`), captured 2026-12-05 (`../Evidence/W13_playmode_session_log_part1_2026-12-05.txt`).

> **Design intent vs implementation (honest status).** The five levels progress automatically, and the player no longer
> picks Easy/Normal/Hard (the picker was removed for release 1.0.0). However, the in-game band heights do **not** follow
> the named tiers above. They are measured from the band top to the ground relative to the drawn hero. In those terms,
> level 1 starts around the hip/waist (higher than "ankle/knee"), and level 5 reaches about shoulder height with sway,
> not head height. There is no separate "mother/father jump" rule. The HUD shows "LEVEL n OF 5" without the tier names.
> Matching the named tiers would need a retune and new tests, so it is listed as a known limitation.

**How the two holders contribute.** They make the band visibly *held*. Their arms track the band every frame, they raise it
between levels, and their moods (cheering, celebrating, concerned) give social feedback like friends at the school gate.

## 2. Target Player Analysis

| Item | Analysis (assumptions to verify in PT6) |
|---|---|
| Players | 8–16-year-olds and nostalgic adults in the Philippines; casual mobile players. |
| Context of play | Short sessions (one run takes about 1–3 minutes); phone held sideways; left thumb on the joystick, right thumb on JUMP and the moves. |
| Motivation | Cultural familiarity, mastery (timing, run-up, moves), beating one's own best score (local profile). |
| Skill curve | Level 1 can be cleared with a standing jump at any sway phase (margin at the highest sway +0.17). From level 2, timing or a run-up is needed (margin at the highest sway −0.01 … −0.55). Every level is clearable at the band's lowest point (margins +0.77 … +0.25). |
| Constraints | Low-end Android phones (min SDK 25, ARM64 only); players may not read English well, so How to Play uses pictures and short words. |
| Accessibility needs | Large touch targets, information not shown by colour alone, volume control, pause on app switch (see PT6 audit). |

## 3. Core Gameplay Loop Description

1. **Observe:** the holders bounce the band at the current level.
2. **Prepare:** walk with the joystick; optionally back off and run in (BUWELO).
3. **Act:** tap JUMP or an unlocked move (SCISSOR, CARTWHEEL, SIRKO) while between the holders.
4. **Verdict:** `GarterDetector` checks whether the feet passed above the band top during that jump.
5. **Consequence:** clear → +100 and NICE JUMP → CONTINUE → the band rises; hit → −1 heart, try again at the same level.
6. **End:** after level 5, YOU WIN; at 0 hearts, TRY AGAIN. The profile records the run; RETRY / PLAY AGAIN / MAIN MENU.

The micro loop (observe → jump → verdict) takes a few seconds. The macro loop is five levels, three hearts and the best score.

## 4. Gameplay Loop Diagram

![Gameplay loop](../Evidence/W13_D_gameplay_loop.png)

*Figure 1 – Core gameplay loop, drawn from `GameManager` (Gameplay region), `GarterDetector` and `PlayerJump`. Source script: `Shared/Diagrams/make_diagrams.py`.*

## 5. Player Data Inventory

| Data item | Purpose | Source | Storage location | Access | Transmission | Retention / deletion |
|---|---|---|---|---|---|---|
| Profile id (random GUID) | Distinguish this device's profile record | Generated by `PlayerProfile` | PlayerPrefs `cg.profile.v1` (JSON) | This app only (Android sandbox) | None | Until RESET PROFILE or uninstall |
| Nickname (`displayName`) | Personalise the menu chip and PLAYER card | Typed by the player (validated, 1–16 chars) | same | same | None | same |
| Best score, highest level, games played, wins | Progress / mastery feedback | `GameManager.RecordRunInProfile` → `PlayerProfile.RecordRun` | same | same | None | same |
| Best / last difficulty | Kept for the data format (always Normal in 1.0.0) | `GameSession` | same | same | None | same |
| Created / updated time (UTC) | Bookkeeping | `PlayerProfile` | same | same | None | same |
| Corrupted-profile backup | Keep unreadable data instead of silently losing it | `PlayerProfile.Load` (only on corruption) | PlayerPrefs `cg.profile.v1.corrupt` | same | None | Deleted by RESET PROFILE |
| Music / SFX volume | Player comfort | Settings and Pause steppers | PlayerPrefs `cg.musicVolume`, `cg.sfxVolume` | same | None | Until uninstall |
| Run state (level, score, hearts, momentum) | Gameplay | `GameManager`, `PlayerMovement` | Memory only | Game scripts | None | Discarded when the scene unloads |
| Selected difficulty | Choose the rules asset | `GameSession` (static) | Memory only | Game scripts | None | Session only |
| Difficulty rules | Level heights, sway, jump force | Developer | `Assets/Resources/Difficulty/*.asset` (shipped, read-only) | Game scripts | None | Part of the app |
| Logs | Debugging | All scripts (`Debug.Log`) | Android logcat (system) | Developer with USB debugging | None by the game | System-managed; the nickname appears only on a change |

No real name, e-mail, location, contacts, payment or account data is collected. The game makes no network call. The
Unity Analytics and In-App Purchasing packages are present in the project but no script calls them (see section 10).

## 6. Player Data-Flow Diagram

![Player data flow](../Evidence/W13_D_player_data_flow.png)

*Figure 2 – Where each data item originates, is stored, who can access it and when it is deleted.*

## 7. Identity and Service Selection Analysis

| Option | Decision | Reasoning |
|---|---|---|
| No identity at all | Rejected | The game would lose the best score and nickname, which are part of the mastery loop. |
| **Local profile (random id + nickname)** | **Selected and implemented (PT5)** | Proportionate for an offline single-player game: no personal data, works without the internet, and the player can delete it. |
| Anonymous cloud authentication | Not used | No cloud feature needs it. It would add a service project and configuration. None exists, and none was invented. |
| E-mail / social login | Not used | Collects personal data and credentials with no benefit to a single-player game; needs consent and a privacy notice for minors. |
| Cloud save / leaderboard | Not configured | Possible future work. It would need an instructor-approved service, server-side rules and parental-consent handling. |

## 8. Service Integration Plan

| Step | Plan | Status |
|---|---|---|
| 1 | `PlayerProfile` static service: load, validate, repair, save, reset; storage behind `IStorage` so it can be tested | Done |
| 2 | Menu UI (`ProfileUI`): chip, PLAYER card (name, stats, reset with confirmation), CREDITS card | Done |
| 3 | Game integration: `GameManager.RecordRunInProfile` from `FinishRun` and the last-life path | Done |
| 4 | Automated tests with an in-memory store (`PlayerProfileTests`, 30 tests) | Done: 30/30 passed (2026-12-05 20:50) |
| 5 | Optional future: cloud save behind the same `IStorage` interface (no code path changes in the UI) | Not planned for 1.0.0 |

## 9. Advanced Game-Integration Analysis

- **Event-driven integration:** `PlayerJump.Jumped/Landed` → `GarterDetector` → `GameManager.LevelCleared/LoseLife`. The UI only reads state, and rules live in one place.
- **Data integration:** run results pass through `RecordRun` validation (impossible results are refused), so the profile cannot hold values the game could not produce.
- **Presentation integration:** scenes are generated by idempotent builders (`MainMenu.ApplyTheme`, `GameManager.ApplyTheme`) and baked with *Tools > Chinese Garter > Bake Scenes*. Lookups are by GameObject name.
- **Platform integration:** `OrientationLock` and Player Settings keep the game in landscape. `SafeAreaFitter` keeps controls clear of notches. `PauseMenu` pauses when the app goes to the background.
- **Integration risk control:** EditMode tests cover the rules assets (TC_G01–03) and profile (TC_P01–12). Play-mode scripts cover movement, techniques and the full five-level flow.

## 10. Integration Risks and Considerations

| Risk | Likelihood | Impact | Mitigation / status |
|---|---|---|---|
| Profile edited by hand or corrupted | Low | Medium | Validation, repair, backup key, new default profile with a message (verified in Play mode, W13 E05). |
| Odd or abusive nicknames | Medium | Low | Whitelist A–Z, 0–9, space, `- _ .`, 1–16 characters; rich-text tags refused. No profanity filter. |
| Unused Analytics / Purchasing packages add INTERNET, BILLING and network-state permissions and Google Play / Firebase libraries to the APK | Certain (measured) | Medium (privacy perception, size) | No script calls them. Removal is recommended (SA6 OPT-01); it was not done during feature freeze. |
| AI-generated art and unconfirmed audio source | Medium | High for submission | Disclosed in Credits and the disclosure record. The audio source must be confirmed by the student. |
| Android performance not yet measured on a phone | Medium | Medium | SA6 device profiling is pending. |
| Named height tiers not implemented as designed | Certain | Low–Medium | Documented in section 1; retune only with new tests. |

## Evidence referenced

| File | Shows |
|---|---|
| `../Evidence/W13_E01_main_menu.jpg` | Title screen (theme presentation, holders, PLAY / HOW TO PLAY, profile chip) |
| `../Evidence/W13_D_gameplay_loop.png`, `W13_D_player_data_flow.png` | Diagrams in sections 4 and 6 |
| `../Evidence/W13_playmode_session_log_part1_2026-12-05.txt` | Level plan and technique unlock lines read from the running game |
| `../../Week_15/Evidence/editmode_test_results.txt` | 30/30 EditMode tests (rules and profile) |

*AI assistance:* this document was drafted with Claude Code (Anthropic) from the project's code and logs and must be
reviewed by the student. See `../../Shared/Cauilan_ChrisAngelo_AI_and_Third_Party_Disclosure.md`.
