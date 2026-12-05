# AS3 Milestone – Testing and Defect Correction

| | |
|---|---|
| Student | Chris Angelo T. Cauilan (student number: _to be added_) |
| Course / instructor | MOBILE DEV 002 / Jayson S. Nacorda, MIT |
| Game / theme | Chinese Garter / Philippine Games and Sports |
| Week / assessment | Week 15 / AS3 milestone (module deadline: Friday, 13 November 2026) |
| Build under test | 1.0.0 (versionCode 1): source commit `16dd60c`; APK tag `v1.0.0-rc1` (`a346cb3`) |
| Status | Executed 2026-12-05. Results below are copied from the raw logs in `../Evidence/`. Items not executed are marked NOT RUN. |

## 1. Test Plan

**Objective:** show that the release candidate's critical gameplay paths work, that invalid input and data are handled, and
that defects found were corrected and regression-tested.

**Scope:** launch, menu, How to Play, landscape configuration, joystick, movement, animations, NORMAL / SCISSOR / CARTWHEEL /
SIRKO, BUWELO, holders, garter attachment and raise, five-level progression, success / failure, scoring, retry / restart,
pause / resume, backgrounding, saved data (profile), Android installation.

**Out of scope:** online services (none exist), purchases (unused package), performance (SA6).

**Methods:**
- **Automated EditMode tests** (NUnit, Unity Test Framework 1.6.0): 30 tests on rules assets and the profile.
- **Scripted Play-mode tests in the Unity editor:** the running game is driven through the MCP for Unity bridge (C# executed in the editor). Real UI events are used (joystick pointer events, button `onClick`) and real physics jumps. For the timed jumps the sway phase is set as if the player had tapped at that moment. Screenshots are rendered from the game camera and canvas.
- **Android:** `adb install` / launch on an emulator; package checks with `aapt2` and `apksigner`.

## 2. Test Environment Definition

| Item | Value |
|---|---|
| Host | Windows 11 Home (10.0.26300), Intel Core i5-1334U, 7.9 GB RAM, Intel UHD Graphics |
| Editor | Unity 6000.3.23f1, active build target Android |
| Test framework | Unity Test Framework 1.6.0 (EditMode); `TestRunHook` writes `../Evidence/editmode_test_results.txt` |
| Play-mode driver | MCP for Unity bridge (`com.coplaydev.unity-mcp`) on 127.0.0.1, editor-only |
| Android tools | SDK platform-tools adb 36.0.2; build-tools aapt2 / apksigner; Pixel 6 AVD, Android 14 (API 34), x86_64 image |
| Test data | Fresh profile per test (the developer's own PlayerPrefs profile was saved before and restored after) |

## 3. Build Identification Record

| Field | Value |
|---|---|
| Product / package | Chinese Garter / `com.angelocauilan.chinesegarter` |
| Version / code | 1.0.0 / 1 |
| Source commit | `16dd60ca2452f90aaf2572ccbed881766648e710` (built 2026-12-05 11:53, 0 errors) |
| APK | `Build/Asset/ChineseGarter_v1.0.0_Android.apk`, 51,509,787 bytes, SHA-256 `9d3ab3622447940dcb3a1fcd280e3cda0219c92a5012dbec1986ce101d4ed64d` |
| Tag | `v1.0.0-rc1` → `a346cb3` (adds the APK at the required path; the editor-only change in that commit does not affect the APK) |

## 4. Supported Device / Configuration Record

| Configuration | Supported | Tested |
|---|---|---|
| Android 7.1+ (API 25+), 64-bit ARM phones, landscape | Yes (min SDK 25, arm64-v8a) | Not yet on a physical phone |
| 32-bit ARM / x86 devices | No (ARM64 only) | x86_64 emulator runs it only through ARM translation |
| Screen ratios 16:9, 20:9, 4:3, 16:10 | Yes (CanvasScaler Expand) | Editor renders PASS |
| Unity editor (Windows) | Development and test | PASS |

## 5. Acceptance Criteria

| AC | Criterion |
|---|---|
| AC1 | The app installs and launches in landscape with the name "Chinese Garter" and the custom icon. |
| AC2 | The player can complete all five levels and reach YOU WIN; losing three hearts shows TRY AGAIN; RETRY / PLAY AGAIN reset the run. |
| AC3 | Every level can be cleared at the band's lowest point (fairness). |
| AC4 | Controls (joystick, JUMP, three moves) work; locked moves cannot be used. |
| AC5 | Profile data survives restarts; missing, corrupted and invalid data never crash the game. |
| AC6 | Pause works from the button and when the app goes to the background. |
| AC7 | No unresolved defect causes data loss, blocks the core loop or crashes the app repeatedly. |

## 6. Requirements-to-Test Traceability Matrix

| Req | Requirement | Test cases | Result |
|---|---|---|---|
| R1 | Five automatic levels, LEVEL n OF 5, no difficulty picker | FT-02, FT-08 | PASS |
| R2 | Band height per level, raise after CONTINUE, input locked while raising | FT-07, FT-08, TC_G01 | PASS |
| R3 | Every level clearable at lowest sway | BT-01, TC_G02 | PASS |
| R4 | Joystick left/right movement, clamp between holders | FT-05, BT-07 | PASS |
| R5 | NORMAL / SCISSOR use the jump impulse; CARTWHEEL / SIRKO own movement | PM-01 … PM-04, FT-10, FT-11 | PASS |
| R6 | Move unlocks by band height; locked moves unusable | FT-09, NT-03, TC_G03, BT-08 | PASS |
| R7 | BUWELO run-up raises the jump | PM-06, FT-10, FT-11 | PASS |
| R8 | Verdict: clear (+100) / hit (−1 heart) / beside the band (none) | FT-06, FT-12, NT-12 | PASS |
| R9 | Win after level 5; game over at 0 hearts; retry | FT-11, FT-13, FT-14, FT-15 | PASS |
| R10 | Holders keep the band in their fists | PM-07 | PASS |
| R11 | Animations follow the state | FT-24 | PASS |
| R12 | Pause / resume / background | FT-16, FT-17 | PASS |
| R13 | Profile: missing, corrupted, invalid, reset, record run | TC_P01 … P12, PT5-PM1 … PM11, FT-19 | PASS |
| R14 | Rapid repeated input does not double-trigger | NT-01, NT-02 | PASS |
| R15 | Landscape-only configuration | FT-04, DV-03 | PASS |
| R16 | Android install, name, icon | DV-01, DV-02 | PASS |
| R17 | Android gameplay | DV-04 | **BLOCKED** (emulator not responsive; physical phone needed) |

## 7. Functional Test Cases (executed 2026-12-05, Unity editor Play mode unless stated)

| ID | Steps | Expected | Actual (from the logs) | Result |
|---|---|---|---|---|
| FT-01 | Enter Play mode on MainMenu | Menu shown, no errors | Menu rendered (W14 E01); console errors 0 | PASS |
| FT-02 | Look for the difficulty picker | None; session Normal | `difficultyRow=False session=Normal` | PASS |
| FT-03 | HOW TO PLAY → GOT IT | Card with 3 tiles; closes | W14 E04 | PASS |
| FT-04 | Player Settings / manifest orientation | Landscape only | `screenOrientation=11`; portrait not allowed (`autorotateToPortrait=False`) | PASS |
| FT-05 | Joystick: press right 0.8 s, drag left, release | Walks right to 1.45, left to −1.45, stops | `x=1.45 input=1`, `x=-1.45 input=-1`, released `vx=0.00` | PASS |
| FT-06 | Level 1: JUMP standing | Clear, +100 | `jumpH=2.92 … score=100 Round=True` | PASS |
| FT-07 | CONTINUE | Band rises, input locked while raising | `lvl=2 raising=True input=False` (W15 E03) | PASS |
| FT-08 | Clear levels 1–5 | LEVEL n OF 5 each level | `LEVEL 1 OF 5` … `LEVEL 5 OF 5` | PASS |
| FT-09 | Read move buttons per level | L1–2 SCISSOR; L3–4 + CARTWHEEL; L5 + SIRKO | logged exactly so | PASS |
| FT-10 | Level 3: run-up from x = −1.45, tap CARTWHEEL | Own movement (Kinematic, no impulse), clears | `momentum=0.95 tech=Cartwheel impulse=False body=Kinematic`, `jumpH=3.44 Round=True` (E04) | PASS |
| FT-11 | Level 5: run-up, tap SIRKO | Own movement, clears, YOU WIN | `momentum=1.00 tech=Sirko impulse=False`, `jumpH=3.56 Win=True score=500` (E06, E07) | PASS |
| FT-12 | Level 4: standing jump timed at the band's highest point | Hit: −1 heart, OUCH, Hurt | `best=-0.46 lives=2 anim=Hurt Badge=True` (E05) | PASS |
| FT-13 | Level 3: three hits | TRY AGAIN card | `lives=0 … Over=True` (E08) | PASS |
| FT-14 | RETRY | Level 1, 3 hearts, score 0 | `lvl=1 score=0 lives=3` | PASS |
| FT-15 | PLAY AGAIN after the win | Fresh run | `lvl=1 score=0 lives=3` | PASS |
| FT-16 | Pause → Resume | timeScale 0, input off → 1 | `paused=True timeScale=0 input=False` → `timeScale=1` (E09) | PASS |
| FT-17 | App to background (`OnApplicationPause(true)`) | Game pauses | `paused=True timeScale=0` | PASS |
| FT-18 | Score after five clears | 500 | `score=500` | PASS |
| FT-19 | Profile after win and after game over | Run recorded | games count rose after each run | PASS |
| FT-20 | Settings card | Volumes, CREDITS, "version 1.0.0" | W14 E12 | PASS |
| FT-21 | Credits card | Acknowledgements shown | W13 E06 | PASS |
| FT-22 | Holder moods (PM-07, 2026-12-05 00:02) | Fists on the band ends | within the band end cap (≤ 0.07) in every mood | PASS |
| FT-23 | BUWELO heights (PM-06) | Run-up raises the jump | standing 2.92, full 3.27, short 2.99, away 2.92 | PASS |
| FT-24 | Animator states during the run | Idle / Jump / Scissor / Cartwheel / Sirko / Hurt / Win | `anim=Idle`, `anim=Hurt`, `anim=Win` logged; Jump/Scissor/Cartwheel/Sirko in PM-01 … 04 | PASS |
| FT-25 | Audio | Music starts | Android logcat: `[AudioManager] Music started (45.0s loop)`; SFX not checked by ear | PASS (music) / NOT RUN (SFX by ear) |

## 8. Negative Test Cases

| ID | Steps | Expected | Actual | Result |
|---|---|---|---|---|
| NT-01 | Call JUMP 10 times in one frame | One jump attempt | `jump attempts started=1` | PASS |
| NT-02 | Press CONTINUE 5 times in one frame | Advance exactly one level | `lvl=2` | PASS |
| NT-03 | Locked SIRKO button at levels 1–4 | Not interactable | `SIRKO=False` | PASS |
| NT-04 | Missing profile | Default profile | TC_P01, PT5-PM1 | PASS |
| NT-05 | Corrupted profile (4 variants) | Recovered, backup kept | TC_P03, PT5-PM7 | PASS |
| NT-06 | Out-of-range values | Repaired | TC_P04, TC_P05, PT5-PM8 | PASS |
| NT-07 | Blank / too long / markup names | Refused with messages | TC_P06, TC_P08, PT5-PM2 … PM4 | PASS |
| NT-08 | Impossible run result | Refused | TC_P10, PT5-PM9 | PASS |
| NT-09 | Interrupted network | Not applicable | The game has no network feature | N/A |
| NT-10 | Low-resource device: x86_64 emulator, 1 core, ~2 GB, host memory pressure | Game reaches the menu | Activity started in landscape, Unity initialised, then the app/emulator stopped responding (ANR) | **FAIL / BLOCKED** (DEF-12) |
| NT-11 | CARTWHEEL without a run-up at level 5 (PM-05) | Fumble can still fail | rise 2.78, HIT, lives 3 → 2 | PASS |
| NT-12 | Jump beside the band (x = 1.45) | No verdict, no heart lost | hearts unchanged, no card (session log part 1) | PASS |

## 9. Boundary Test Cases

| ID | Boundary | Expected | Actual | Result |
|---|---|---|---|---|
| BT-01 | Each level at the band's lowest sway | Clearable | margins +0.77 / 0.64 / 0.51 / 0.38 / 0.25 (`LogRoundPlan`); TC_G02 | PASS |
| BT-02 | Level 1 at the highest sway | Still clearable (+0.17) | three "highest" jumps at level 1 all cleared (part 1 log) | PASS |
| BT-03 | Name length 1 / 16 / 17 | Accept / accept / refuse | TC_P06 | PASS |
| BT-04 | Score 0 and perfect run | Accepted | TC_P11 | PASS |
| BT-05 | Last heart | Game over exactly at 0 | `lives=1` → `lives=0 Over=True` | PASS |
| BT-06 | Joystick dead zone (22 %) | Small drags do not move | not executed | NOT RUN |
| BT-07 | Walk limit | x clamped to ±1.45 | `x=1.45`, `x=-1.45` | PASS |
| BT-08 | Unlock thresholds 55 / 62 / 68 % | Exactly at the thresholds | TC_G03 | PASS |

## 10. Executed Test Results (summary)

| Suite | Executed | Passed | Failed | Blocked / N/A / Not run | Raw evidence |
|---|---|---|---|---|---|
| EditMode (TC_G01-03, TC_P01-12 with cases) | 30 | 30 | 0 | 0 | `../Evidence/editmode_test_results.txt` (2026-12-05 20:50:09) |
| Play-mode technique tests PM-01 … PM-08 | 8 | 8 | 0 | 0 | `../Evidence/W15_playmode_techniques_log_2026-12-05.txt` |
| Functional FT-01 … FT-25 | 25 | 25 (FT-25 music only) | 0 | SFX by ear not run | session logs part 1 / part 2 |
| Negative NT-01 … NT-12 | 11 | 10 | 1 (NT-10) | NT-09 N/A | same |
| Boundary BT-01 … BT-08 | 7 | 7 | 0 | BT-06 not run | same |
| Android DV-01 … DV-04 | 4 | 3 | 0 | DV-04 blocked | `../../Week_17/Evidence/` |

Transparency note: in session part 1 the test script itself had an error (a C# variable-name clash in the rapid-input step).
Its later gameplay steps therefore ran at the wrong level. Those gameplay results were discarded and the whole gameplay
sequence was re-run correctly in part 2. Part 1 remains valid for the menu, profile and joystick steps. Both raw logs are
kept unchanged.

## 11. Defect Log

| ID | Description | Severity | Reproduction | Expected | Actual (before fix) | Evidence | Status | Commit |
|---|---|---|---|---|---|---|---|---|
| DEF-01 | BUWELO boost lost when crossing x = 0 just before the jump | High | Run from the left edge past the middle, jump | +0.35 height | 2.92 (no boost) | PM-06 log | Fixed, retested (3.27) | in baseline `ee30e99` (fixed before the MAD2 baseline commit) |
| DEF-02 | Move highlight did not follow keys 1–4 | Low | Press 2 | SCISSOR highlighted | unchanged | screenshot review | Fixed, retested | in baseline `ee30e99` |
| DEF-03 | Whitespace-only profile reported as "corrupted" | Low | Store "   ", load | Treated as missing | "corrupted" | `W15_editmode_test_results_run1_before_DEF-03_fix.txt` (29/30) | Fixed, retested (30/30) | `8feccb3` |
| DEF-04 | Cartwheel feet swung next to a holder (x = 2.66) | Medium | Cartwheel near the edge | Stay inside ±2.25 | 2.66 | PM-03 log | Fixed, retested | `5cedd73` |
| DEF-05 | Cartwheel / sirko up to 0.23 higher than the equivalent jump | Medium | Compare rises | Equal height budget | +0.23 | PM-03/04 log | Fixed, retested (3.55 vs 3.57 plan) | `5cedd73` |
| DEF-06 | "JUMP" label overflowed the button (landscape) | Low | Open the Game scene | Label inside the button | overflow | screenshot review 2026-12-05 | Fixed, retested (W14 E05) | `16dd60c` |
| DEF-07 | "PLAY AGAIN" overflowed on the win card | Low | Win the game | Label inside | overflow | screenshot review | Fixed, retested (W15 E07) | `16dd60c` |
| DEF-08 | Profile chip overlapped the logo | Low | Open the menu | No overlap | overlap | screenshot review | Fixed, retested (W14 E01) | `16dd60c` |
| DEF-09 | Locked move buttons looked pale but similar to enabled ones | Medium | Level 1 HUD | Clearly grey + "LOCKED" | pale (button `disabledColor` alpha) | screenshot review | Fixed, retested (W14 E10) | `16dd60c` |
| DEF-10 | Build log reported a 998 MB "size" | Low | Build the APK | Real file size | BuildReport total size | `build_result.txt` | Fixed (51,509,787 bytes reported) | `16dd60c` |
| DEF-11 | Release APK not in the required folder `Build/Asset/` | Medium | Look for the APK | `Build/Asset/ChineseGarter_v1.0.0_Android.apk` | only in `Builds/Android/` | user review | Fixed: identical copy (same SHA-256); build script now writes there | `a346cb3` |
| DEF-12 | On the Pixel 6 x86_64 emulator, the app stops responding before the main menu | High (unconfirmed on a phone) | Install, launch on the AVD with ~0.7 GB free host RAM | Menu shown | ANR / "System UI isn't responding"; emulator went offline | `../../Week_17/Evidence/W17_E08_emulator_launch_not_responding.jpg` | **Open**: cause not isolated (likely ARM-translation + host memory); needs a physical ARM64 phone | – |
| OBS-01 | Credits text very small at 1920×1080 | Low | Settings → CREDITS | Readable | ~16 px auto-size | W13 E06 | Open, deferred (accessibility A4) | – |

## 12. Defect Correction Record

| Defect | Root cause | Correction | Files | Retest |
|---|---|---|---|---|
| DEF-01 | Momentum compared with the *current* side, not where the run started | Track `runStartX` | `PlayerMovement.cs` | PM-06 3.27 |
| DEF-03 | `IsNullOrEmpty` instead of `IsNullOrWhiteSpace` | One-line fix | `PlayerProfile.cs` | 30/30 |
| DEF-04/05 | Unclamped feet swing; height budget ignored the measured 96.4 % jump efficiency | Clamp ±2.25; budget 0.964·v²/2g | `AcrobaticTechnique.cs` | PM-03/04 |
| DEF-06 … 09 | Landscape layout sizes, chip position, `disabledColor` alpha multiplied the grey | New sizes/positions; `disabledColor` white | `GameManager.cs`, `ProfileUI.cs` | Screenshots 2026-12-05 |
| DEF-10 | `BuildReport.totalSize` ≠ APK size | Report `FileInfo.Length` | `Editor/AndroidBuild.cs` | `build_result.txt` |
| DEF-11 | Output folder constant | `ApkDir = "Build/Asset"` + copy | `Editor/AndroidBuild.cs` | SHA-256 match |

## 13. Regression Test Results

After the landscape and five-level changes (`16dd60c`) and the build-path change (`a346cb3`):
- the EditMode suite was re-run: **30/30 PASS** (2026-12-05 20:50);
- the complete gameplay sequence FT-01 … FT-24, NT-01 … NT-12 and BT-01 … BT-08 was re-run in Play mode: all PASS except NT-10 (Android emulator) and the NOT RUN items;
- console errors during the session: **0**. Warnings: only the three expected profile warnings from the corruption tests.

## 14. Compatibility Test Report

| Profile | Install | Launch / orientation | Gameplay | Notes |
|---|---|---|---|---|
| Unity editor, Windows 11 (renders 16:9, 20:9, 4:3, 1280×720) | n/a | PASS | PASS | Main development/test configuration |
| Pixel 6 AVD, Android 14, x86_64 + ARM translation (DV-01 … DV-04) | PASS (`adb install` Success, twice) | PASS: landscape (`ROTATION_90`, 2400×1080), label "Chinese Gar…", custom icon | **BLOCKED**: not responsive before the menu | Not representative of a phone |
| Physical ARM64 Android phone | NOT RUN | NOT RUN | NOT RUN | Required (student's device) |

## 15. Acceptance Summary

| Status | Items |
|---|---|
| **Passed** | AC2, AC3, AC4, AC5, AC6 (in the editor); AC1 install, name, icon and landscape on the emulator; 30 EditMode, 8 PM, 25 FT, 10 NT, 7 BT |
| **Failed** | NT-10 (emulator low-resource launch) → DEF-12 |
| **Blocked** | DV-04 / R17: gameplay on Android (needs a physical phone) |
| **Deferred** | OBS-01 small Credits text; BT-06 dead-zone test; SFX listening check |

**Ready for optimization?** In the editor, yes: all critical gameplay paths pass and no open defect causes data loss or
blocks the loop. For Android, readiness depends on one physical-phone session (install → menu → five levels). If the phone
reproduces DEF-12, that becomes the first item for Week 16.

![Win after level 5](../Evidence/W15_E07_you_win_after_level5.jpg)

*E07 – YOU WIN after clearing level 5 with SIRKO (score 500, 2 hearts left), session part 2, 2026-12-05.*

![Game over](../Evidence/W15_E08_try_again_game_over.jpg)

*E08 – TRY AGAIN after three real hits on level 3 ("YOU HIT THE GARTER").*

| Evidence file | What it shows |
|---|---|
| W15_E01_normal_jump_in_air.jpg | Normal jump at level 1 (impulse jump) |
| W15_E02_round_cleared_card.jpg | NICE JUMP / ROUND 1 CLEARED / CONTINUE |
| W15_E03_holders_raising_band.jpg | Holders raising the band to level 2 (input locked) |
| W15_E04_cartwheel_level3.jpg | CARTWHEEL in progress (own movement) at level 3 |
| W15_E05_garter_hit_level4.jpg | Moment of contact with the band at its highest sway (the OUCH badge appears just after) |
| W15_E06_sirko_level5.jpg | SIRKO somersault over the level-5 band |
| W15_E07 / E08 | Win and game-over cards |
| W15_E09_pause_card.jpg | PAUSED card with volumes |
| W15_E10 / E11 frame strips | Earlier frame-by-frame cartwheel/sirko captures (2026-12-04) |
| W15_playmode_session_log_part1/part2_2026-12-05.txt | Raw values for every FT / NT / BT row |
