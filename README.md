# CHINESE GARTER

A 2D landscape Android game based on the Filipino playground game *Chinese garter* (luksong garter).

## Project information

| Field | Value |
|---|---|
| Game title | Chinese Garter |
| Student | Chris Angelo T. Cauilan (student number: _to be added_) |
| Course | MOBILE DEV 002 – Advanced Mobile Application Development (instructor: Jayson S. Nacorda, MIT) |
| Selected theme | Philippine Games and Sports |
| Genre | 2D casual timing / platform-jump game |
| Platform | Android 7.1+ (min SDK 25, target SDK 36), 64-bit ARM, **landscape only** |
| Engine | Unity 6000.3.23f1 (URP 2D, uGUI + TextMesh Pro) |
| Current version | 1.0.0 (versionCode 1) |
| Build identifier | Source commit `16dd60c`; release-candidate tag `v1.0.0-rc1` → `a346cb3`; APK SHA-256 `9d3ab3622447940dcb3a1fcd280e3cda0219c92a5012dbec1986ce101d4ed64d` |

## Game description

Two friends (NPC holders) stretch a red garter. You jump over it, and after every clear they raise it. The goal is to clear
all **five levels** without losing your **three hearts**.

**Core loop:** watch the band bounce → walk or take a running start → JUMP or use a move → the game checks whether your feet
passed over the band → +100 and CONTINUE (the band rises), or lose a heart and try again → YOU WIN after level 5 /
TRY AGAIN at 0 hearts.

## Gameplay features

- **Two garter holders** whose fists stay on the band ends. Moods: holding, cheering during a run-up, celebrating, concerned, raising the band.
- **Swaying garter:** the holders bounce the band upward; every level is clearable at its lowest point.
- **Progressive five-level system:** automatic, LEVEL n OF 5. The player does not choose a difficulty; the Normal rules are used.
- **Virtual joystick** (bottom left) for left / right movement.
- **JUMP** (normal jump), **SCISSOR** (+0.10, from level 1), **CARTWHEEL** (+0.20, unlocks at level 3, needs a run-up), **SIRKO** (somersault, +0.30, unlocks at level 5, needs a full run-up). CARTWHEEL and SIRKO have their own movement and animation.
- **Buwelo (running start):** run in from the side to jump up to 0.35 higher (RUN-UP meter).
- **Success:** +100 and NICE JUMP. **Failure:** touching the band costs a heart (OUCH). There is no falling off: the only way to lose is the garter.
- Local player profile (nickname, best score), pause, volume settings, How to Play, credits.

## Application information

| Field | Value |
|---|---|
| Android app name | Chinese Garter |
| Application ID | `com.angelocauilan.chinesegarter` |
| Orientation | Landscape Left / Right only (`OrientationLock` at runtime) |
| Icon | Adaptive, round and legacy icons made from the game's boy and holder art (`Assets/Branding/`, *Build App Icon + Branding*) |
| APK | `Build/Asset/ChineseGarter_v1.0.0_Android.apk` (51,509,787 bytes; identical copy in `Builds/Android/`) |
| Signing | Unity debug key (test build, not for the Play Store) |

## Controls

| Action | Phone | Keyboard (editor) |
|---|---|---|
| Move / run-up | Joystick, bottom left: drag left / right | Arrows, A / D |
| Jump | JUMP!, bottom right | Space, W, Up |
| Moves | SCISSOR / CARTWHEEL / SIRKO next to JUMP (grey "LOCKED" until unlocked) | 2–4 arm a move, then Space |
| Pause / back | Pause button, Android back | Esc |
| Restart run | Pause → RESTART | R |

## Installation

1. Device: Android 7.1 or newer, 64-bit ARM.
2. Copy `Build/Asset/ChineseGarter_v1.0.0_Android.apk` to the phone, allow *Install unknown apps* for the file manager, tap **Install**. Or run `adb install -r Build/Asset/ChineseGarter_v1.0.0_Android.apk`.
3. Launch **Chinese Garter** from the app drawer and hold the phone sideways.

Build from source: open the folder in Unity 6000.3.23f1 → `Assets/Scenes/MainMenu.unity` → Play. To build the APK use
*Tools > Chinese Garter > Build Android APK*, which writes `Build/Asset/ChineseGarter_v<version>_Android.apk` and `Build/Asset/build_result.txt`.
After changing a UI builder, run *Tools > Chinese Garter > Bake Scenes*. Tests: *Tools > Chinese Garter > Run EditMode Tests*.

## Architecture

- **Scenes:** `MainMenu.unity` (menu, profile, settings, how-to, credits) and `Game.unity` (garter, holders, player, HUD, result cards).
- **Main scripts:**
  - `GameManager` (rules, HUD, cards);
  - `GarterController`, `GarterHolder`, `HolderAnimator`, `GarterDetector`;
  - `PlayerMovement`, `PlayerJump`, `JumpTechniques`, `AcrobaticTechnique`, `PlayerArtState`;
  - `VirtualJoystick`, `PauseMenu`, `SettingsUI`, `AudioManager`, `UITheme`, `SafeAreaFitter`, `OrientationLock`;
  - `PlayerProfile` and `ProfileUI` (player data).
- **Important GameObjects:** `Garter`, `Holders/Holder_Left`, `Holders/Holder_Right`, `Player` (`PlayerArt > Spin > Pose`), `MoveJoystick`, `JUMP`, `Skill_SCISSOR` / `Skill_CARTWHEEL` / `Skill_SIRKO`, `LevelText`, `ScoreText`, `Heart1-3`, `WinPanel`, `GameOverPanel`. The UI is found by name, so renaming breaks lookups. No prefabs are used for gameplay: the scenes are produced by builder code and baked.
- **Player data:** an offline local profile in PlayerPrefs (`cg.profile.v1`) with validation, corruption recovery and reset. There is no account, network or cloud.
- Developer guide: `CLAUDE.md`.

## Testing and performance

| Area | Result (2026-12-05) |
|---|---|
| EditMode tests | 30 passed, 0 failed |
| Play-mode tests (editor) | Five levels → YOU WIN, CARTWHEEL / SIRKO clears, hit / game over / retry, pause, background pause, rapid input, profile errors: all pass |
| Android emulator (Pixel 6, Android 14, x86_64) | Installs; name, icon and landscape correct; **stopped responding before the main menu** (DEF-12) |
| Physical Android phone | **Not tested yet** |
| Known defects | DEF-12 (emulator launch), small Credits text |
| Profiler measurements | **None yet** (device profiling pending); APK size analysed: IL2CPP code + metadata 47.7 % of 51.5 MB |
| Optimization results | None yet |

Details: `Project_Submission/Week_15/AS3_Testing/`, `Project_Submission/Week_16/`.

## Known limitations

- Gameplay on a physical Android phone is not yet verified. On the emulator the app stopped responding before the menu.
- Debug-signed APK.
- INTERNET / BILLING / ACCESS_NETWORK_STATE permissions come from the unused Unity Purchasing / Analytics packages.
- The named playground heights (ankle → head, "mother/father jump") are not implemented as named tiers.
- No screen-reader support, timing assist or reduce-motion option.
- The audio source still needs to be confirmed.

## Submission and repository

| Field | Value |
|---|---|
| Repository URL | **None yet**: local Git only, nothing pushed (create a remote and push when you decide) |
| Branch | `main` |
| Release commit / tag | `16dd60c` (APK source); `v1.0.0-rc1` → `a346cb3`; documentation commits after that (see `git log`) |
| Final tag | `v1.0.0`: to be created after the final review |
| Weekly folders | `Project_Submission/Week_13` … `Week_18`, `Project_Submission/Shared` |
| Evidence index | `Project_Submission/Week_18/Evidence_Portfolio/Cauilan_ChrisAngelo_Evidence_Portfolio.pdf` |

## Credits and disclosure

- Unity 6000.3.23f1 and TextMesh Pro; Liberation Sans font (SIL OFL 1.1).
- Art: AI-generated and edited for the game. Music and SFX: **source to be confirmed**.
- Code and documents were written with AI assistance: Claude Code (Anthropic) and, for the earlier drafts, ChatGPT (OpenAI). All of it is disclosed.

See the in-game CREDITS card (`Assets/Resources/Credits.txt`) and
`Project_Submission/Shared/Cauilan_ChrisAngelo_AI_and_Third_Party_Disclosure.md`.
