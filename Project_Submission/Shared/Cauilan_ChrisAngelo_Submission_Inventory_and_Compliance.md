# Submission Inventory and Compliance

**Project:** Chinese Garter 1.0.0 · **Student:** Chris Angelo T. Cauilan · **Course:** MOBILE DEV 002 · **Prepared:** 2026-12-05

Status labels:
- **COMPLETED AND VERIFIED**: done and checked against a real run, file or test.
- **UPDATED BUT NOT VERIFIED**: written or changed, not yet checked on the target (device, Drive).
- **PENDING USER INPUT**: needs the student's own words, decision, data or signature.
- **PENDING ACTUAL EVIDENCE**: needs a real test, device or measurement that has not happened.
- **BLOCKED BY ACCESS OR CONFIGURATION**: cannot be done with the current access.

## 1. Google Drive audit

| Item | Finding | Status |
|---|---|---|
| Drive folder `158yMh-iAYTmsGlIAKsGEn5JAyvFX6jRi` | Not reachable: the Google Drive connector is not authorized in this session | BLOCKED BY ACCESS OR CONFIGURATION |
| Local copy `Downloads/MAD2 FINAL` (21 Nov 2026, 92 files) | Audited instead (assumed to be a download of the Drive folder; confirm) | COMPLETED AND VERIFIED (local copy only) |
| APKs | Each week folder holds `ChineseGarter.apk` (48,663,410 bytes, 7 Nov build, package `com.chrisangelo.chinesegarter`): outdated | Replace with the 1.0.0 APK |
| Evidence images | `*_CONCEPT.png` (6 files) are AI mock-ups, not game captures | Remove from evidence (archive) |
| Logs and CSVs | Logs say NOT RUN; profiler CSVs are empty templates | Replace with the real logs of 2026-12-05 |
| PDFs | SA5, PT5, PT6, AS3, SA6, AS3 Optimization, PT7, Technical Documentation, User Guide, PA2, Technical Report, Evidence Portfolio, Declaration: older drafts describing the portrait / pre-landscape game | Replace with the new PDFs |
| Reflections (6 PDFs) | Contain first-person text written by AI | Replace; the student writes the answers |
| `Week_18/E3_Independent_Defense_Study_Guide.pdf` | A study guide for the restricted E3 / defense | **Decide**: the module prohibits AI help for E3; recommended to remove it from the submission |
| `Week_18/PA2_ChineseGarter_Presentation.pptx` | Old presentation | Rebuild from the new outline |
| `Shared/Code/` | Reference profile store not used by the game | Archive (the game uses `Assets/Scripts/PlayerProfile.cs`) |
| `Shared/Diagrams/*.dot/.png` | Old diagrams | Replace with `Shared/Diagrams/*.png` |
| `Shared/AI_and_ThirdParty_Disclosure.txt` | Old disclosure | Replace with `Cauilan_ChrisAngelo_AI_and_Third_Party_Disclosure` |
| Personal folder name | Module format `LASTNAME_FirstName_StudentNumber_GameTitle`, → `CAUILAN_ChrisAngelo_23-11228_ChineseGarter` | Name known; folder rename on Drive PENDING USER INPUT |

## 2. Document inventory

| Week | Document | File | Status |
|---|---|---|---|
| 13 | SA5 Game Design and Data Plan (10 items) | `Week_13/SA5/Cauilan_ChrisAngelo_SA5.pdf` | COMPLETED AND VERIFIED |
| 13 | PT5 Player Data (results, service diagram, security tests, evidence index, disclosure) | `Week_13/PT5/Cauilan_ChrisAngelo_PT5.pdf` | COMPLETED AND VERIFIED (editor) |
| 14 | PT6 Playtest and Accessibility (14 items) | `Week_14/PT6/Cauilan_ChrisAngelo_PT6.pdf` | Protocol and audit COMPLETED; playtest results PENDING ACTUAL EVIDENCE |
| 15 | AS3 Testing Milestone (15 items) | `Week_15/AS3_Testing/Cauilan_ChrisAngelo_AS3_Milestone.pdf` | Editor tests COMPLETED AND VERIFIED; device tests PENDING ACTUAL EVIDENCE |
| 16 | SA6 Performance Analysis (12 items) | `Week_16/SA6/Cauilan_ChrisAngelo_SA6.pdf` | Size analysis COMPLETED AND VERIFIED; device metrics PENDING ACTUAL EVIDENCE |
| 16 | AS3 Optimization Evaluation (7 items) | `Week_16/AS3_Optimization/Cauilan_ChrisAngelo_AS3.pdf` | PENDING ACTUAL EVIDENCE |
| 17 | PT7 Release Readiness (22 items) | `Week_17/PT7/Cauilan_ChrisAngelo_PT7.pdf` | COMPLETED; open items flagged |
| 17 | Technical Documentation / User Guide | `Week_17/Documentation/…` | COMPLETED AND VERIFIED |
| 18 | PA2 package (13 items) | `Week_18/PA2/Cauilan_ChrisAngelo_PA2.pdf` | COMPLETED; checklist items for the student |
| 18 | Originality declaration | `Week_18/PA2/Cauilan_ChrisAngelo_Originality_Declaration.pdf` | PENDING USER INPUT (read, correct, sign) |
| 18 | E3 technical evidence index (no answers) | `Week_18/E3_Records/…` | COMPLETED |
| 18 | Evidence portfolio | `Week_18/Evidence_Portfolio/…` | COMPLETED AND VERIFIED (all files exist) |
| 18 | Presentation outline | `Week_18/Presentation/…` | COMPLETED (outline); slides PENDING USER INPUT |
| 13–18 | Weekly reflections | `Week_##/Reflection/Cauilan_ChrisAngelo_Week##_Reflection.pdf` | PENDING USER INPUT (answers, date) |
| All | AI and third-party disclosure | `Shared/Cauilan_ChrisAngelo_AI_and_Third_Party_Disclosure.md` | COMPLETED; audio source PENDING USER INPUT |

## 3. Weekly compliance matrix

| Week | Requirement | Evidence | Status |
|---|---|---|---|
| 13 | Theme → mechanics, player analysis, loop, data inventory, data flow, risks | SA5; `W13_D_*` diagrams | COMPLETED AND VERIFIED |
| 13 | Working player-data component with validation, reset, error messages, corruption recovery | `PlayerProfile.cs`; 30/30 EditMode tests; `W13_E02–E05` | COMPLETED AND VERIFIED (editor) |
| 13 | Online service / cloud | – | Not applicable: offline game; no credentials were invented |
| 14 | ≥ 3 real testers, consent, observations, findings | PT6 protocol and sheets | PENDING ACTUAL EVIDENCE |
| 14 | Accessibility audit, cross-platform layouts | PT6 A1–A13; `W14_E01–E08` | COMPLETED AND VERIFIED (editor resolutions) |
| 14 | Improvements with before/after | D1–D4 (developer changes); `W14_B01–B03` vs `W14_E*` | COMPLETED; playtest-driven retest PENDING ACTUAL EVIDENCE |
| 15 | Test plan, traceability, functional / negative / boundary tests, defect log | AS3; logs; `W15_E01–E11` | COMPLETED AND VERIFIED (editor) |
| 15 | Device tests | NT-10 emulator FAIL (DEF-12); BT-06 NOT RUN | PENDING ACTUAL EVIDENCE |
| 16 | Baseline, bottleneck, optimization before/after | SA6 size breakdown; `W16_apk_size_breakdown.csv` | Size COMPLETED AND VERIFIED; runtime PENDING ACTUAL EVIDENCE |
| 17 | Feature freeze, RC build, requirements checklist, credits, documentation | PT7; `W17_apk_package_verification.txt`; `W17_E01–E08` | COMPLETED AND VERIFIED; audio credit PENDING USER INPUT |
| 18 | Final package, demo checklist, evidence index, declaration | PA2; portfolio; E3 index | COMPLETED; signing / tag / repository URL PENDING USER INPUT |
| All | Version control | Local Git, tag `v1.0.0-rc1`; no remote | UPDATED BUT NOT VERIFIED (no remote) |
| All | Reflections | Six reflection PDFs with prompts and signature image | PENDING USER INPUT |

## 4. Drive upload plan (to be done by the student)

1. Rename the personal folder to `CAUILAN_ChrisAngelo_23-11228_ChineseGarter` (if required).
2. In each `Week_##` folder on Drive, move the old PDFs, `ChineseGarter.apk`, the `*_CONCEPT.png` images, the NOT RUN logs and the empty CSVs into an `_old_2026-11` folder (or delete them).
3. Upload the matching `Week_##` folder from this package: PDFs, `Evidence/`, `Reflection/`, APK copies. Skip the `.md` sources, or keep them if allowed.
4. `Shared/`: upload the disclosure, this inventory and `Diagrams/*.png`. Archive the old `Shared/Code/`. Do **not** upload `Shared/Signature/`.
5. Decide whether to keep the old `E3_Independent_Defense_Study_Guide.pdf` (recommended: remove).
6. Reopen every file from Drive. Check that the APK SHA-256 matches `9d3ab362…d64d`.
