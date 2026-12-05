# CHINESE GARTER

A 2D landscape Android game based on the Filipino playground game *Chinese garter* (luksong garter).
Two kids hold a stretched red garter that rises every round, and you jump over it. Use a running start
(**buwelo**) and moves such as **SCISSOR**, **CARTWHEEL** and **SIRKO** when it gets high.

- **Engine:** Unity 6000.3.23f1 (URP 2D, uGUI + TextMesh Pro)
- **Platform:** Android 7.1+ (min SDK 25), landscape only (Landscape Left / Right)
- **App name / ID:** Chinese Garter / `com.angelocauilan.chinesegarter`
- **Version:** 1.0.0 (versionCode 1), built 2026-12-05
- **APK:** `Builds/Android/ChineseGarter_v1.0.0_Android.apk` (about 51.5 MB, IL2CPP, ARM64)

## Features

- One fixed game of five levels and 3 lives: the garter rises after every cleared level (no difficulty picker)
- A swaying garter held by two animated holders, raised after each cleared round
- Fair verdict: your feet must pass over the band while you are between the holders' fists
- BUWELO run-up meter, unlockable moves with their own animations and movement
- Local player profile (nickname, best score, highest round) with validation and reset
- Pause, volume settings, credits, safe-area aware UI designed for landscape (1920×1080 reference, works on 16:9, 20:9, 16:10 and 4:3)

## Controls

| Action | Phone | Keyboard (editor) |
|---|---|---|
| Move | joystick, bottom-left (drag left / right) | arrows / A, D |
| Jump | JUMP!, bottom-right | Space / W / Up |
| Moves | SCISSOR / CARTWHEEL / SIRKO buttons next to JUMP (greyed until unlocked) | 2–4 arm a move, then Space |
| Pause / back | pause button / back | Esc |
| Restart run | – | R |

## Build and run

1. Open the folder in **Unity 6000.3.23f1** and open `Assets/Scenes/MainMenu.unity`, then press Play.
2. *Tools > Chinese Garter > Build Android APK* builds `Builds/Android/ChineseGarter_v<version>_Android.apk`
   with the SDK/NDK/JDK bundled with the editor. The result is written to `Builds/Android/build_result.txt`.
3. Other tools: *Bake Scenes* (after changing a UI builder), *Rebuild Boy Animations*,
   *Build App Icon + Branding*, *Run EditMode Tests*.

## Installing the APK

1. Copy `Builds/Android/ChineseGarter_v1.0.0_Android.apk` to an Android phone (Android 7.1 or newer, 64-bit ARM).
2. Open it and allow "Install unknown apps" for the file manager when asked, then tap **Install**.
   Or, with USB debugging on: `adb install -r ChineseGarter_v1.0.0_Android.apk`.
3. Start **Chinese Garter** from the app drawer. The game always runs in landscape.

The APK is signed with Unity's debug key, so it is for testing, not for the Play Store.

## Known limitations

- Debug-signed build (no release keystore configured).
- The APK declares INTERNET, BILLING and ACCESS_NETWORK_STATE permissions. They come from the Unity
  In-App Purchasing and Analytics packages in the project. The game itself does not use the network or
  purchases, and no cloud project is linked.
- ARM64 only: x86 emulators have to translate the code, which is very slow. On the Pixel 6 emulator
  (Android 14) of the development laptop, the APK installed and opened in landscape with the right name
  and icon. The emulator then ran out of memory before the menu appeared, so gameplay on Android
  still has to be checked on a real phone. Gameplay was tested in the Unity editor.
- The audio source is still to be confirmed (see Credits).

## Project documents

- `CLAUDE.md`: developer guide (rules, architecture, design system)
- `Project_Submission/`: MAD2 Week 13–18 deliverables, the evidence and the AI / third-party disclosure

## Credits

See the in-game CREDITS card (`Assets/Resources/Credits.txt`) and
`Project_Submission/AI_AND_THIRD_PARTY_DISCLOSURE.md`. The art is AI-generated and edited for the game.
The code was written with AI assistance (disclosed). The audio source is still to be confirmed.
