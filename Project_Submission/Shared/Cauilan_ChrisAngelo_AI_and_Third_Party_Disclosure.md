# Responsible AI and Third-Party Disclosure Record

**Project:** Chinese Garter 1.0.0 · **Student:** Chris Angelo T. Cauilan · **Course:** MOBILE DEV 002 · **Updated:** 2026-12-05

This record must match what actually happened. Correct it if anything is incomplete.

## 1. Note found in the project (check with the instructor)

The project's earlier README (now `archive/README_previous_chatbot_practice_copy.md`) is a pasted chatbot reply. It begins:
"Since the exam document explicitly says **AI assistants/chatbots/AI-generated code or assets are prohibited** …". It calls
the project a "practice copy". The MAD2 module allows AI **with disclosure** for brainstorming, explanations, test ideas,
grammar and reference code the student verifies. It restricts undisclosed AI assets or code and prohibits AI during E3
and the defense. **Confirm with the instructor which rule applies to which assessment.**

## 2. AI tools used

| Tool | Used for | Evidence | Student verification |
|---|---|---|---|
| **Claude Code** (Anthropic), in VS Code | Most C# gameplay, UI and editor code; tests; scene builders; icon composition; the landscape redesign; the Android build script; the scripted Play-mode test runs and screenshots of 2026-12-05; diagrams; the 2026-12-05 versions of all submission documents | Commit history from `ee30e99` (`Co-Authored-By: Claude` lines); `Shared/Diagrams/make_diagrams.py`; `Shared/tools/build_pdfs.py` | Compiled; 30/30 EditMode tests; Play-mode logs; **the student must review and be able to explain everything** |
| **ChatGPT** (OpenAI) | The November 2026 Drive package: SA5 / PT5 / PT6 / AS3 / SA6 / PT7 / PA2 PDFs, reference profile code, diagrams, reflection drafts, presentation, E3 study guide, and the "CONCEPT" UI mock-up images | `Downloads/MAD2 FINAL/Shared/AI_and_ThirdParty_Disclosure.txt` | Superseded by the documents dated 2026-12-05. The concept mock-ups are **not** evidence. |
| **Aura for Unity** (AI plugin) | Earlier design/fix plans | `Assets/.Aura/plans/*.md`, `Packages/Aura` | – |
| **AI image generator** (tool name to be confirmed by the student) | Character art (boy poses, holder kid), backgrounds, wooden post | `Assets/Generated_Images/` | Edited and cut out for the game |
| Unknown chatbot | The archived old README text | `Shared/archive/` | – |

**Reference work (from the November Drive disclosure):** Janelle Ann F. Castillo's *Sili-Tubig Clash* weekly files were
used as a model for document structure only. No code, mechanics, art, results or reflections were reused.

**Not done by AI:** no defense answers, speaking scripts or exam responses. No playtest participants, quotes, results or
profiler measurements were invented. The weekly reflections are left for the student to write. The student's signature
image is inserted only into the reflection PDFs, as the student requested.

## 3. Third-party assets and software

| Item | Source | Licence / status | Modification | Credited in |
|---|---|---|---|---|
| Unity 6000.3.23f1, URP, TextMesh Pro, Unity Test Framework | Unity Technologies | Unity terms | – | CREDITS card |
| Liberation Sans | Bundled with TextMesh Pro | SIL OFL 1.1 (`Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt`) | – | CREDITS card |
| Unity In-App Purchasing 4.15.1, Analytics 3.8.2 | Unity | Installed, **not used** by any script; they add permissions to the APK | – | SA6 |
| MCP for Unity (`com.coplaydev.unity-mcp`) | GitHub, CoplayDev | Editor-only development/test tool | – | This record |
| Aura for Unity | GitHub, ramenvr | Editor-only | – | This record |
| Music `BGM_Playground.mp3`; SFX `SFX_Button/Fail/Jump/Success.mp3` | **Unknown**: no source metadata | **Must be confirmed by the student** (author, licence, link) | – | CREDITS card says "source to be confirmed" |
| UI kit sprites | Generated in the project (`Editor/UIRoundedSpriteGenerator`) | Project-made | – | – |
| Launcher icon, wide backdrops | Composed in the project (`BrandingBuilder`, `LandscapeArtBuilder`) from the AI-generated art | Derived | Mirror-tiling, composition | – |

## 4. Personal data

The game stores a nickname and game statistics on the device only. There is no account, network access or analytics call.
The student's signature image is kept in `Shared/Signature/` and excluded from the Git repository.
