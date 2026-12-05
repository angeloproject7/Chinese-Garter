# PT6 – Playtesting Protocol, Accessibility Audit and Improvements

**Week:** 14 · **Assessment:** PT6
**Student:** _[Lastname, Firstname]_

> **Status: the protocol and forms are ready; real playtests are PENDING.**
> No testers, sessions, quotes or results have been written in for you. Sections 5–6 must be
> filled in from sessions you actually run, with at least 3 real testers who gave consent.

## 1. Goals

1. Can new players understand how to play from the How-to card alone?
2. Is the difficulty fair: are the first rounds clearable, and does the band height feel readable?
3. Do players discover and understand the BUWELO run-up and the moves (SCISSOR, CARTWHEEL, SIRKO)?
4. Are the controls comfortable on a phone (button size, thumb reach)?
5. Accessibility: readability, contrast, audio dependence, motion.

## 2. Protocol (about 15 minutes per tester)

| Step | Time | What the facilitator does |
|---|---|---|
| 1 | 2 min | Read the consent form aloud; tester signs (or a parent/guardian signs for under-18s). Note device and tester code (T1, T2, …); no real names in the notes. |
| 2 | 1 min | Hand over the phone with the APK installed and the main menu open. Say only: "Please think aloud. I can't help you while you play." |
| 3 | 5 min | Free play on **Normal**. Observe silently and fill in the observation sheet. |
| 4 | 3 min | Task: "Reach round 3 using a running start." Note whether they find the run-up and how many attempts it takes. |
| 5 | 2 min | Task: "Change your name and find the credits." |
| 6 | 2 min | Short interview (questions on the observation sheet) and a 1–5 rating. |

Use the same device and build for every tester. Record the build/version shown on the Settings card. Optional screen recording needs explicit consent (tick box on the form).

## 3. Consent form (template)

```
CHINESE GARTER – PLAYTEST CONSENT FORM
Project: Chinese Garter (student game project, MAD2)    Build/version: ________
Facilitator: ______________________   Date: __________

What happens: you will play a mobile game for about 10 minutes and answer a few questions.
We will take notes about how you play. We will NOT record your name in our notes (you will be
"Tester T__"). [ ] I agree to the screen being recorded (optional).
Your participation is voluntary. You can stop at any time without giving a reason.
Notes are used only for this class project and are kept by the student.

Tester code: T__    Age group: [ ] under 13  [ ] 13-17  [ ] 18+
Signature (tester): ______________   Parent/guardian (if under 18): ______________
```

## 4. Observation sheet (template, one per tester)

```
Tester: T__   Device: ____________   Build: ________   Date: ________   Difficulty: Normal

Time  | What the tester did / said            | Problem? (Y/N) | Severity (1 low - 3 high)
------|---------------------------------------|----------------|--------------------------
      |                                       |                |

Task results
- Understood how to play without help?            [ ] yes [ ] partly [ ] no
- Found the BUWELO run-up (meter appeared)?       [ ] yes [ ] no   attempts: __
- Used a move (scissor/cartwheel/sirko)?          [ ] yes [ ] no   which: ______
- Highest round reached: __     Lives lost: __
- Changed name / found credits?                   [ ] yes [ ] no

Interview
1. What was the goal of the game?
2. What was hardest? What was confusing?
3. Did anything feel unfair?
4. Was any text hard to read or any button hard to press?
5. Rating 1-5 (fun): __   (clarity): __
```

## 5. Findings: PENDING (fill in from real sessions)

| # | Finding (observed in T__) | How many testers | Severity | Evidence (sheet / clip) |
|---|---|---|---|---|
| | | | | |

## 6. Improvements based on findings: PENDING (at least 3)

| # | Finding it addresses | Change made | File / commit | Retest result |
|---|---|---|---|---|
| 1 | | | | |
| 2 | | | | |
| 3 | | | | |

*Note:* the defects already fixed during development (DEF-01…DEF-05 in the AS3 defect log) came from the developer's own testing, **not** from playtesters. Do not present them as PT6 playtest findings.

---

## 7. Accessibility audit (developer self-audit, 2026-12-05)

Method: a review of the implemented UI and code against common mobile game accessibility guidelines. This is a self-audit, **not** a test with disabled users.

| # | Check | Result | Evidence / note |
|---|---|---|---|
| A1 | Touch targets ≥ 48 dp | Pass | Landscape layout, 1920×1080 reference with CanvasScaler Expand. JUMP is 260×236, the skill buttons 220×104, the joystick touch zone 440×300, steppers 120 px. |
| A2 | Information not conveyed by colour alone | Pass | Selected difficulty uses "> NORMAL <" plus size; volume shows "OFF" text; move buttons are highlighted and scaled. |
| A3 | Text contrast | Pass (visual check) | Dark-brown text on cream panels; cream text with dark outline on brown/red. Not measured with a contrast tool. |
| A4 | Readable text size | Partly | Most labels are 34–96 px at reference size. The Credits text auto-sizes down to 18 px, which may be small on 5" phones. |
| A5 | Game playable without sound | Pass | Every event has a visual cue: OUCH badge, band twang, result cards, toasts. |
| A6 | Volume control / mute | Pass | Music and SFX sliders (0–100 %), saved on the device. |
| A7 | Pause at any time / on app switch | Pass | Pause button, Android back button, and pause when the app goes to the background. |
| A8 | Timing pressure | Partly | The band sway requires timing. Easy has the slowest sway (2.4 s). There is no option to turn the sway off. |
| A9 | Motion | Partly | Cartwheel and sirko spin the character, and there is a screen confetti effect. No reduce-motion option. |
| A10 | Safe area / notches | Pass | HUD and menu controls live inside `SafeAreaFitter`. |
| A11 | Screen reader support | Not supported | Unity uGUI has no TalkBack integration in this project. |
| A12 | Left/right-handed play | Pass | Move arrows on both sides, JUMP in the centre. |

Candidate accessibility improvements (only after playtest evidence or instructor approval, because of the feature freeze): reduce-motion toggle, "steady garter" assist on Easy, larger Credits text.

## 8. Cross-platform evidence

| Platform | Status | Evidence |
|---|---|---|
| Windows Unity Editor 6000.3.23f1 (Play mode, portrait 9:16 and tall 9:20 renders) | Done | Screenshots in `Week_13/PT5/evidence`, `Week_15/AS3/evidence`; Play-mode test logs |
| Android APK build | See the AS3 / PT7 build record (`Builds/Android/build_result.txt`) | |
| Android device or emulator install and run | See the PT7 release record | Install verification is reported there only if it was actually performed |
| Second Android device (different screen ratio) | PENDING | Needs a physical device |
