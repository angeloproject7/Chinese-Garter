# PT6 – Cross-Platform Gameplay and Usability / Accessibility Evaluation

| | |
|---|---|
| Student | Chris Angelo T. Cauilan (student number: _to be added_) |
| Course / instructor | MOBILE DEV 002 / Jayson S. Nacorda, MIT |
| Game / theme | Chinese Garter / Philippine Games and Sports |
| Week / assessment | Week 14 / PT6 (module deadline: Friday, 6 November 2026) |
| Build | 1.0.0 (versionCode 1), commit `16dd60c`, tag `v1.0.0-rc1` |
| Status | **Protocol, forms and the developer accessibility audit are complete. Playtests with real testers have NOT been run yet.** Sections 9–13 contain no tester data; they must be filled in from real, consented sessions. |

## 1. Platform and Build Configuration

| Item | Value (verified 2026-12-05) |
|---|---|
| Engine | Unity 6000.3.23f1, URP 2D, uGUI + TextMesh Pro |
| Target | Android, IL2CPP, ARM64 (`arm64-v8a`), min SDK 25 (Android 7.1), target SDK 36 |
| Orientation | Landscape only (Landscape Left / Right; manifest `screenOrientation=11` sensorLandscape), enforced by `OrientationLock` |
| UI scaling | Canvas reference 1920×1080, CanvasScaler *Expand*; HUD inside `SafeAreaFitter` |
| Package | `com.angelocauilan.chinesegarter`, label "Chinese Garter", APK `Build/Asset/ChineseGarter_v1.0.0_Android.apk` (51,509,787 bytes, SHA-256 `9d3ab362…d4ed64d`) |
| Signing | Unity default debug key (no custom keystore) |

## 2. Playtesting Protocol (about 15 minutes per tester)

| Step | Time | Facilitator action |
|---|---|---|
| 1 | 2 min | Read the briefing and consent statement aloud; obtain consent (a parent/guardian also signs for testers under 18). Assign a code (P1, P2, P3 …). No names in notes. |
| 2 | 1 min | Hand over the phone with the game installed and closed. Say only: "Please think aloud. I can't help you while you play." |
| 3 | 10 min | Give tasks T1–T5 one at a time (section 5). Observe silently; fill in the observation sheet. Do not coach. |
| 4 | 2 min | Closing questions (section 6) and ratings. |

Same phone, same build (check the version on the Settings card: "version 1.0.0") and the same task order for every tester.
Optional screen recording only with explicit consent.

## 3. Participant Briefing

> "Thank you for helping. This is a student mobile game called *Chinese Garter*, based on the playground game. We are testing
> the **game**, not you. There are no wrong answers. Please say aloud what you are thinking. I will not help you during the
> tasks, but you may stop at any time. It takes about 15 minutes."

## 4. Consent Statement

```
CHINESE GARTER - PLAYTEST CONSENT
Project: Chinese Garter (student project, MOBILE DEV 002)      Build: 1.0.0
What happens: you play a mobile game for about 10 minutes and answer a few questions.
Notes record what you do and say. Your name is NOT written in the notes (you are "P__").
[ ] I agree to the screen being recorded (optional; no face or voice).
Participation is voluntary. You may stop at any time without giving a reason.
Notes are used only for this class project and deleted after grading.

Participant code: P__     Age group: [ ] under 13  [ ] 13-17  [ ] 18+
Played Chinese garter in real life before?  [ ] yes  [ ] no
Signature: ______________   Parent/guardian (if under 18): ______________   Date: ________
```

## 5. Tester Task Script

| Task | Instruction read to the tester | Covers | Success criterion |
|---|---|---|---|
| T1 | "Open the game and find out how to play." | Onboarding | Opens HOW TO PLAY or starts and understands the goal without help |
| T2 | "Start a game and clear the first two levels." | Core gameplay | Reaches LEVEL 3 OF 5 |
| T3 | "Pause the game and turn the music down, then continue." | Pause / settings | Music volume lowered, game resumed |
| T4 | "Keep playing until you lose a heart, then continue playing." / if the game ends: "Start again." | Recovery after failure | Continues after a hit, or uses RETRY |
| T5 | "Show me your best score and change your player name." | Progress review | PLAYER card opened, name saved |

## 6. Observation Sheet (one per participant)

```
Participant: P__   Device: __________   Build: 1.0.0   Date: ________   Facilitator: ________

Task | Completed (Y / with help / N) | Time (s) | Errors (count + what) | Hesitation (> 5 s, where) | Asked for help (what)
T1   |                               |          |                       |                           |
T2   |                               |          |                       |                           |
T3   |                               |          |                       |                           |
T4   |                               |          |                       |                           |
T5   |                               |          |                       |                           |

Highest level reached: __   Hearts lost: __   Used the run-up (meter shown)? Y/N   Used SCISSOR/CARTWHEEL/SIRKO? which: ____
Direct quotes (exact words):

Closing questions
1. What is the goal of the game?            2. What was hardest or confusing?
3. Did anything feel unfair?                4. Was any text hard to read or button hard to press?
5. Rating 1-5:  fun __   clarity __   control comfort __
```

## 7. Testing Metrics

| Metric | Definition | Target |
|---|---|---|
| Task completion rate | Tasks completed without help / tasks attempted | ≥ 80 % for T1–T3 |
| Time on task | Seconds from instruction to success (T2: to LEVEL 3) | Recorded, no target |
| Error count | Wrong control, missed button, unintended action | Trend after fixes |
| Help requests | Number of times the tester asked how to do something | 0 for T1 and T3 |
| Hesitation | Pauses > 5 s with visible uncertainty | Locations recorded |
| Ratings | Fun / clarity / control comfort (1–5) | Median ≥ 4 |

## 8. Accessibility Checklist (developer self-audit, 2026-12-05, landscape build)

Method: inspection of the running game (Play-mode renders below) and of the code. This is **not** a test with disabled users.

| # | Area | Check | Result | Evidence / note |
|---|---|---|---|---|
| A1 | Touch targets | ≥ 48 dp | Pass | At 1920×1080 reference: JUMP 260×236, skill buttons 220×104, joystick zone 440×300, pause 130×130 (W14 E05) |
| A2 | Colour | Information not by colour alone | Pass | Locked moves show the word "LOCKED"; the armed move is tinted *and* named; hearts are counted icons (E10) |
| A3 | Contrast | Text readable on its background | Pass (visual) | Dark text on cream cards, cream text with dark outline on brown. Not measured with a contrast tool. |
| A4 | Text size | Readable on a 6" phone | **Partly** | Most labels 34–96 px at reference size. The Credits body auto-sizes down to 16 px and is very small at 1920×1080 (W13 E06). Skill-button hints ("+ A LITTLE") are small. |
| A5 | Icons | Understandable | Pass | Pause and gear icons are standard; the joystick has the label "MOVE" and arrows |
| A6 | Alternative feedback | Playable without sound | Pass | Every event has a visual cue: OUCH badge, band twang, cards, toasts |
| A7 | Audio / volume | Separate controls | Pass | Music and SFX steppers 0–100 % in Settings and Pause, saved on the device (E11, E12) |
| A8 | Pause | At any time / on app switch | Pass | Pause button, Android back, `OnApplicationPause` (W15 log: background → paused, timeScale 0) |
| A9 | Mobile input | One-thumb-per-side, no gestures required | Pass | Joystick left, buttons right; keyboard in the editor only. Left-handed swap not available. |
| A10 | Game pace | Timing pressure | Partly | The sway needs timing (period 2.0 s); no assist or slow mode in 1.0.0 |
| A11 | Motion | Large motion effects | Partly | Cartwheel/sirko spin the hero; confetti on win; no reduce-motion option |
| A12 | Screen sizes | Controls never cover hero/band/holders | Pass | 16:9, 20:9 and 4:3 renders (E05–E08) |
| A13 | Screen reader | TalkBack | Not supported | Unity uGUI without an accessibility plugin |

![Game HUD 1920x1080](../Evidence/W14_E05_game_hud_1920x1080.jpg)

*E05 – Landscape HUD at 1920×1080: score + hearts top-left, LEVEL chip + pips top-centre, pause top-right, joystick bottom-left, JUMP + move column bottom-right. Examined: that controls do not cover the hero, band or holders. Result: clear. Why it matters: occluded play area was the main landscape risk.*

![Game HUD 20:9](../Evidence/W14_E06_game_hud_2400x1080_20by9.jpg)

*E06 – Same screen on a 20:9 phone ratio (2400×1080): the controls move out to the corners; the playfield stays centred.*

![Game HUD 4:3](../Evidence/W14_E07_game_hud_1600x1200_4by3.jpg)

*E07 – 4:3 tablet ratio (1600×1200): the canvas becomes taller; nothing is clipped.*

## 9. Usability Findings Matrix – **PENDING (real playtests not yet run)**

| # | Finding (observed behaviour) | Participants (of n) | Task | Severity | Evidence (sheet / clip) |
|---|---|---|---|---|---|
| F1 | | | | | |
| F2 | | | | | |
| F3 | | | | | |

Developer observations from the self-audit (section 8) are **not** participant findings. They are candidates to check in the
sessions: A4 small Credits text, A10 no timing assist, A11 no reduce-motion.

## 10. Severity and Frequency Analysis – PENDING

Severity scale: 3 = blocks a task, 2 = causes errors or help requests, 1 = cosmetic or annoyance.
Priority = severity × number of participants affected. Fill this in from section 9.

## 11. Improvement Implementation Log

**Playtest-based improvements (required: at least three): PENDING.** These must come from observations in section 9.

**Developer-identified UI corrections already made** (found by the developer's screenshot review during the landscape
redesign, **not** by playtesters; listed for transparency, not as PT6 findings):

| # | Problem | Supporting observation | Severity | Change made | Commit | Retest |
|---|---|---|---|---|---|---|
| D1 | Portrait layout: controls and cards were designed for a tall screen | Release requirement changed to landscape | 3 | Landscape-only game; all screens rebuilt for 1920×1080 (Expand); joystick bottom-left, JUMP and moves bottom-right | `16dd60c` | Renders at 16:9, 20:9, 4:3, 16:10, 1280×720 (E01–E08) |
| D2 | Two arrow buttons for movement used a lot of space | Developer review | 2 | Single drag joystick (`VirtualJoystick`, dead zone 22 %) | `16dd60c` | W15 log: drag right → x 1.45, drag left → −1.45, release → stops |
| D3 | Locked move buttons looked like enabled ones (pale, unclear) | Screenshot review | 2 | Locked = grey + "LOCKED" and not tappable; armed move tinted yellow | `16dd60c` | E10 (level 3: SCISSOR / CARTWHEEL hints, SIRKO LOCKED) |
| D4 | "JUMP" and "PLAY AGAIN" labels overflowed their buttons; profile chip overlapped the logo | Screenshot review | 1 | Font sizes fixed, chip moved top-right | `16dd60c` | E01, W15 E07 |

## 12. Before-and-After Evidence

| Before (portrait build, 2026-12-04) | After (landscape build 1.0.0, 2026-12-05) |
|---|---|
| `../Evidence/W14_B01_BEFORE_portrait_menu_2026-12-04.jpg` | `../Evidence/W14_E01_menu_1920x1080.jpg` |
| `../Evidence/W14_B02_BEFORE_portrait_game_2026-12-04.jpg` | `../Evidence/W14_E05_game_hud_1920x1080.jpg` |
| `../Evidence/W14_B03_BEFORE_portrait_profile_ui_2026-12-04.png` | `../../Week_13/Evidence/W13_E04_profile_name_saved.jpg` |

![Before: portrait game](../Evidence/W14_B02_BEFORE_portrait_game_2026-12-04.jpg)

*B02 – BEFORE (2026-12-04, portrait 540×960 render): arrow buttons and the move list at the bottom.*

![After: landscape menu](../Evidence/W14_E01_menu_1920x1080.jpg)

*E01 – AFTER (2026-12-05, 1920×1080): landscape title screen with the hero scene on the right and actions on the left.*

## 13. Retest Results – PENDING

After the playtest-based changes, repeat the affected tasks with the same protocol (ideally with new participants) and record
completion, errors and time before vs after here.

## 14. Cross-Platform Test Report

| Platform / configuration | What was tested | Result | Evidence |
|---|---|---|---|
| Windows 11 laptop, Unity 6000.3.23f1 editor, Play mode (i5-1334U, 7.9 GB RAM, Intel UHD) | Full gameplay loop (5 levels, win, game over, retry), controls, profile, pause, background pause | PASS | W15 logs part 1 and 2, W14/W15 screenshots |
| Editor renders at 1920×1080, 1280×720, 2400×1080, 1600×1200 | Layout of menu, How to Play, HUD | PASS: no clipping, controls clear of the play area | E01–E08 |
| Android emulator: Pixel 6 AVD, Android 14 (API 34), x86_64 with ARM translation, 1080×2400 | Install, launcher name/icon, launch orientation | Install PASS; icon and label PASS; opens in landscape PASS; **main menu not reached**: the emulator stopped responding ("System UI isn't responding") and later went offline | `../../Week_17/Evidence/W17_E07…`, `W17_E08…` |
| Physical Android phone | Everything | **NOT TESTED**: required before the final demonstration | – |

**Conclusion:** cross-platform operation is verified in the editor across screen ratios. On Android, installation and launch
are verified, but gameplay is not. A physical-device session is still required, and the playtests should use that phone.

*AI assistance:* protocol, forms and audit text drafted with Claude Code from the project; reviewed by the student.
