# AS3 – Test Plan, Traceability, Results and Defect Log

**Weeks:** 15 (milestone) / 16 · **Assessment:** AS3
**Student:** _[Lastname, Firstname]_

Every result below comes from tests that were actually executed. Raw output is in `evidence/`.
Tests that have not been run are marked **NOT RUN**.

## 1. Scope

The menu, difficulty, profile, round progression, garter sway and raise, the attempt verdict, lives and score, BUWELO, the techniques (NORMAL, SCISSOR, CARTWHEEL, SIRKO), the result cards, pause and navigation.
Out of scope: online services (none exist), payment (unused package), device performance (SA6).

## 2. Test environment

| Item | Value |
|---|---|
| Engine | Unity 6000.3.23f1, URP 2D, Unity Test Framework 1.6.0 |
| Host | Windows 11 Home, low RAM (about 7.7 GB) |
| Mode | EditMode (NUnit) tests; Play-mode scripted tests driven through the editor (MCP bridge, C# executed in the running game) |
| Build under test | Working copy at the commit named in the run (see `git log`); app version 1.0 → 1.0.0 |
| Device | Android device/emulator results are reported in the PT7 release record only if performed |

## 3. Test types

- **Functional:** each rule produces the documented result.
- **Negative:** invalid input, corrupted data and impossible results are refused or repaired.
- **Boundary:** minimum and maximum values (name length 1/16/17, score 0, perfect run, last round at the band's lowest sway).
- **Regression:** the full EditMode suite plus the Play-mode technique script after every gameplay change.

## 4. Traceability matrix

| Req. | Requirement | Test(s) | Type | Result |
|---|---|---|---|---|
| R1 | Difficulty assets: Easy 4/3, Normal 5/3, Hard 6/2 | TC_G01 | Functional | PASS |
| R2 | Every round clearable at the band's lowest sway | TC_G02 | Boundary | PASS |
| R3 | Moves unlock by band height (55/62/68 %), locked selection falls back to NORMAL | TC_G03 | Functional/Boundary | PASS |
| R4 | Missing profile → default profile | TC_P01 | Functional | PASS |
| R5 | Profile survives reload | TC_P02 | Functional | PASS |
| R6 | Corrupted profile recovered, raw text kept | TC_P03 (4 cases) | Negative | PASS (after DEF-03 fix) |
| R7 | Out-of-range values repaired | TC_P04, TC_P05 | Negative | PASS |
| R8 | Name rules (1–16 chars, whitelist) | TC_P06 (8 cases), TC_P07, TC_P08 | Negative/Boundary | PASS |
| R9 | Best score only increases; stats counted | TC_P09 | Functional | PASS |
| R10 | Impossible results refused | TC_P10 (6 cases) | Negative | PASS |
| R11 | Boundary results accepted | TC_P11 | Boundary | PASS |
| R12 | Reset deletes everything | TC_P12 | Functional | PASS |
| R13 | NORMAL uses the jump impulse and the Jump animation | PM-01 | Functional | PASS |
| R14 | SCISSOR uses the jump impulse and its own Scissor animation | PM-02 | Functional | PASS |
| R15 | CARTWHEEL: own movement, no jump impulse, never the Jump animation, Rigidbody not rotated, lands grounded | PM-03 | Functional | PASS |
| R16 | SIRKO: same as R15 | PM-04 | Functional | PASS |
| R17 | A fumbled acrobatic move can still fail (real hit, life lost) | PM-05 | Negative | PASS |
| R18 | BUWELO: full run-up adds +0.35, a short one less, running away adds nothing | PM-06 | Functional/Boundary | PASS |
| R19 | Holders' fists stay on the band ends in every mood | PM-07 | Functional | PASS |
| R20 | Profile UI: empty name refused with a message, valid name saved, credits open | PM-08 | Functional/Negative | PASS |
| R21 | Full game: win and game-over flows, navigation | PM-09 | Regression | Previously PASS (phase-2 runs); **NOT RUN** again after the profile and skill changes |
| R22 | Android APK installs, shows "Chinese Garter" and the icon, launches to the main menu | DV-01 | Acceptance | See the PT7 release record |

## 5. Executed results

### 5.1 EditMode suite (automated)
`evidence/editmode_test_results.txt`: **30 passed, 0 failed, 0 skipped** (2026-12-05 00:00, Unity 6000.3.23f1).
`evidence/editmode_test_results_run1_before_DEF-03_fix.txt`: 29 passed, 1 failed (TC_P03 whitespace case). This was the original evidence of DEF-03.

### 5.2 Play-mode scripted tests (editor)

| ID | Procedure | Observed (from `evidence/playmode_techniques_log.txt` and the session logs) |
|---|---|---|
| PM-01 | NORMAL standing jump, round 1 Normal | anim Idle→Jump, impulse=True, body Dynamic, feet apex 1.43 (rise 2.92), round cleared |
| PM-02 | SCISSOR standing jump | anim Scissor, impulse=True, feet apex 1.53 (+0.10), round cleared |
| PM-03 | CARTWHEEL after a run-up | anim Cartwheel (never Jump), impulse=False, body Kinematic during the move, rbRot=0, hands planted mid-move, lands grounded, round cleared |
| PM-04 | SIRKO after a run-up | anim Sirko (never Jump), impulse=False, tuck scale 0.8, 360° turn, rbRot=0, apex 2.06 (rise 3.55), round cleared |
| PM-05 | CARTWHEEL without a run-up at round 5 | fumbled: rise 2.78; band top higher → HIT, lives 3→2 |
| PM-06 | BUWELO heights | standing 2.92, full run-up 3.27, short run-up 2.99, running away 2.92 |
| PM-07 | Holder moods Cheering/Celebrating/Concerned/Raising/Holding | fist positions match the band ends within the band's end cap (≤ 0.07) in every mood |
| PM-08 | Profile card | "   " → "Please enter a name."; "TESTER ONE" → "Name saved."; Credits card opened; 0 console errors |
| PM-09 | Full runs Easy/Normal/Hard, navigation | NOT RUN after this week's changes (see the regression note) |

## 6. Defect log

| ID | Found by | Description | Severity | Fix | Verified by |
|---|---|---|---|---|---|
| DEF-01 | Play-mode test PM-06 | The BUWELO boost was lost if the player crossed x = 0 just before jumping (the momentum test compared the run direction with the *current* side). Full run-up gave 2.92 instead of 3.27. | High | Momentum now counts by where the run-up *started* (`PlayerMovement.runStartX`) | PM-06 rerun: 3.27 |
| DEF-02 | Screenshot review | The MOVE selector highlight did not follow keys 1–4 | Low | `GameManager` subscribes to `JumpTechniques.Changed` | Screenshot q_runup after the fix |
| DEF-03 | EditMode test TC_P03 | A whitespace-only saved profile was reported as "corrupted" instead of missing | Low | `string.IsNullOrWhiteSpace` in `PlayerProfile.Load` | Suite 30/30 |
| DEF-04 | Play-mode test PM-03 | Cartwheel feet swung out to x = 2.66, next to a holder (x = 2.7) | Medium | Feet swing limited to ±2.25 | PM-03 rerun |
| DEF-05 | Play-mode test PM-03/04 | Cartwheel and sirko rose up to 0.23 higher than the equivalent jump (unfair bonus) | Medium | Height budget uses the measured 96.4 % jump efficiency; the star's peak is computed exactly | PM-04 rise 3.55 vs plan 3.57 |

## 7. Regression

After each fix the full EditMode suite and the Play-mode technique script were re-run (see the evidence timestamps). The complete game-flow regression (PM-09) still has to be run on the release candidate.

## 8. Acceptance summary

| Area | Status |
|---|---|
| Rules, data and profile (R1–R12) | Accepted: automated, all passing |
| Movement and techniques (R13–R19) | Accepted in the editor; device check pending |
| Profile UI (R20) | Accepted in the editor |
| Full flow (R21) and device (R22) | Pending: see PT7 |
