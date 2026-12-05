# PT7 – Feature Freeze, Release Candidate and Documentation

**Week:** 17 · **Assessment:** PT7 · **Student:** _[Lastname, Firstname]_

## 1. Feature freeze

**Frozen features** (from now on only bug fixes, documentation and playtest-driven polish):
main menu (one five-level game; the difficulty picker was removed for 1.0.0), How to Play, Settings (volumes, credits, version), local player profile; gameplay with swaying garter, two holders (moods), round raise on CONTINUE, BUWELO run-up, moves NORMAL/SCISSOR/CARTWHEEL/SIRKO, lives/score, result cards, pause; Android build with the Chinese Garter name and icon.

**Classification of the late gameplay additions** (as required):

| Feature | Classification | Evidence |
|---|---|---|
| Cheering / celebrating / concerned / raising holders | Implemented and verified in the editor (fists stay on the band in every mood) | AS3 PM-07 |
| BUWELO running start | Implemented and verified in the editor (DEF-01 found and fixed) | AS3 PM-06 |
| SCISSOR / CARTWHEEL / SIRKO | Implemented and verified in the editor. CARTWHEEL/SIRKO have their own movement, not the jump impulse. **Art limitation:** no per-limb frames exist, so the moves use the existing full-body poses (star, tuck, standing) with whole-body rotation. | AS3 PM-01…05, frame strips |
| All of the above on a real phone | **Pending** (needs a device test session) | – |

## 2. Minimum requirements checklist

| Requirement | Status | Where |
|---|---|---|
| Playable core loop from the menu to win / game over | Done (editor) | AS3 |
| Clear win and lose states, retry, back to the menu | Done | Result cards |
| Instructions in the game | Done | How to Play card |
| Settings saved on the device | Done | Settings card (volumes) |
| Player data with validation and error handling | Done | PT5 |
| Error handling (missing resources, corrupted save, invalid input) | Done | PT5 table; `UITheme.LoadSprite` / `AudioManager` / `PlayerArtState` fallbacks log warnings instead of crashing |
| Credits / acknowledgements in the app | Done, **with one open item:** the audio source must be filled in | Settings > CREDITS (`Assets/Resources/Credits.txt`) |
| App name "Chinese Garter", custom icon, recognisable APK file name | Done in settings and build script; see section 4 for build and install status | `BrandingBuilder`, `AndroidBuild` |
| Stable APK | See section 4 | `Builds/Android/build_result.txt` |
| Version / build ID visible | Done: Settings card shows "version 1.0.0" | `PlayerSettings.bundleVersion` |

## 3. Release candidate identification

| Field | Value |
|---|---|
| Version name | 1.0.0 |
| Version code | 1 |
| Application ID | `com.angelocauilan.chinesegarter` (unchanged) |
| Build ID | the git commit of the release build (record it with `git log -1 --format=%h` after committing) |
| APK file | `Build/Asset/ChineseGarter_v1.0.0_Android.apk` (byte-identical copy of the build output `Builds/Android/ChineseGarter_v1.0.0_Android.apk`, SHA-256 9d3ab362…d4ed64d) |
| Signing | Unity's default debug keystore (no custom keystore is configured; none was created or invented). A store release would need the student's own keystore. |

## 4. Build and install record

_(This section is updated only with things that actually happened.)_

| Step | Result |
|---|---|
| APK build (2026-12-05) | Succeeded: `Builds/Android/ChineseGarter_v1.0.0_Android.apk`, 51,509,787 bytes, 0 errors, 1 warning (Unity Services project not linked), 6 min 25 s |
| Package check (aapt2) | label "Chinese Garter", ID `com.angelocauilan.chinesegarter`, version 1.0.0 (1), min SDK 25, target 36, arm64-v8a, sensorLandscape |
| Install on emulator (Pixel 6 AVD, Android 14, x86_64) | `adb install` Success |
| App label and icon in the launcher | Custom icon shown, label "Chinese Gar…" (truncated by the launcher) |
| Launch to the main menu | Not reached. The activity opened in landscape (rotation 90, 2400×1080) and Unity started (log: version 1.0.0, IL2CPP, arm64-v8a). The emulator then stopped responding ("System UI isn't responding", app ANR): it was low on memory, with 1 core and a software GPU, and it has to translate ARM code. |
| Copy to `Build/Asset/` (2026-12-05) | Copied unchanged (same SHA-256), zip test OK, signature verified (Android Debug certificate). Reinstalled from `Build/Asset/`: `adb install` Success. On launch Unity started again, then the emulator went offline (crashed) before the menu appeared. |
| Gameplay on Android | **Not verified.** Must be tested on a physical ARM64 phone. Gameplay was tested in Unity Play mode only. |

## 5. Repository cleanup

| Item | Action |
|---|---|
| Local git repository created; baseline commit `ee30e99` before MAD2 work | Done (no remote; nothing pushed) |
| `.gitignore`: only the release APK under `Builds/`; IDE files, logs and Library excluded; AI-tool account file `.Aura/project.json` excluded | Done |
| Old README (chatbot text) | Moved to `Project_Submission/archive/` |
| `Assets/_Recovery/0.unity` (Unity crash-recovery scene), `Assets/_uicheck.png` (a stray screenshot) | **Left in place, for review:** deleting them is safe (they are not in the build) but they were not created as part of this release, so the student decides |
| Unused stubs (`Assets/Scenes/Player.controller`, `Player_*.anim`, `SampleScene`, `GarterClearZone.cs`) | Kept and documented in CLAUDE.md (not in the build) |
| Unused packages (Analytics, Purchasing, Visual Scripting, Multiplayer Center…) | Not removed during the freeze (package changes are risky); listed for after release |

## 6. Technical documentation (summary)

The architecture, scripts table, rules, UI design system and build steps are in the root `CLAUDE.md` (developer guide). Key points:
- Two scenes (MainMenu, Game). Themed UI comes from idempotent builders (`MainMenu.ApplyTheme`, `GameManager.ApplyTheme`) baked into the scenes with *Tools > Chinese Garter > Bake Scenes*.
- Rules live in `GameManager` (Gameplay region), `GarterDetector`, `PlayerJump`, `PlayerMovement`, `JumpTechniques` and `AcrobaticTechnique`. The UI only reads state.
- Data: `PlayerProfile` (PT5), `AudioManager` volumes, `DifficultySettings` assets.
- Landscape only: Player Settings allow Landscape Left/Right only, `OrientationLock` enforces it at runtime; canvas reference 1920×1080 (Expand).
- Tools menu: Bake Scenes, Build Landscape Backdrops, Rebuild Boy Animations, Run EditMode Tests, Build App Icon + Branding, Build Android APK.

## 7. User guide

1. **Install:** copy `ChineseGarter_v1.0.0_Android.apk` to an Android 7.1+ phone (min SDK 25) and allow "install unknown apps" for your file manager. Open the APK and install it. The app appears as **Chinese Garter** and always runs in landscape (turn the phone sideways; both landscape sides work).
2. **Menu:** tap **PLAY** (five levels, three hearts). **HOW TO PLAY** explains the steps. The gear opens Settings (music, sound, CREDITS). The name chip at the top left opens your PLAYER card (nickname, best score, reset).
3. **Play:** drag the **joystick** (bottom left) left or right to walk; hold it to run. Watch the garter bounce and tap **JUMP!** (bottom right) so your feet pass over it. For a higher jump, back away from the middle, then run in (the RUN-UP meter fills) and jump.
4. **Moves:** next to JUMP are **SCISSOR**, **CARTWHEEL** and **SIRKO**. They stay grey ("LOCKED") until the band is high enough; tapping an unlocked one performs it at once. SCISSOR jumps a little higher. CARTWHEEL and SIRKO need a run-up first, or they come out low.
5. **Rounds:** clearing the band gives +100 and the NICE JUMP card. Tap CONTINUE and the holders raise the band. Touching it costs a heart. Clear every round to win.
6. **Pause:** use the pause button or the phone's back button. Leaving the app also pauses the game.

## 8. Evidence index (PT7)

| Evidence | Location |
|---|---|
| Build result | `Builds/Android/build_result.txt` |
| Test reports | `Week_15/AS3/` |
| Profile evidence | `Week_13/PT5/evidence/` |
| Commit history | `git log --oneline` |

## 9. Mock demo checklist (practice run, done by the student)

- [ ] Fresh install from the APK; launcher shows "Chinese Garter" and the icon
- [ ] Menu → PLAY
- [ ] Standing jump clears round 1; NICE JUMP → CONTINUE → band rises
- [ ] Show the run-up meter and a higher jump
- [ ] Show a technique unlocking and a CARTWHEEL / SIRKO
- [ ] Hit the garter on purpose (heart lost, OUCH)
- [ ] Pause / resume; back to the menu
- [ ] PLAYER card: change name, show best score, show the empty-name error
- [ ] Settings → CREDITS
- [ ] Explain one test and one fixed defect from the AS3 log, in your own words
