# Chinese Garter — project guide

2D **landscape-only** Android game (Unity **6000.3.23f1**, URP 2D, uGUI + TextMeshPro, legacy Input Manager)
based on the Filipino playground game: jump over a rising elastic garter.

**Orientation: LANDSCAPE ONLY** (since Dec 2026; never switch back to portrait). Player Settings: default orientation
Auto Rotation with only Landscape Left/Right allowed; `OrientationLock` (RuntimeInitializeOnLoad) enforces the same at runtime.

## Actual game rules (do not change without being asked)

- Difficulty comes from `Assets/Resources/Difficulty/{Easy,Normal,Hard}.asset` (`DifficultySettings`):
  Easy 4 rounds / 3 lives / start 0.45 / step 0.10 · Normal 5 / 3 / 0.65 / 0.13 · Hard 6 / 2 / 0.85 / 0.13.
  Garter (band centre) height = `startHeight + (round-1) * heightStep`, capped at `maxHeight`.
- **Swaying garter:** the two holders bounce the band *upward* from the round height:
  `sway = SwayForRound(r) * (1 - cos(2πt/swayPeriod)) / 2` (starts at its lowest each round).
  Easy 0.50 (+0) / 2.4 s · Normal 0.60 (+0.05/round, max 0.8) / 2.0 s · Hard 0.70 (+0.05, max 0.95) / 1.6 s.
  Jump force Easy 10.2 · Normal 10.9 · Hard 11.47 (gravityScale 2). Measured in Play mode: the feet rise
  2.55 / 2.92 / 3.24, so the last round still clears by 0.20 / 0.15 / 0.14 at the band's lowest point
  (`GameManager.LogRoundPlan` logs the margins per round and warns if one becomes impossible).
  Keep that property when retuning: every round must be clearable at the lowest sway.
- The base height changes only after CONTINUE: `GarterController.SetRound(..., animate:true)` raises it
  smoothly (~0.9 s); `InputEnabled` is false while raising, so it never moves mid-jump.
- **Release 1.0.0 plays one fixed five-level game = the Normal settings (5 rounds, 3 lives).** The menu has no
  difficulty picker any more (user decision, Dec 2026; `MainMenu.BuildDifficultyRow` removes the old row and forces Normal).
  Easy/Hard assets and code paths remain but are unreachable from the UI. HUD reads "LEVEL n OF 5".
- `GameSession` (static) carries the difficulty from MainMenu to Game (always Normal now).
- Player = Rigidbody2D + 1×1 BoxCollider2D. `PlayerJump.Jump()` only works when grounded **and**
  `GameManager.InputEnabled` (false during result cards, pause, garter raising, 0.7 s after a hit, scene loads).
- `GarterDetector` judges each jump exactly once: `PlayerJump.Jumped` opens an attempt; if the feet
  (collider bottom) get above `GarterController.BandTop` at any moment, it counts as cleared; on
  `PlayerJump.Landed` → `LevelCleared()` or `LoseLife(ReasonHitGarter)` ("YOU HIT THE GARTER").
- **BUWELO (running start)** — `PlayerMovement`: holding a direction accelerates 3.0 → 5.2 u/s (7 u/s²);
  `Momentum` = speed share × run distance share (full at 1.0 u). Only a run-up that *started on one side and
  heads toward/through the middle* counts (`RunningTowardGarter`, uses the run's start x). `PlayerJump` adds `momentum × 0.35` height via v² = v0² + 2gh (capped, used once,
  reset on landing / stop / turn). In the air there is no steering, only a small drift (≤ 1.2 u/s).
- **Techniques** — `JumpTechniques`. Landscape HUD has four separate buttons: JUMP (normal jump), SCISSOR, CARTWHEEL,
  SIRKO; a skill button calls `PlayerJump.JumpWith(t)` (select + jump at once; reverts to NORMAL if the jump can't happen).
  A selection is used by one jump, then goes back to NORMAL. Keys 1-4 arm a move for the next jump. Locked moves stay
  visible, greyed, "LOCKED", not tappable. NORMAL; SCISSOR (+0.10, unlocks at band top
  ≥ 55 % of the hero's 3.98-unit height); CARTWHEEL (+0.20, needs momentum ≥ 0.4, else −0.15; ≥ 62 %);
  SIRKO (+0.30, needs ≥ 0.8, else −0.25; ≥ 68 %). They only change the real height budget; the detector still decides.
- **NORMAL / SCISSOR use the ordinary jump impulse. CARTWHEEL / SIRKO do NOT**: `PlayerJump.Jump()` hands them to
  `AcrobaticTechnique`, which makes the Rigidbody2D Kinematic and moves it along the technique's own path
  (cartwheel = star pose wheeling over its hands, feet = collider point, feet swing clamped to ±2.25;
  sirko = crouch, spring, tucked 360° somersault, collider bottom = lowest point of the ball), then restores
  Dynamic and calls `ForceLand` (→ `Landed`). Height budget = 0.964·v²/2g (the measured real-jump efficiency),
  so they are exactly as high as the equivalent jump. Fumbled moves still play their own animation.
- A jump only gets a verdict if the player was between the fists (`GarterDetector.IsOverBand`); a hop beside the
  band counts as nothing.
- **No fall-off failure.** The DeathZone object/script were removed, the ground collider is 24 units wide and
  `PlayerMovement` clamps x to ±1.45 (between the holders, at ±2.7). The only way to lose a life is failing the garter.
- Each clear = +100 score. Last round cleared → YOU WIN card. Lives 0 → TRY AGAIN card.
- `GarterClearZone.cs` exists but is not used by any scene.

## Architecture

Two scenes in the build: `Assets/Scenes/MainMenu.unity`, `Assets/Scenes/Game.unity` (`SampleScene` is disabled).
The themed scenes are produced by **idempotent, Edit-mode-safe builders**: `MainMenu.ApplyTheme()` and
`GameManager.ApplyTheme()`. **Tools → Chinese Garter → Bake Scenes** (`Editor/SceneBaker`) runs them in Edit mode
and saves both scenes, so the editor, Play mode and builds show the same objects. At runtime `Start()` runs them
again (they find/restyle, never duplicate) and re-wire code listeners with `UITheme.Wire` (AddListener is never
saved with a scene). **After changing a builder, re-run Bake Scenes.** Builders must: find before create, use
`UITheme.DestroySafe`, avoid Play-only APIs, and wire buttons through `UITheme.Wire/EnsureButton`.
Persistent button wiring kept from the original scenes:
- MainMenu: `StartButton → MainMenu.StartGame`, `HowToPlayButton → ShowHowToPlay`, `BackButton → HideHowToPlay`.
- Game: `JUMP → PlayerJump.Jump`, `PlayAgainButton → GameManager.PlayAgain`, `RestartButton → GameManager.RestartGame`,
  `LeftButton/RightButton` (`MobileMoveButton`) are kept in the scene but **hidden**: movement is the `MoveJoystick`
  (`VirtualJoystick`, drag left/right → `PlayerMovement.SetMobileMove`). Skill buttons `Skill_SCISSOR/CARTWHEEL/SIRKO` are
  created and wired in code. The old `TechniquePanel` (MOVE list) is removed by the builder.
- Lookups are **by GameObject name** (`LevelText`, `ScoreText`, `Heart1-3`, `WinPanel`, `GameOverPanel`, `JUMP`, …).
  Renaming scene objects breaks the UI silently (warnings only).

| Script | Role |
|---|---|
| `GameManager` | Game rules (Gameplay region: `LevelCleared`, `ContinueToNextRound`, `LoseLife`, `FinishRun`) + Game-scene presentation (HUD, result cards, backdrop fit, camera fit). Single instance, no other manager. |
| `MainMenu` | Menu: backdrop, logo, hero, PLAY / HOW TO PLAY (no difficulty picker), How-to card, Settings card. |
| `UITheme` | Palette, 9-slice kit loader (`Resources/UI/Kit`), `StyleButton/StyleLabel/StyleTitle`, create helpers, `ShowModal/HideModal`, CanvasScaler setup. |
| `PauseMenu` | Pause button + card (Resume/Restart/volumes/Main Menu). Added at runtime to the GameManager object. Escape (Android back) and app-background pause. |
| `SettingsUI` | Volume stepper rows shared by Settings and Pause. |
| `AudioManager` | Self-bootstrapping persistent audio (`Resources/Audio`); volumes saved in PlayerPrefs `cg.musicVolume` / `cg.sfxVolume`. |
| `GarterController` | On `Garter` (ExecuteAlways): round height, upward sway, smooth raise, twang on hit; every frame aims both holders' arms and stretches the band sprite + trigger BoxCollider2D between the two fists. |
| `GarterHolder` | On `Holders/Holder_Left|Right` (body `Art/Holder_Body`, child `Arm` = `Art/Holder_Arm` pivoting at the shoulder). `AimAt(y)` returns the fist position. Right holder = mirrored (scale x < 0). |
| `GarterDetector` | Attempt-based verdict per jump (see rules). |
| `HolderAnimator` | On each holder: moods Holding / Cheering (player building a run-up) / Celebrating (clear, until CONTINUE) / Concerned (hit, 1.4 s) / Raising (garter going up). Body-only motion (art has one face and a painted-in free arm); runs on unscaled time; GarterController (execution order 100, LateUpdate) re-aims the arm afterwards so fists stay on the band. |
| `JumpTechniques` | Technique unlocks / selection / height bonus (see rules). |
| `PlayerJump` / `PlayerMovement` | Jump + `Jumped`/`Landed` events + measured `LastJumpHeight`, `IsPerformingSkill`, `LastUsedJumpImpulse`; walking (arrows/A-D/on-screen arrows), clamp ±1.45, `Facing` (movement pauses during a skill). |
| `AcrobaticTechnique` | CARTWHEEL / SIRKO movement (see rules); exposes `VisualAngle/VisualScale/VisualPivot` that PlayerArtState applies to Spin. |
| `PlayerProfile` / `ProfileUI` | PT5 local profile (PlayerPrefs `cg.profile.v1` JSON: id, name, best score, highest round, difficulty…) with validation, corruption recovery (`cg.profile.v1.corrupt`), reset; menu chip + PLAYER card + CREDITS card (`Resources/Credits.txt`). GameManager records each finished run. |
| `PlayerArtState` | Animator driver (visual only). Rig: `Player > PlayerArt (feet, size 0.2695, facing = scale.x sign) > Spin (cartwheel/sirko turn, driven from real takeoff time + planned air time) > Pose (Animator, Resources/Animations/Boy.controller) > Sprite`. Params Speed, RunSpeed, Grounded, VSpeed, Technique, Hurt, Win; states Idle, Run, Jump, Scissor, Cartwheel, Sirko, Land, Hurt, Win (air states never go to Run). Scissor = jump pose mirrored every half cycle; Cartwheel = star pose + Spin; Sirko = tucked + whipped Spin (no dedicated limb artwork exists). Clips are generated by `SceneBaker.BuildBoyAnimations` — no run artwork exists, Run = Boy_Idle with bob/lean. Old `Assets/Scenes/Player.controller` + `Player_*.anim` are unused stubs, kept. Cartwheel/Sirko clips are 1 s long and play at `SkillSpeed` = 1/duration; no per-limb art exists (poses: Idle, Jump=tuck, Celebrate=star, Sad). |
| `VirtualJoystick` | Bottom-left move joystick (zone `MoveJoystick` > `Track` > `Knob`): drag left/right, dead zone 22 %, one finger, releases on up/disable. |
| `OrientationLock` | Landscape-only rule at runtime (before the first scene loads). |
| `Editor/LandscapeArtBuilder` | *Build Landscape Backdrops*: mirror-tiles the portrait paintings into `BG_Game_Wide` / `BG_Menu_Wide`. |
| `SafeAreaFitter` | `SafeArea` container; HUD/menu controls live inside it. Backgrounds, scrims and cards stay on the canvas root. |
| `ConfettiBurst`, `ButtonPressFeedback` | Purely visual effects (press squash is auto-added by `UITheme.StyleButton`). |
| `Editor/SceneBaker` | *Tools/Chinese Garter/Bake Scenes* + *Rebuild Boy Animations*. `BakeAll(false)` for automation (discards unsaved changes in the open scene). |
| `Editor/AndroidBuild` | *Tools/Chinese Garter/Build Android APK* → `Build/Asset/ChineseGarter_v<bundleVersion>_Android.apk` + `Build/Asset/build_result.txt` (required release folder; not `Assets/`) (`BuildDeferred()` for automation). |
| `Editor/BrandingBuilder` | *Build App Icon + Branding*: composes `Assets/Branding/Icon_{Background,Foreground,Legacy,Round}.png` from the boy + holder art, sets Android adaptive/round/legacy icons, product name "Chinese Garter", version 1.0.0. |
| `Editor/TestRunHook` + `Editor/Tests/PlayerProfileTests` | *Run EditMode Tests* → `Project_Submission/Week_15/AS3/evidence/editmode_test_results.txt`. |
| `Editor/UIRoundedSpriteGenerator` | Regenerates the kit PNGs (menu *Tools/Chinese Garter*). `Chip_Dark.png` was added by hand with the same geometry. |

## Navigation flow

MainMenu → PLAY → Game. HOW TO PLAY / gear → modal cards (GOT IT / DONE / back button close them).
Game: clear → **NICE JUMP! / ROUND n CLEARED** card → CONTINUE → holders raise the band → next round …
last clear → **YOU WIN!** (PLAY AGAIN / MAIN MENU). Hit → band twang, Hurt animation, "OUCH!" badge (player stays put); last life →
**TRY AGAIN!** (RETRY / MAIN MENU). Pause button / back → PAUSED card.
Scene loads go through `GameManager.BeginSceneLoad()` / `MainMenu.loading` so repeated taps load once.

## UI design system

Reference: cartoon Filipino playground. Canvas reference **1920×1080**, **CanvasScaler Expand** (`UITheme.Reference`,
`UITheme.CanvasSizeFor(aspect)`): the canvas is ≥ 1920 wide and ≥ 1080 tall, so 20:9 phones get a wider canvas and 4:3 / 16:10
tablets a taller one; corner-anchored controls move out, centred cards (≤ 1720×900) never clip.
Landscape layouts: Menu = left column (logo, ribbon, PLAY, HOW TO PLAY, x = −470) + hero scene right (x = +470),
profile chip top-right next to the gear. Game HUD = score + hearts top-left, LEVEL chip + round pips top-centre, pause top-right,
joystick bottom-left, JUMP + skill column bottom-right, run-up meter bottom-centre, toast / OUCH badge top-centre under the HUD.
Cards are horizontal (result cards: pose left, text + buttons right; How-to: three tiles side by side; Pause: actions left,
volumes right). Kit: `Btn_Primary` yellow (main action), `Btn_Secondary` wooden brown, `Btn_Arrow`
round brown, `Panel_Cream` cards, `Banner_Brown` level chip, `Chip_Dark` navy score chip, `Ribbon_Red` subtitles,
`Pill_White` rows. Colours in `UITheme` (Yellow, Orange, Red, Brown, DeepBrown, Cream, Sky…).
Big headings use `UITheme.StyleTitle` (outline + face dilate). TMP outlines come from **shared preset materials**
`Resources/UI/FontMaterials/Label_Oxx_Dyy.mat` (OUTLINE_ON, DeepBrown outline), created on demand by
`UITheme.FontPreset` — never per-label `fontMaterial` instances (those are lost when a scene is saved).
Character art: `Resources/UI/Icons/Boy_{Idle,Jump,Celebrate,Sad}.png` share one 1024×1536 canvas + pivot; keep it that way.
Holders: `Art/Holder_Body.png` (pivot = feet), `Art/Holder_Arm.png` (pivot = shoulder, drawn at 33.2°, length 376 px),
`Art/Holder_Full.png` (menu/How-to composite, fist at canvas px (900,222)). Holders at x = ±2.7, scale 0.29.
Backdrops are landscape composites made by `Editor/LandscapeArtBuilder` (*Build Landscape Backdrops*) from the original
portrait paintings, never stretched: `Art/BG_Game_Wide.png` = [mirror|original|mirror] 3072×1536, `Art/BG_Menu_Wide.png` =
[original|mirror] 2048×1536. The game backdrop is anchored so pixel row 1090 (its dirt path) sits on the ground top.
Camera (`FitCameraToPlayfield`): ground line at 16 % of screen height, a full Hard jump (head y 6.0) below 82 %, and the
playfield (±3.95) inside the centre strip left free by the controls (`ControlReserve` 600 canvas units each side);
Edit mode uses the 1920×1080 aspect; computed from constants (never drifts).
Sorting: backdrop −100, band −12, holder body −11, arm −10, hero 5.

## Rules for future changes

- Keep game rules in GameManager's Gameplay region and the detector/physics scripts; UI only reads state.
- Don't add a second game manager, a second score path, or fake/simulated results.
- Every new themed button: `UITheme.CreateButton` / `StyleButton` (gives click sound + press feedback).
- Modal UI must use `UITheme.CreateScrim` + `ShowModal` so nothing underneath stays tappable.
- New art goes under `Assets/Resources/...` (loaded by path) with a sprite `.meta` (TextureImporter type 8).

## Build & test

- Git: local repo, baseline `ee30e99`; never push without the user's authorization. Submission docs live in `Project_Submission/`.

- Open in Unity 6000.3.23f1, play from `MainMenu`. Keys: Enter = Play, Space = Jump, arrows = move, R = restart, Esc = pause/back.
- Android: *Tools → Chinese Garter → Build Android APK* (package id `com.angelocauilan.chinesegarter`, landscape,
  min SDK 25; uses the SDK/NDK/OpenJDK bundled under the editor's `PlaybackEngines/AndroidPlayer`).
- Keys in Game: Space / W / Up = jump, arrows or A/D = move, 1-4 = technique.
- Compile check without focusing Unity: run Unity's Roslyn (`Editor/Data/DotNetSdkRoslyn/csc.dll` via `netcorerun.exe`)
  with `Library/Bee/artifacts/*/Assembly-CSharp.rsp` (redirect `-out`/`-refout`).
- The MCP for Unity bridge (package `com.coplaydev.unity-mcp`) listens on `127.0.0.1:6400` while the editor is open:
  8-byte big-endian length-framed JSON `{"type": "...", "params": {...}}`; `manage_editor` play/stop, `read_console`,
  `execute_code` (runs C# in the editor) allow driving Play mode and rendering the camera+canvas to a
  RenderTexture for landscape screenshots (e.g. 1920×1080, 1280×720, 2400×1080, 1600×1200).
