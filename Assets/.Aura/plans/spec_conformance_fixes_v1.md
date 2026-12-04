# Chinese Garter — Spec Conformance Fixes

## Objective
Make the playable build match the design brief: menu difficulty picker (Easy/Normal/Hard, with rounds inside the chosen difficulty), Main Menu buttons on both end screens, a "NICE JUMP!" round-clear beat, full audio (button/jump/success/fail + looping music), garter holders, and a portrait-only build.

## Changes
- `Assets/Scripts/DifficultySettings.cs` - (create) `ScriptableObject`: `label`, `startHeight`, `heightStep`, `rounds`, `jumpForce`, `lives`, `maxHeight` for the clear check tolerance.
- `Assets/Scripts/GameSession.cs` - (create) static holder: `Difficulty` enum + `Selected` setting set by the menu, read by `GameManager` after the scene load; defaults to Normal when playing the Game scene directly.
- `Assets/Resources/Difficulty/Easy.asset`, `Normal.asset`, `Hard.asset` - (create via `execute_script`) tuned instances of `DifficultySettings`.
- `Assets/Scripts/AudioManager.cs` - (create) DontDestroyOnLoad singleton bootstrapped with `[RuntimeInitializeOnLoadMethod(BeforeSceneLoad)]`; loads clips from `Assets/Resources/Audio/` and exposes `PlayButton/PlayJump/PlaySuccess/PlayFail` + looping music at 0.25 volume.
- `Assets/Resources/Audio/*` - (create) generated `SFX_Button`, `SFX_Jump`, `SFX_Success`, `SFX_Fail`, `BGM_Playground`.
- `Assets/Scripts/GameManager.cs` - (edit) difficulty-driven heights/lives/round count, round banner text, `RoundClearedRoutine`, Main Menu buttons on both end panels, `R` = retry, success/fail SFX.
- `Assets/Scripts/PlayerJump.cs` - (edit) jump SFX, jump blocked while `GameManager.InputEnabled == false`.
- `Assets/Scripts/UITheme.cs` - (edit) `StyleButton` also registers `AudioManager.PlayButton` on the styled `Button.onClick`.
- `Assets/Scripts/MainMenu.cs` - (edit) EASY/NORMAL/HARD pill row, `Enter` = start, how-to card rebuilt with the brief's 5 instructions.
- `Assets/Resources/Art/Holder_Kid.png` + runtime holders - (create) two mirrored holder SpriteRenderers parented to `Garter` so they rise with the band.

## Relevant Assets and Quirks
- **All UI is built at runtime** (`MainMenu.ApplyMenuStyle()`, `GameManager.ApplyGameStyle()`); `MainMenu.unity` / `Game.unity` hold no authored layout, so every new control is added in code through `UITheme` helpers.
- `UITheme.EnsureCanvasScale` sets `ScaleWithScreenSize`, ref `1080×1920`, `matchWidthOrHeight = 1`. Must not be changed; place new elements with centre anchors and pixel offsets.
- **Do not rename scene objects** — scripts resolve `LevelText`, `ScoreText`, `Heart1..3`, `GameOverPanel`, `WinPanel`, `WinText`, `GameOverText`, `RestartButton`, `PlayAgainButton`, `StartButton`, `HowToPlayButton`, `BackButton`, `JUMP`, `HowToPlayPanel` by name. Hidden panels must be found with `FindObjectsByType(FindObjectsInactive.Include, …)`; `GameObject.Find` skips them.
- `Garter` currently holds `SpriteRenderer` + trigger `BoxCollider2D` + `GarterDetector`; `SetLevelHeight()` writes `garter.position.y` from `level1Height/2/3` (0.5 / 0.75 / 1.0). Holders must be children of `Garter` to follow that.
- Success is only reported by `GarterDetector.OnTriggerExit2D` (entered upward from below, exits above) → `GameManager.LevelCleared()`. Failure is `DeathZone` → `LoseLife()`. Neither plays feedback today; `LevelCleared` respawns instantly.
- `PlayerJump.Jump()` is gated by `isGrounded`, set only by colliders tagged `Ground`; `Jump` is called by the `JUMP` button and Space. `PlayerMovement` adds Left/Right arrows (kept by an earlier decision).
- Orientation is `defaultScreenOrientation: 0` (Portrait) but all four autorotate flags are `1` in `ProjectSettings.asset`; it must be locked through `PlayerSettings` in `execute_script`, not by editing the YAML.
- Brief's suggested script names (`PlayerJumpController`, `GarterController`, `UIManager`) are deliberately not applied — existing names are referenced throughout; `PlayerProfileManager` is optional and out of scope.
- Menu layout in use: PLAY 720×200 at bottom y=480, HOW TO PLAY 600×160 at y=300, hero anchored (0.5, 0.42). Free band for the difficulty row is y≈140.

## Steps
- [x] 1. Generate `SFX_Button`, `SFX_Jump`, `SFX_Success`, `SFX_Fail` (0.5–1.5 s) and `BGM_Playground` (45 s loop) with `generate_audio_clip` / `generate_music_clip` into `Assets/Resources/Audio/` [depends: none]
- [x] 2. Create `DifficultySettings.cs` + `GameSession.cs`, then `execute_script` the three assets: Easy (start 0.45, step 0.10, 4 rounds, 5 lives), Normal (0.65, 0.13, 5, 3), Hard (0.85, 0.16, 6, 2) [depends: none]
- [x] 3. Create `AudioManager.cs` with clip loading + `PlayButton/PlayJump/PlaySuccess/PlayFail`/music, logging `[AudioManager] …`, and add the click hook to `UITheme.StyleButton` [depends: 1]
- [x] 4. Edit `GameManager.cs`: read `GameSession.Selected` in `Start`, replace `level1..3Height` in `SetLevelHeight()` with `startHeight + (currentLevel-1)*heightStep`, cap at `maxHeight`, drive `lives`/round total from the settings, retitle the banner `ROUND n / total` + difficulty label, add `RoundClearedRoutine()` (raise garter + `PlaySuccess` + cream "NICE JUMP!" badge for ~0.9 s with `InputEnabled = false`, then respawn), add a `MenuButton` to both end panels wired to `LoadScene("MainMenu")`, `R` = retry, `PlayFail` on life loss, and `Debug.Log` for each transition [depends: 2,3]
  - Note: play-mode testing exposed a bug beyond the planned scope. `GarterDetector` compared the player's transform Y with the band Y, and `jumpForce = 5` only reached +1.28 units while the band sits 0.45–0.85 above a collider resting at −1.48, so no round was ever clearable. The detector now compares the player collider's bottom (feet) with the band collider's top, and a drop back through the band costs a life. Jump forces are 10.5 / 11.4 / 12.0 with `gravityScale 2` (apex 2.81 / 3.31 / 3.67 against 2.43 / 2.85 / 3.18 needed). Lives clamped to the 3-heart HUD (Easy 3); Hard step 0.13 with max 1.50 to keep the apex on screen.
- [x] 5. Edit `PlayerJump.cs` (jump SFX, early-return when `GameManager.InputEnabled` is false) and `MainMenu.cs` (three pill buttons at y=140 storing `GameSession.Selected` and highlighting the pick, `Enter` → `StartGame`, how-to card rebuilt as the brief's 5 numbered instructions) [depends: 2,3]
- [x] 6. Generate `Holder_Kid` art, add two mirrored `SpriteRenderer` holders as children of `Garter` at its ends via `execute_script`, sorted behind the band [depends: none]
  - Note: parenting under `Garter` would have squashed the art by the band's 0.4 Y scale, so the holders sit under a new `Holders` root at x = ±2.35, feet on the ground line, `sortingOrder -1` behind the band.
- [x] 7. Lock orientation with `execute_script` (`PlayerSettings.defaultInterfaceOrientation = Portrait`, autorotate landscape off), run `check_compile_errors`, and confirm the console shows no new exceptions [depends: 4,5,6]

## Verify
- Compile clean; Play `MainMenu`: three difficulty pills render, the picked one is highlighted orange, `Enter` starts the Game scene, the how-to card lists 5 steps.
- In `Game` with Hard selected: banner reads `ROUND 1 / 6` + `HARD`, three hearts hidden to two, garter starts at 0.85. Space/`JUMP` plays the jump sound; clearing the band shows "NICE JUMP!", plays the success chime, then round 2 spawns with a taller garter.
- Lose all lives: TRY AGAIN panel with RETRY **and** MAIN MENU; RETRY reloads the round, MAIN MENU returns to the menu. Clearing the final round: win panel with score + PLAY AGAIN + MAIN MENU. `R` retries from either panel.
- Music keeps playing across the Main Menu → Game transition; no duplicate `AudioManager` objects after several scene loads.
