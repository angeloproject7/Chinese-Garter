# PT7 – Final Game Refinement and Release Candidate

| | |
|---|---|
| Student | Chris Angelo T. Cauilan (student number: _to be added_) |
| Course / instructor | MOBILE DEV 002 / Jayson S. Nacorda, MIT |
| Week / assessment | Week 17 / PT7 (module deadline: Friday, 27 November 2026) |
| Release candidate | **1.0.0 (versionCode 1)**, tag `v1.0.0-rc1` → commit `a346cb3`; APK built from `16dd60c` on 2026-12-05 11:53 |
| Package contents | This report; `../Documentation/` (technical documentation, user guide); `../Release_Candidate/` (APK, checksum, build record); `../Evidence/` |

## 1. Feature-Freeze Checklist

| Feature | Frozen state | Verified |
|---|---|---|
| Main menu (PLAY, HOW TO PLAY, settings, player card); no difficulty picker | Yes | Editor (FT-01 … 03) |
| Five-level game, 3 hearts, swaying garter, raise on CONTINUE | Yes | Editor (FT-06 … 08, 18) |
| Two holders with moods | Yes | Editor (PM-07) |
| Joystick, JUMP, SCISSOR / CARTWHEEL / SIRKO, BUWELO | Yes | Editor (FT-05, 09 … 11, PM-06) |
| Result cards, pause, settings, credits, local profile | Yes | Editor (FT-12 … 21) |
| Landscape-only Android build with name and icon | Yes | APK checks + emulator (DV-01 … 03) |
| Changes after the freeze | Only fixes (DEF-06 … 11), the APK path, documentation | git log |

## 2. Minimum Acceptable Game Requirements Checklist

| Requirement (module) | Status | Evidence |
|---|---|---|
| Title or start screen | Met | E01 main menu |
| Instructions or tutorial | Met | HOW TO PLAY card (W14 E04) |
| Complete core gameplay loop with an understandable goal | Met (editor) | Five levels → YOU WIN (W15 E07) |
| Mobile-compatible controls | Met | Joystick + buttons (W14 E05) |
| Immediate visual / audio feedback | Met (visual verified; music logged; SFX not checked by ear) | NICE JUMP, OUCH, twang, confetti |
| Win, loss, scoring, progression | Met | +100 per level, YOU WIN, TRY AGAIN |
| Pause or settings | Met | E05 settings, W15 E09 pause |
| Restart / retry / reset | Met | RETRY, PLAY AGAIN, RESTART, RESET PROFILE |
| Credits and acknowledgements | Met, **one open item:** audio source | E04 credits |
| Working player-data component | Met | PT5 (30/30 tests, Play-mode checks) |
| Error handling | Met | PT5 section 5, AS3 NT-04 … 08 |
| Stable installable mobile build | **Partly:** installs and launches in landscape; gameplay on a phone not verified; emulator ANR (DEF-12) | Section 6 |

## 3. Final Integration Report

| Area (Weeks 13–16) | Integrated in 1.0.0 | Status |
|---|---|---|
| Player data / security (W13) | `PlayerProfile`, `ProfileUI`, `RecordRunInProfile`; no secrets | Done |
| Usability / accessibility (W14) | Landscape HUD, joystick, clearer locked buttons, safe area, pause on background | Developer changes done; playtest-based changes PENDING |
| Testing (W15) | 30 EditMode tests, Play-mode suite, DEF-01 … 11 fixed | Done (editor) |
| Optimization (W16) | Build-size analysis done; no optimization applied | PENDING |

Theme check (module step 1): the final mechanics still express the playground game. There are two holders, the band rises
per level, buwelo, the traditional moves, and "out" on touching the band. See SA5.

## 4. Release Candidate Record

| Field | Value |
|---|---|
| Version name / code | 1.0.0 / 1 |
| Build identifier | `16dd60c` (source) / tag `v1.0.0-rc1` (`a346cb3`) |
| APK | `Build/Asset/ChineseGarter_v1.0.0_Android.apk`; copy `../Release_Candidate/Cauilan_ChrisAngelo_PT7.apk` (identical) |
| Size / SHA-256 | 51,509,787 bytes / `9d3ab3622447940dcb3a1fcd280e3cda0219c92a5012dbec1986ce101d4ed64d` |
| Build result | Succeeded, 0 errors, 1 warning (Unity Services project not linked, informational), 6 min 25 s (`../Evidence/W17_build_result_2026-12-05.txt`) |

## 5. Version and Build Identification

The Settings card shows "version 1.0.0" (E05). Package details checked with `aapt2`: `com.angelocauilan.chinesegarter`,
label "Chinese Garter", versionName 1.0.0, versionCode 1, min SDK 25, target 36, native code arm64-v8a, launcher icon
`res/Qu.xml` (adaptive). `apksigner verify`: signed, certificate "CN=Android Debug" (`../Evidence/W17_apk_package_verification.txt`).

## 6. Clean Installation Test

| Step | Result | Evidence |
|---|---|---|
| Uninstall any previous version, `adb install` (Pixel 6 AVD, Android 14, x86_64) | **Success**, 2026-12-05 12:10 and again 20:11 from `Build/Asset/` (the uninstall step reported an internal error, so the second install replaced the package) | adb output |
| Launcher shows the name and icon | **Pass:** custom icon, label "Chinese Gar…" (truncated by the launcher) | E07 |
| Launch orientation | **Pass:** landscape (rotation 90, 2400×1080) | adb `dumpsys window` |
| Unity starts | **Pass:** log shows "Version '1.0.0' … il2cpp … arm64-v8a", "Product Name: Chinese Garter" | logcat |
| Reaches the main menu and plays | **Fail / blocked:** the emulator stopped responding ("System UI isn't responding", app ANR); in the second test it went offline | E08 |
| Physical phone, clean install, full loop | **NOT RUN**: required | – |

![App drawer](../Evidence/W17_E07_emulator_app_drawer_icon_label.jpg)

*E07 – Android 14 emulator app drawer after installation: the custom Chinese Garter icon and label (cropped to the row).*

## 7. Android Build Configuration

| Setting | Value |
|---|---|
| Product name / company | Chinese Garter / DefaultCompany |
| Application ID | `com.angelocauilan.chinesegarter` (unchanged) |
| Min / target API | 25 / automatic (36 in the manifest) |
| Scripting backend / ABI | IL2CPP / ARM64 |
| Orientation | Auto-rotation limited to Landscape Left / Right; `OrientationLock` at runtime |
| Scenes | MainMenu (0), Game (1); SampleScene disabled |
| Icons | Adaptive, round and legacy icons set by `BrandingBuilder` |
| Signing | Default debug keystore (no custom keystore; none created or stored) |
| Permissions (from packages) | INTERNET, BILLING, ACCESS_NETWORK_STATE (unused by the game) |

## 8. Repository Hygiene Review

| Item | Status |
|---|---|
| Local Git repository, branch `main`, baseline `ee30e99`; meaningful commits | Done |
| Remote repository URL | **None yet** (local only; nothing pushed). The module needs a repository link: create a private remote and push yourself when ready. |
| Secrets | None tracked (PT5 section 8); `.Aura/project.json` and the signature image ignored |
| Build outputs | Only `Build/Asset/ChineseGarter_v*_Android.apk`, `Builds/Android/ChineseGarter_v*_Android.apk` and their build records are tracked; Library / Temp / Logs ignored |
| Leftovers | `Assets/_Recovery/0.unity`, `Assets/_uicheck.png`, old `Builds/Assets/*.apk` (older builds): for the student to delete or keep (not in the APK) |
| Unused stubs | `SampleScene`, `GarterClearZone.cs`, `Player.controller` / `Player_*.anim`: documented, not in the build |

## 9. Technical Documentation

`../Documentation/Cauilan_ChrisAngelo_Technical_Documentation.pdf`: concept, architecture, scenes, scripts, flow, controls,
progression, holders, jumping, data, setup / build, testing, performance, limitations, credits.

## 10. User Guide

`../Documentation/Cauilan_ChrisAngelo_User_Guide.pdf`.

## 11. Installation Instructions

Copy the APK to an Android 7.1+ ARM64 phone, allow *Install unknown apps*, install, open "Chinese Garter". Or use
`adb install -r Build/Asset/ChineseGarter_v1.0.0_Android.apk`. The game runs in landscape.

## 12. Architecture Overview

See `../Evidence/W17_D_architecture_overview.png` and Technical Documentation section 2.

## 13. Important Scripts Documentation

Technical Documentation section 4 (one line per script); code comments in each script describe the rules.

## 14. Player Data and Service Documentation

Week 13 PT5 (`Cauilan_ChrisAngelo_PT5.pdf`) and SA5 sections 5–8.

## 15. Security and Privacy Documentation

Offline, no account, nickname plus statistics only, stored in the app's private storage, deletable (RESET PROFILE),
validated input, no secrets in the repository. See PT5 sections 6 and 8.

## 16. Testing Summary

EditMode 30/30; Play-mode FT 25, NT 10 of 11, BT 7 of 8 executed and passing. Failed: NT-10 (emulator). Blocked: Android
gameplay. See the Week 15 AS3 milestone.

## 17. Performance Summary

APK 51.5 MB. Native IL2CPP code and metadata are 47.7 %; unused SDKs add Java code and permissions. Device profiling and
optimizations are PENDING (SA6, Week 16 AS3).

## 18. Known Limitations

See Technical Documentation section 14 (eight items, led by the unverified Android gameplay and DEF-12).

## 19. Third-Party Credits and Licenses

Technical Documentation section 15 and the in-game CREDITS card (`Assets/Resources/Credits.txt`). **Open item:** the music and SFX source and licence.

## 20. AI Assistance Disclosure

`../../Shared/Cauilan_ChrisAngelo_AI_and_Third_Party_Disclosure.md`. In short: code, tools and documents were produced with Claude Code (Anthropic) as
directed by the student. Earlier Drive documents were drafted with ChatGPT (OpenAI). The art is AI-generated. All of this is disclosed in the CREDITS card.

## 21. Evidence Index

| Evidence | Week | Requirement | Description | Actual result | Related test / commit | Location |
|---|---|---|---|---|---|---|
| W17_E01_final_main_menu.jpg | 17 | Title screen | Final menu, landscape | Shown, no difficulty picker | FT-01/02, `16dd60c` | `../Evidence/` |
| W17_E02_final_gameplay_level1.jpg | 17 | Controls, HUD | Level 1 HUD | Controls clear of the play area | FT-05, `16dd60c` | `../Evidence/` |
| W17_E03_you_win_five_levels.jpg | 17 | Progression, win | YOU WIN after level 5 | Score 500 | FT-11, FT-18 | `../Evidence/` |
| W17_E04_credits_card.jpg | 17 | Credits | CREDITS card | Shown; audio "to be confirmed" | FT-21 | `../Evidence/` |
| W17_E05_settings_version_1.0.0.jpg | 17 | Version, settings | Settings card | "version 1.0.0" | FT-20 | `../Evidence/` |
| W17_E06_player_profile_card.jpg | 17 | Player data | PLAYER card after saving a name | "Name saved." | PT5-PM5 | `../Evidence/` |
| W17_E07_emulator_app_drawer_icon_label.jpg | 17 | Name, icon | Emulator app drawer | Icon + "Chinese Gar…" | DV-02 | `../Evidence/` |
| W17_E08_emulator_launch_not_responding.jpg | 17 | Stable build | Emulator after launch | "System UI isn't responding" | NT-10, DEF-12 | `../Evidence/` |
| W17_apk_package_verification.txt | 17 | Build configuration | aapt2 + apksigner + SHA-256 | As in sections 5, 7 | `a346cb3` | `../Evidence/` |
| W17_build_result_2026-12-05.txt | 17 | Build record | Unity build result | Succeeded, 0 errors | `16dd60c` | `../Evidence/` |
| W17_D_architecture_overview.png | 17 | Architecture | Diagram | – | – | `../Evidence/` |

## 22. Release Readiness Checklist

| Check (module) | Status |
|---|---|
| The release candidate installs from a clean state | Emulator: yes. Phone: **PENDING** |
| The full gameplay loop works | Editor: yes. Phone: **PENDING** |
| Documentation matches the submitted version | Yes (1.0.0, `16dd60c`, SHA-256 above) |
| The release tag and commit ID are recorded | Yes: `v1.0.0-rc1` → `a346cb3` (local tag) |
| Timed mock demonstration (module step 8) | **PENDING**: done by the student, use the PA2 demonstration checklist |

**Readiness verdict:** ready in the editor; **not yet demonstrated on Android**. One clean install and a full five-level
run on the demonstration phone are the remaining release gates.
