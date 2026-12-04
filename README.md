# CHINESE GARTER

A 2D portrait Android game based on the Filipino playground game *Chinese garter* (luksong garter).
Two kids hold a stretched red garter that rises every round, and you jump over it. Use a running start
(**buwelo**) and moves such as **SCISSOR**, **CARTWHEEL** and **SIRKO** when it gets high.

- **Engine:** Unity 6000.3.23f1 (URP 2D, uGUI + TextMesh Pro)
- **Platform:** Android 7.1+ (min SDK 25), portrait
- **App name / ID:** Chinese Garter / `com.angelocauilan.chinesegarter`
- **Version:** 1.0.0 → APK `Builds/Assets/ChineseGarter_v1.0.0_Android.apk`

## Features

- Three difficulties (Easy 4 rounds / 3 lives, Normal 5 / 3, Hard 6 / 2)
- A swaying garter held by two animated holders, raised after each cleared round
- Fair verdict: your feet must pass over the band while you are between the holders' fists
- BUWELO run-up meter, unlockable moves with their own animations and movement
- Local player profile (nickname, best score, highest round) with validation and reset
- Pause, volume settings, credits, safe-area aware UI

## Controls

| Action | Phone | Keyboard (editor) |
|---|---|---|
| Move | < and > buttons | arrows / A, D |
| Jump | JUMP! | Space / W / Up |
| Choose a move | MOVE list (right side) | 1–4 |
| Pause / back | pause button / back | Esc |
| Restart run | – | R |

## Build and run

1. Open the folder in **Unity 6000.3.23f1** and open `Assets/Scenes/MainMenu.unity`, then press Play.
2. *Tools > Chinese Garter > Build Android APK* builds `Builds/Assets/ChineseGarter_v<version>_Android.apk`
   with the SDK/NDK/JDK bundled with the editor. The result is written to `Builds/Android/build_result.txt`.
3. Other tools: *Bake Scenes* (after changing a UI builder), *Rebuild Boy Animations*,
   *Build App Icon + Branding*, *Run EditMode Tests*.

## Project documents

- `CLAUDE.md`: developer guide (rules, architecture, design system)
- `Project_Submission/`: MAD2 Week 13–18 deliverables, the evidence and the AI / third-party disclosure

## Credits

See the in-game CREDITS card (`Assets/Resources/Credits.txt`) and
`Project_Submission/AI_AND_THIRD_PARTY_DISCLOSURE.md`. The art is AI-generated and edited for the game.
The code was written with AI assistance (disclosed). The audio source is still to be confirmed.
