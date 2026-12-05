# SA5 – Game Design Justification, Gameplay Loop and Data Plan

**Game:** Chinese Garter (Unity 6000.3.23f1, 2D, Android, landscape)
**Week:** 13 · **Assessment:** SA5
**Student:** _[Lastname, Firstname: fill in; not invented here]_

> Rename this file to `Lastname_Firstname_SA5.md` (or export it to PDF with that name) before submission.

---

## 1. Theme-to-mechanics justification

The theme is the Filipino playground game *Chinese garter* (luksong garter). Two children hold a stretched elastic band, and a third jumps over it. The band rises step by step, from ankle height to knee, waist, chest and shoulder, and the jumper switches to more acrobatic moves as it gets higher.

| Real playground element | Game mechanic (where it is implemented) |
|---|---|
| Two "holders" stretch the garter | Two NPC holders (`GarterHolder`, `HolderAnimator`); their fists stay on the band ends every frame (`GarterController`). |
| The band is raised after each successful jump | After **CONTINUE** the holders raise the band to the next round height (`GarterController.SetRound(..., animate:true)`). Height = start + (round−1) × step (`DifficultySettings`). |
| Holders bounce or sway the band | Upward-only sway `A·(1−cos 2πt/P)/2`. The player has to time the jump. |
| Running start ("buwelo") gives a higher jump | `PlayerMovement` builds momentum from run speed and distance; `PlayerJump` turns it into at most +0.35 height. |
| Higher levels need techniques | Unlocked by real band height relative to the hero's height: SCISSOR (≥ 55 %), CARTWHEEL (≥ 62 %, needs momentum ≥ 0.4) and SIRKO (≥ 68 %, needs ≥ 0.8). CARTWHEEL and SIRKO have their own movement (`AcrobaticTechnique`), not the ordinary jump. |
| Touching the garter means you are "out" | `GarterDetector` judges each attempt once. A hit costs a life; three lives (two on Hard). |
| Taking turns / trying again | RETRY and PLAY AGAIN cards; the local profile keeps the best score. |

## 2. Player analysis

| Item | Analysis (designer's assumptions, to be checked in PT6 playtests) |
|---|---|
| Target players | Filipino children and teens (about 8–16) and adults who played the game in school; casual mobile players. |
| Context of play | Short sessions (1–3 minutes per run), two thumbs, phone held sideways (landscape): left thumb on the joystick, right thumb on JUMP / moves. |
| Motivation | Nostalgia and cultural familiarity; mastery (timing the sway, using the run-up, unlocking moves); beating your own best score. |
| Skill curve | Easy has 4 rounds and a slow sway; Normal has 5; Hard has 6 with only 2 lives. Every round is clearable at the band's lowest point. This is verified by a test (`TC_G02`) and logged in-game by `LogRoundPlan`. |
| Accessibility needs | Large touch targets, no colour-only information (the chosen difficulty also shows "> <" markers), volume control, pause on app switch. See the PT6 accessibility audit. |

## 3. Gameplay loop

```mermaid
flowchart TD
    M[Main Menu<br/>choose difficulty] --> G[Round n starts<br/>holders hold band at round height]
    G --> P{Player acts}
    P -->|walk / run-up| P
    P -->|select move 1-4| P
    P -->|JUMP| A[Attempt: normal / scissor jump<br/>or cartwheel / sirko move]
    A --> D{GarterDetector:<br/>feet above band top<br/>while over the band?}
    D -->|yes| C[+100 score<br/>NICE JUMP card]
    D -->|no| H[Hit: twang, OUCH, -1 life]
    D -->|not over the band| P
    C -->|last round| W[YOU WIN card<br/>profile updated]
    C -->|CONTINUE| R[Holders raise band] --> G
    H -->|lives left| P
    H -->|no lives| O[TRY AGAIN card<br/>profile updated]
    W --> M
    O -->|RETRY| G
    O -->|MAIN MENU| M
```

The core loop lasts seconds: observe the sway, run up, jump, get a verdict. The meta loop is round progression, unlocking moves and the best score.

## 4. Data inventory

| Data | Type / range | Where it lives | Created by | Persistence | Sensitivity |
|---|---|---|---|---|---|
| Difficulty settings (rounds, lives, heights, sway, jump force) | ScriptableObject assets | `Assets/Resources/Difficulty/*.asset` | Developer | Shipped with the app (read-only) | None |
| Chosen difficulty | enum Easy/Normal/Hard | `GameSession` (static, memory) | Player (menu) | Session only | None |
| Run state: round, score, lives | int | `GameManager` | Game rules | Session only | None |
| Music / SFX volume | float 0–1 | PlayerPrefs `cg.musicVolume`, `cg.sfxVolume` | Player | Device | None |
| **Player profile** (id, nickname, best score, highest round, best/last difficulty, games, wins, timestamps) | JSON, validated | PlayerPrefs `cg.profile.v1` | `PlayerProfile` | Device | Low: a nickname chosen by the player; no real name, email, location or account |
| Corrupted-profile backup | raw text | PlayerPrefs `cg.profile.v1.corrupt` | `PlayerProfile` (only when the save is unreadable) | Device, until reset | Low |
| Logs | text | Unity log / logcat | All scripts | Not stored by the game | None (no personal data is logged except the nickname on change) |

## 5. Data-flow diagram

```mermaid
flowchart LR
    subgraph Device
      UI[Menu UI<br/>ProfileUI] -->|SetDisplayName / ResetProfile| PP[PlayerProfile<br/>validation]
      GM[GameManager<br/>end of run] -->|RecordRun score, rounds, difficulty, won| PP
      PP -->|JSON| PR[(PlayerPrefs<br/>cg.profile.v1)]
      PR -->|Load + validate / repair / recover| PP
      PP -->|Current, LastMessage, Changed| UI
      AU[AudioManager] <-->|volumes| PR2[(PlayerPrefs<br/>cg.*Volume)]
      DS[(Difficulty assets)] --> GS[GameSession] --> GM
    end
    Net[(No network / no server)]:::none
    classDef none stroke-dasharray: 5 5
```

No data leaves the device. The game makes no network calls. The Unity Analytics and Purchasing packages are installed in the project but are not used by any script (see Risks).

## 6. Identity and service plan

| Option | Decision | Reason |
|---|---|---|
| Online accounts (email/password, social login) | **Not used** | The game is offline and single-player. Accounts would add personal data, credentials and a privacy duty without benefit to the player. |
| Cloud save / leaderboards (e.g. a backend service) | **Not configured** | No service project, keys or credentials exist for this project, and none were invented. This could be added later; it would need a privacy notice and consent. |
| **Local player profile** | **Implemented (PT5)** | A proportionate identity: a random local id plus a nickname. It is enough to personalise the menu and keep a best score. |

## 7. Risks

| Risk | Likelihood | Impact | Mitigation / status |
|---|---|---|---|
| Saved profile corrupted or edited by hand | Low | Medium | Validation, repair, backup of unreadable data, new default profile with a message (PT5; tested TC_P03–P05). |
| Player enters inappropriate or odd characters as a name | Medium | Low | Whitelist A–Z, 0–9, space, `- _ .`; length 1–16 (TC_P06–P08). No profanity filter. |
| Unused Unity Analytics/Purchasing packages could imply data collection | Low | Medium | No code calls them. Removing them is listed as a post-freeze cleanup (it changes packages, so it was not done during feature freeze). |
| Third-party asset licensing (AI-generated art, audio of unknown source) | Medium | High (submission) | Disclosed in Credits and in the AI and third-party disclosure record. The audio source must be confirmed by the developer. |
| Device performance (low-end Android) | Medium | Medium | SA6 performance work; device measurement still pending. |
| Fairness of rounds after retuning | Low | High | Automated test TC_G02 and the in-game `LogRoundPlan` warning. |
