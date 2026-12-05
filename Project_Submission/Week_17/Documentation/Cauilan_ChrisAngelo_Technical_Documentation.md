# Chinese Garter – Technical Documentation (release 1.0.0)
<!-- ALSO: Week_18/PA2/Cauilan_ChrisAngelo_PA2_Technical_Report.pdf -->

| | |
|---|---|
| Student | Chris Angelo T. Cauilan · MOBILE DEV 002 · Instructor Jayson S. Nacorda, MIT |
| Version | 1.0.0 (versionCode 1), source commit `16dd60c`, tag `v1.0.0-rc1` (`a346cb3`), branch `main` |
| Engine / platform | Unity 6000.3.23f1 (URP 2D, uGUI, TextMesh Pro, legacy Input Manager) / Android 7.1+ ARM64, landscape |
| Date | 2026-12-05 |

## 1. Concept and theme

A mobile adaptation of the Filipino schoolyard game *Chinese garter* (theme: Philippine Games and Sports). Two NPC holders
stretch an elastic band, and the player jumps over it. The band rises after each cleared level. A running start (*buwelo*)
and the moves SCISSOR, CARTWHEEL and *SIRKO* give extra height. Release 1.0.0 is one fixed game of **five levels** with
**three hearts**. See SA5 for the full theme-to-mechanics justification.

## 2. Architecture

![Architecture overview](../Evidence/W17_D_architecture_overview.png)

- **Rules in one place:** `GameManager` (Gameplay region: `LevelCleared`, `ContinueToNextRound`, `LoseLife`, `FinishRun`), `GarterDetector`, `PlayerJump`, `PlayerMovement`, `JumpTechniques`, `AcrobaticTechnique`. The UI only reads state.
- **Event flow:** `PlayerJump.Jumped` opens an attempt → `GarterDetector` watches the feet against `GarterController.BandTop` → `PlayerJump.Landed` → `GameManager.LevelCleared()` or `LoseLife(ReasonHitGarter)`.
- **Scene generation:** the themed scenes are built by idempotent builders (`MainMenu.ApplyTheme`, `GameManager.ApplyTheme`), baked with *Tools > Chinese Garter > Bake Scenes*, and rewired at runtime with `UITheme.Wire`. Objects are found by name (`LevelText`, `ScoreText`, `Heart1-3`, `JUMP`, …).

## 3. Scene structure

| Scene (build index) | Main objects |
|---|---|
| `Assets/Scenes/MainMenu.unity` (0) | Canvas (SafeArea: logo, ribbon, PLAY, HOW TO PLAY, profile chip, gear), hero scene with two holders, How-to / Settings / Player / Credits cards |
| `Assets/Scenes/Game.unity` (1) | Camera, backdrop `BG_Game_Wide`, ground, `Garter` (GarterController + band + trigger), `Holders/Holder_Left`, `Holder_Right`, `Player` (Rigidbody2D, PlayerArt > Spin > Pose), HUD canvas (score, hearts, LEVEL chip, pips, pause, MoveJoystick, JUMP, Skill_SCISSOR / CARTWHEEL / SIRKO, run-up meter), result cards |

`SampleScene` is in the project but disabled in the build. `GarterClearZone.cs` and the old `Player.controller` stubs are unused.

## 4. Important scripts and classes

| Script | Role |
|---|---|
| `GameManager` | Single game manager: rules (Gameplay region), HUD, result cards, camera fit, `LogRoundPlan` (fairness log) |
| `GarterController` | Level height, upward sway, smooth raise (~0.9 s), twang on hit; aims both holders' arms and stretches the band every frame |
| `GarterHolder`, `HolderAnimator` | Holder rig (`AimAt` returns the fist); moods Holding / Cheering / Celebrating / Concerned / Raising |
| `GarterDetector` | One verdict per jump; only when the player is between the fists |
| `PlayerMovement` | Walk/run (3.0 → 5.2 u/s), clamp ±1.45, BUWELO momentum |
| `PlayerJump` | Jump impulse, `Jumped` / `Landed` events, `JumpWith(technique)` for the skill buttons |
| `JumpTechniques` | Unlocks (55 / 62 / 68 % of hero height), one-shot selection, bonus / fumble |
| `AcrobaticTechnique` | CARTWHEEL / SIRKO path (Kinematic body, own height budget 0.964·v²/2g) |
| `PlayerArtState` | Animator driver: Idle, Run, Jump, Scissor, Cartwheel, Sirko, Land, Hurt, Win |
| `VirtualJoystick` | Bottom-left drag joystick, dead zone 22 %, one finger |
| `PlayerProfile`, `ProfileUI` | Local profile (PT5) |
| `PauseMenu`, `SettingsUI`, `AudioManager` | Pause card, volume rows, persistent audio |
| `UITheme`, `SafeAreaFitter`, `OrientationLock` | Design system, safe area, landscape lock |
| Editor: `SceneBaker`, `AndroidBuild`, `BrandingBuilder`, `LandscapeArtBuilder`, `TestRunHook` | Bake scenes, build the APK into `Build/Asset/`, icon, wide backdrops, test report |

## 5. Game flow

MainMenu → PLAY → Level 1 → (clear → NICE JUMP → CONTINUE → band rises) × 4 → level 5 clear → **YOU WIN** (PLAY AGAIN /
MAIN MENU). A hit costs a heart; at 0 hearts **TRY AGAIN** (RETRY / MAIN MENU). Pause button / Android back → PAUSED
(RESUME, RESTART, volumes, MAIN MENU). Scene loads go through `GameManager.BeginSceneLoad()`, so repeated taps load once.

## 6. Controls

| Action | Phone | Editor keyboard |
|---|---|---|
| Move / run-up | Joystick (bottom-left), drag left / right | Arrows, A / D |
| Jump | JUMP! (bottom-right) | Space, W, Up |
| Moves | SCISSOR / CARTWHEEL / SIRKO buttons next to JUMP (grey "LOCKED" until unlocked) | 2–4 arm a move, then jump |
| Pause / back | Pause button, Android back | Esc |

## 7. Five-level progression

Normal rules (`Assets/Resources/Difficulty/Normal.asset`): 5 levels, 3 hearts, start height 0.65, step 0.13, sway 0.60 (+0.05 per level, max 0.80),
period 2.0 s, jump force 10.9 (gravity scale 2). Band top relative to the hero's height: 57 / 60 / 63 / 67 / 70 %. Every
level is clearable at the band's lowest point (margins +0.77 … +0.25; test TC_G02). The intended named tiers (ankle →
"mother/father jump") are **not** implemented as named heights (see SA5).

## 8. Garter holders

Two holders at x = ±2.7 (scale 0.29). Each frame `GarterController` (execution order 100, LateUpdate) aims the arm sprites
at the band ends and stretches the band and trigger collider between the two fists. `HolderAnimator` changes the body
pose by mood on unscaled time. Verified: fists stay on the band ends in every mood (PM-07).

## 9. Jumping mechanics

- **NORMAL / SCISSOR:** impulse jump (SCISSOR +0.10 height, unlocked from level 1).
- **CARTWHEEL** (+0.20, needs momentum ≥ 0.4, otherwise −0.15) and **SIRKO** (+0.30, needs ≥ 0.8, otherwise −0.25) move along their own path. The body is Kinematic during the move, then restored to Dynamic and landed.
- **BUWELO:** momentum = speed share × run-distance share; up to +0.35 height (v² = v0² + 2gh).
- **Verdict:** cleared if the feet (collider bottom) are above `BandTop` at any moment of the attempt while between the fists.

Measured: standing rise 2.92; full run-up 3.27; CARTWHEEL after a run-up 3.44; SIRKO after a run-up 3.56.

## 10. Player data and services

Local profile only (`PlayerPrefs` `cg.profile.v1`). No account, network, cloud or analytics calls. See PT5. Volumes are in
`cg.musicVolume` / `cg.sfxVolume`.

## 11. Setup and build

1. Install Unity **6000.3.23f1** with Android Build Support (SDK/NDK/OpenJDK bundled).
2. Open the project folder; open `Assets/Scenes/MainMenu.unity`; press Play.
3. After changing a UI builder: *Tools > Chinese Garter > Bake Scenes*.
4. Build: *Tools > Chinese Garter > Build Android APK* → `Build/Asset/ChineseGarter_v1.0.0_Android.apk` and `Build/Asset/build_result.txt`.
5. Tests: *Tools > Chinese Garter > Run EditMode Tests* → `Project_Submission/Week_15/Evidence/editmode_test_results.txt`.

## 12. Testing

30/30 EditMode tests; Play-mode functional, negative and boundary tests all pass in the editor except the Android emulator
launch (DEF-12). Android gameplay is not yet verified on a physical phone. See the Week 15 AS3 milestone.

## 13. Performance

APK 51,509,787 bytes. IL2CPP code and metadata make up 47.7 %, and unused Purchasing / Analytics SDKs add Java code and
permissions. Device frame-time / memory profiling is **pending**. See SA6 and the Week 16 AS3 report.

## 14. Known limitations

1. Gameplay on a physical Android phone has not been verified. On the Pixel 6 x86_64 emulator the app stopped responding before the menu (DEF-12).
2. Debug-signed APK (no release keystore). It is not for store publication.
3. INTERNET / BILLING / ACCESS_NETWORK_STATE permissions come from unused Unity packages.
4. Named height tiers (ankle … head, mother/father jump) are not implemented; the HUD shows LEVEL n OF 5.
5. No timing assist, reduce-motion option or screen-reader support. The Credits text is small.
6. Moves use whole-body poses (no per-limb animation frames); Run reuses the Idle art with bob/lean.
7. The audio source and licence are not confirmed yet.
8. Easy / Hard rule assets still exist but cannot be reached from the UI.

## 15. Credits and licences

| Resource | Source | Licence / status |
|---|---|---|
| Unity 6000.3.23f1, URP, TextMesh Pro, Unity Test Framework | Unity Technologies | Unity terms |
| Liberation Sans | Bundled with TextMesh Pro | SIL Open Font License 1.1 |
| Characters, holders, backgrounds | AI-generated images, cut out and edited for the game | AI-generated; disclosed (tool name to be confirmed by the student) |
| UI kit sprites, launcher icon, wide backdrops | Generated in the project by editor scripts from the project's own art | Project-made |
| Music `BGM_Playground.mp3`, SFX `SFX_Button/Fail/Jump/Success.mp3` | **Unknown**: no source metadata | **Must be confirmed by the student** |
| MCP for Unity, Aura for Unity | GitHub (CoplayDev, ramenvr) | Editor-only development tools, not in the APK |
| Code assistance | Claude Code (Anthropic); earlier documents ChatGPT (OpenAI) | Disclosed in `Shared/Cauilan_ChrisAngelo_AI_and_Third_Party_Disclosure.md` |
