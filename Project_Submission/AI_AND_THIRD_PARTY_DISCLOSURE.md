# Responsible AI and Third-Party Disclosure Record

**Project:** Chinese Garter · **Student:** _[Lastname, Firstname]_
Keep this record up to date. It must match what actually happened.

## 1. Important note found in the project

The previous root README (now `archive/README_previous_chatbot_practice_copy.md`) is a pasted chatbot reply. It begins:

> "Since the exam document explicitly says **AI assistants/chatbots/AI-generated code or assets are prohibited** …"

and calls the project a "practice copy". **Before submitting, check which assessments that rule applies to.** If AI-generated code or assets are prohibited for any graded part, this project, which contains substantial AI-assisted code and AI-generated art, must not be submitted for that part without the instructor's explicit approval. This record exists so that nothing is hidden.

## 2. AI tools used

| Tool | Used for | Evidence in the project |
|---|---|---|
| **Claude Code** (Anthropic), in VS Code | Most C# gameplay and UI code (GameManager presentation, holders, garter sway, BUWELO, techniques, AcrobaticTechnique, PlayerProfile, ProfileUI, editor builders, tests), the scene baking tools, the launcher-icon composition script, and these submission documents and templates | Commit history from the baseline commit `ee30e99`; commit messages carry a `Co-Authored-By: Claude` line |
| **Aura for Unity** (AI assistant plugin) | Earlier design/fix plans | `Assets/.Aura/plans/menu_game_redesign_v1.md`, `spec_conformance_fixes_v1.md`; package in `Packages/Aura` |
| **AI image generator** (tool name to be confirmed by the student) | Character art (boy poses, holder kid), backgrounds, wooden post | `Assets/Generated_Images/` (file names such as `edited_<uuid>_1.png` suggest an AI image-editing tool) |
| Other chatbot (unknown) | The previous README text | `Project_Submission/archive/README_previous_chatbot_practice_copy.md` |

**How AI output was checked:** code was compiled, then tested with EditMode tests (30) and Play-mode scripted tests. Measured values (jump heights, margins) come from runs, not from the AI's claims. See the AS3 report.

**Not done by AI (integrity rules):** no AI-written defense answers, speaking scripts or exam responses. The weekly reflections are blank templates for the student to write. No playtest participants, results or measurements were invented.

## 3. Third-party assets and software

| Item | Source | Licence / status |
|---|---|---|
| Unity 6000.3.23f1, URP, TextMesh Pro, Unity Test Framework | Unity Technologies | Unity licence terms |
| Liberation Sans font | Included with TextMesh Pro | SIL Open Font License 1.1 (`Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt`) |
| MCP for Unity (`com.coplaydev.unity-mcp`) | GitHub (CoplayDev) | Editor-only development tool; not part of the game |
| Aura for Unity (`com.ramenvr.aura-unity`) | GitHub (ramenvr) | Editor-only AI assistant; not part of the game |
| Unity Analytics, Unity Purchasing packages | Unity | Installed but **not used** by any script |
| Music `BGM_Playground.mp3`; SFX `SFX_Button/Fail/Jump/Success.mp3` | **Unknown.** The files carry no source metadata (only an ffmpeg encoder tag). | **Must be confirmed by the student** before release (author, licence, link) |
| UI kit (buttons, panels, chips) | Generated in the project by `Editor/UIRoundedSpriteGenerator` | Project-made |
| Launcher icon (`Assets/Branding/`) | Composed by `Editor/BrandingBuilder` from the project's own boy and holder art | Project-made from the AI-generated art above |
| Holder body/arm cut-outs (`Assets/Resources/Art/Holder_*.png`) | Cut from the AI-generated holder art for the in-game rig | Derived from the AI-generated art |

## 4. Personal data

The game stores only a nickname and game statistics on the device. There is no account, network access or analytics call.
