# SA6 – Mobile Game Profiling and Performance Analysis

| | |
|---|---|
| Student | Chris Angelo T. Cauilan (student number: _to be added_) |
| Course / instructor | MOBILE DEV 002 / Jayson S. Nacorda, MIT |
| Week / assessment | Week 16 / SA6 (module deadline: Friday, 20 November 2026) |
| Build | 1.0.0 (versionCode 1), commit `16dd60c`, APK SHA-256 `9d3ab362…d4ed64d` |
| Status | **Build-size analysis: measured (2026-12-05). Device profiling (frame time, CPU, GPU, memory, loading): PENDING ACTUAL EVIDENCE.** No device profiler capture exists yet, and none of the runtime numbers below has been estimated or invented. |

## 1. Test Scenario Description (fixed, repeatable, ≥ 60 s)

| Item | Definition |
|---|---|
| Scene | `Game.unity`, started from the main menu with PLAY |
| Duration | 90 s of gameplay, measured from the first frame of level 1 |
| Input sequence | Repeat until 90 s: (1) wait for the band's lowest point, tap JUMP (standing) → CONTINUE; (2) at the next level, back to the left edge with the joystick, run right, tap the highest unlocked move; (3) on a result card press CONTINUE / PLAY AGAIN / RETRY. The same order every run. |
| Repetitions | 3 baseline runs and 3 runs after each change; report each run plus the median |
| Why this scenario | It covers the heaviest moments: band sway and raise, holder animation, skill movement, confetti and result cards |

## 2. Device and Build Configuration (to record at capture time)

| Item | Value |
|---|---|
| Device | _model, Android version, SoC, RAM: fill in from the phone used (PENDING)_ |
| Build | Development Build + Autoconnect Profiler for profiling captures; the same commit as the release (`16dd60c`) |
| Scripting backend / ABI | IL2CPP / arm64-v8a |
| Resolution | Native device resolution, landscape (record it) |
| Quality level | Project default for Android (record the active level shown in the Profiler) |
| Frame-rate cap | Unity default (no `Application.targetFrameRate` set in the code) |

## 3. Controlled Measurement Conditions

Battery ≥ 80 % and not charging (or always charging, but the same every run). Airplane mode on, brightness fixed at 50 %,
other apps closed, the phone at room temperature (wait 2 minutes between runs), the same build installed fresh, and the
Unity Profiler connected over USB with the same modules enabled.

## 4. Baseline Profiler Record – PENDING ACTUAL EVIDENCE

| Metric | Unit | Run 1 | Run 2 | Run 3 | Median | Capture file |
|---|---|---|---|---|---|---|
| Average frame time / FPS | ms / fps | | | | | |
| 95th-percentile frame time | ms | | | | | |
| CPU main thread | ms | | | | | |
| Render thread / GPU time | ms | | | | | |
| Draw calls / batches / SetPass | count | | | | | |
| GC allocated per frame | bytes | | | | | |
| Total memory / texture memory | MB | | | | | |
| Cold start to menu | s | | | | | |
| Menu → Game load | s | | | | | |

How to capture: *File > Build Settings > Development Build + Autoconnect Profiler*, install on the phone, open
*Window > Analysis > Profiler*, record the 90-s scenario, *Save* the `.data` capture into `../Evidence/`, and read the values
from the CPU, Rendering, Memory and GPU modules. Loading times: phone stopwatch or `adb logcat` time stamps (activity start → first menu frame).

## 5. CPU Analysis – PENDING (needs the capture)
## 6. GPU / Rendering Analysis – PENDING (needs the capture)
## 7. Memory Analysis – PENDING (needs the capture)
## 8. Frame Rate and Frame Time Analysis – PENDING (needs the capture)

What to look for (from the code, to check against the capture, not findings):
- `GarterController` re-stretches the band sprite and collider and re-aims both arms every frame.
- `HolderAnimator` runs every frame on unscaled time.
- `ConfettiBurst` spawns UI particles on wins.
- Large backdrop textures (3072×1536 game, 2048×1536 menu).
- TextMeshPro outline materials.

## 9. Loading Time Analysis

| Measurement | Value | Source | Validity |
|---|---|---|---|
| Activity launch on the Pixel 6 emulator (`am start -W`, cold) | TotalTime 6769 ms | adb output, 2026-12-05 12:16 | **Not representative**: x86_64 emulator with ARM translation. It measures the Android activity, not the Unity menu. |
| Cold start to menu on a phone | PENDING | – | – |

## 10. Build Size Analysis (measured 2026-12-05)

APK `Build/Asset/ChineseGarter_v1.0.0_Android.apk`: **51,509,787 bytes (49.1 MiB)**. Raw table: `../Evidence/W16_apk_size_breakdown.csv`.

| Group (inside the APK) | Compressed bytes | Uncompressed bytes | Share of APK |
|---|---|---|---|
| Native code `libil2cpp.so` (all C# compiled by IL2CPP) | 21,058,951 | 82,265,592 | 40.9 % |
| Native code `libunity.so` (engine) | 9,561,991 | 21,644,144 | 18.6 % |
| Other Unity data (streamed resources, textures, audio) | 4,789,119 | 15,655,245 | 9.3 % |
| Scene and shared assets | 3,865,094 | 11,435,760 | 7.5 % |
| IL2CPP metadata | 3,524,694 | 11,407,606 | 6.8 % |
| globalgamemanagers (settings + preloaded assets) | 2,891,365 | 8,950,056 | 5.6 % |
| Java/Kotlin bytecode `classes.dex` | 2,864,912 | 7,738,420 | 5.6 % |
| Unity Resources | 1,140,777 | 4,447,912 | 2.2 % |
| Android res/ (icons) | 609,617 | 701,738 | 1.2 % |
| Other native libs (`libc++_shared`, Burst, Swappy, `libgame`, `libmain`) | 716,964 | 2,213,128 | 1.4 % |

Observed in the APK: property files from **Google Play Services (base, basement, location, places, tasks), Firebase encoders and
the Play Billing library**, plus the permissions INTERNET, BILLING and ACCESS_NETWORK_STATE. No game script uses any of these.
They come with the installed Unity In-App Purchasing 4.15.1 and Analytics packages.

## 11. Bottleneck Analysis

| # | Bottleneck / resource risk | Evidence | Significance |
|---|---|---|---|
| B1 | **Code size:** `libil2cpp.so` + IL2CPP metadata = 47.7 % of the APK. Managed stripping is at the project default (`managedStrippingLevel` not set). Many unused packages are compiled in (Purchasing, Analytics, Visual Scripting, AI Navigation, Multiplayer Center, 2D Aseprite/PSD importers…). | `W16_apk_size_breakdown.csv`; `Packages/manifest.json`; `ProjectSettings.asset` | Download size and install footprint on low-end phones |
| B2 | **Unused service SDKs:** Java libraries and permissions from Purchasing/Analytics (5.6 % `classes.dex`, BILLING and INTERNET permissions) | aapt2 badging (`../../Week_17/Evidence/W17_apk_package_verification.txt`), APK file list | Size, plus privacy perception (permissions shown to players) |
| B3 | Runtime frame time / memory on a phone | **Not measured yet** | Unknown until the device capture |

## 12. Optimization Recommendations (supported by the evidence above)

| ID | Change (one at a time) | Expected effect | How to verify | Risk / trade-off |
|---|---|---|---|---|
| OPT-01 | Remove the unused `com.unity.purchasing` and `com.unity.analytics` packages | Smaller `classes.dex` and IL2CPP code; BILLING / INTERNET permissions removed | Rebuild, compare APK bytes and the badging permission list; full regression (AS3) | Low (no script uses them); a package change after feature freeze needs instructor approval |
| OPT-02 | Managed stripping level *Medium* (then *High* if safe) | Smaller `libil2cpp.so` and metadata | APK bytes; full regression (reflection-based code could be stripped) | Medium: stripping can remove types used only by reflection |
| OPT-03 | Only if the device capture shows it: limit per-frame work in `GarterController` / `HolderAnimator`, or reduce backdrop texture size | Lower CPU / memory | Same 90-s scenario, before vs after | Visual quality |

The before / after results go in the Week 16 AS3 report (`../AS3_Optimization/`).
