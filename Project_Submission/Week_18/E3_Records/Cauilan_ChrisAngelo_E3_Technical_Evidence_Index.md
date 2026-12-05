# E3 – Technical Evidence Index (where things are; no answers)

**Chinese Garter 1.0.0 · Chris Angelo T. Cauilan · MOBILE DEV 002**

> This index only tells you **where** to look in your own project. It contains no explanations, model answers or defense
> scripts. The module prohibits AI use during E3 and the individual defense. Study the files themselves.

| Topic | Look here | Related records |
|---|---|---|
| Architecture overview | `Project_Submission/Week_17/Evidence/W17_D_architecture_overview.png`; `CLAUDE.md` (Architecture table) | Technical Report §2–4 |
| Scenes | `Assets/Scenes/MainMenu.unity`, `Assets/Scenes/Game.unity`; Build Settings | Technical Report §3 |
| Game rules | `Assets/Scripts/GameManager.cs` (region "Gameplay"), `GarterDetector.cs` | AS3 FT-06 … FT-18 |
| Garter and holders | `GarterController.cs`, `GarterHolder.cs`, `HolderAnimator.cs` | AS3 PM-07 |
| Movement and buwelo | `PlayerMovement.cs` | AS3 PM-06, DEF-01 |
| Jumps and moves | `PlayerJump.cs`, `JumpTechniques.cs`, `AcrobaticTechnique.cs` | AS3 PM-01 … PM-05, FT-10/11, DEF-04/05 |
| Animation | `PlayerArtState.cs`, `Assets/Resources/Animations/Boy.controller`, `Editor/SceneBaker.cs` (`BuildBoyAnimations`) | – |
| Controls | `VirtualJoystick.cs`, `GameManager.StyleControls` | AS3 FT-05, NT-01 |
| Five levels and rule values | `Assets/Resources/Difficulty/Normal.asset`, `DifficultySettings.cs`, `GameManager.LogRoundPlan` | SA5 §1, TC_G01/G02 |
| Integration (data) | `PlayerProfile.cs`, `ProfileUI.cs`, `GameManager.RecordRunInProfile` | PT5, SA5 §5–9 |
| Security | PT5 §6 and §8; `.gitignore`; `ProjectSettings.asset` (no custom keystore) | Secrets scan 2026-12-05 |
| Testing | `Assets/Scripts/Editor/Tests/PlayerProfileTests.cs`; `Week_15/Evidence/*` | AS3 milestone |
| Defects | AS3 milestone §11–12 | DEF-01 … DEF-12 |
| Optimization / performance | `Week_16/Evidence/W16_apk_size_breakdown.csv`; SA6; Week 16 AS3 | Profiler captures: **none yet** |
| Build and configuration | `Assets/Scripts/Editor/AndroidBuild.cs`, `BrandingBuilder.cs`, `OrientationLock.cs`; `Week_17/Evidence/W17_apk_package_verification.txt` | PT7 §4–7 |
| Commits | `git log --oneline` (baseline `ee30e99`; `8feccb3`, `5cedd73`, `5ba8c24`, `16dd60c`, `a346cb3`, …); tag `v1.0.0-rc1` | PA2 §3–4 |
| UI and accessibility | `UITheme.cs`, `SafeAreaFitter.cs`, `PauseMenu.cs`, `SettingsUI.cs` | PT6 §8 |
