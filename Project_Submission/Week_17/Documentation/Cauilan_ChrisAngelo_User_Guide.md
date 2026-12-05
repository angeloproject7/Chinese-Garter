# Chinese Garter – User Guide (version 1.0.0)
<!-- ALSO: Week_18/PA2/Cauilan_ChrisAngelo_PA2_User_Guide.pdf -->

## 1. Device requirements

- An Android phone or tablet with Android 7.1 or newer and a 64-bit ARM processor (most phones from 2017 onward).
- Free storage: the APK file is 51.5 MB. The installed size has not been measured; keep a few hundred MB free.
- No internet connection or account is needed.

## 2. Installation

1. Copy `ChineseGarter_v1.0.0_Android.apk` (from the submission folder `Build/Asset/`) to the phone.
2. Open it with the Files app. If Android asks, allow **Install unknown apps** for that app.
3. Tap **Install**. The app appears as **Chinese Garter** with the jumping-boy icon.

With a computer and USB debugging: `adb install -r ChineseGarter_v1.0.0_Android.apk`.

## 3. Launching

Tap **Chinese Garter**. The game always runs **sideways (landscape)**; both landscape directions work.

## 4. Objective

Two friends hold a stretched garter. **Jump over it at all five levels.** It rises after every level you clear, and you
have **three hearts**.

![Main menu](../Evidence/W17_E01_final_main_menu.jpg)

*Main menu: PLAY starts the game, HOW TO PLAY explains it, the name chip (top right) opens your player card, and the gear opens Settings.*

## 5. Landscape controls

![Game controls](../Evidence/W17_E02_final_gameplay_level1.jpg)

*Game screen: score and hearts (top left), LEVEL n OF 5 (top centre), pause (top right), joystick (bottom left), JUMP! and the move buttons (bottom right).*

| Control | What it does |
|---|---|
| **Joystick** (bottom left) | Drag left or right to walk; keep holding to run. Let go to stop. |
| **JUMP!** | Normal jump. |
| **SCISSOR** | Scissor-kick jump, a little higher. Available from level 1. |
| **CARTWHEEL** | A cartwheel over the band. Unlocks at level 3. Run in first (the RUN-UP meter fills), or it comes out low. |
| **SIRKO** | A tucked somersault, the highest move. Unlocks at level 5. Needs a full run-up. |
| Grey buttons marked **LOCKED** | Not available yet at this height. |

**Buwelo (running start):** walk away from the middle, then run back toward the band and jump. The RUN-UP meter at the bottom
shows how much extra height you have built.

## 6. Five-level progression

Level 1 → 5, shown as **LEVEL n OF 5** with dots under it. After a clear, tap **CONTINUE**. The holders raise the band, and
you can't move while it rises. The holders also bounce the band. **Jump when it is at its lowest.**

## 7. Successful and failed jumps

- **Clear:** +100 points, "NICE JUMP!", and the holders celebrate.
- **Hit:** the band twangs, "OUCH!", you lose a heart and try the same level again.
- Jumping beside the band (not between the two friends) does not count either way.
- After level 5: **YOU WIN!** At 0 hearts: **TRY AGAIN!**

## 8. Retry

- On TRY AGAIN!, tap **RETRY** to start again from level 1, or **MAIN MENU**.
- On YOU WIN!, tap **PLAY AGAIN**.
- During a game, use **Pause → RESTART**.

## 9. Settings and your player card

- **Settings** (gear): music and sound volume (– / +), **CREDITS**, and the game version.
- **Pause** (button top right, or the phone's back button): RESUME, RESTART, volumes, MAIN MENU. The game also pauses by itself when you leave the app.
- **Player card** (name chip): type a nickname (letters, numbers, spaces, `- _ .`, up to 16) and tap SAVE NAME. It shows your best score and games. **RESET PROFILE** (tap twice) deletes it. Everything is saved only on this phone.

## 10. Known limitations

- Version 1.0.0 has been tested in the Unity editor. On an Android emulator it installed and opened sideways but did not reach the menu. Please report how it runs on your phone.
- Test build (debug-signed); it is not from the Play Store.
- Android lists internet and billing permissions because of unused Unity packages; the game uses neither.
- No screen-reader support, no slow-motion or reduce-motion option.
