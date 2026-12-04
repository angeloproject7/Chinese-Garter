# Chinese Garter — Menu & Game Scene Visual Redesign

## Objective
Re-skin the MainMenu and Game scenes to match the supplied reference sheet: cream/brown/orange chunky rounded UI kit, schoolyard background, LEVEL banner + SCORE chip HUD, and the "NICE JUMP!" / "TRY AGAIN" end panels — while keeping all existing gameplay wiring intact.

## Changes
- 'Assets/Scripts/Editor/UIRoundedSpriteGenerator.cs' — (create) edit-time generator that draws rounded-rect 9-slice PNGs with drop shadows into the kit folder and sets their Sprite borders.
- 'Assets/Sprites/06_UI/Kit/' — (create) `Btn_Primary`, `Btn_Secondary`, `Btn_Arrow`, `Panel_Cream`, `Banner_Brown`, `Chip_Score`, `Ribbon_Red` (+ `_shadow` variants), 9-sliced.
- 'Assets/Sprites/03_Environment/BG_Schoolyard.png', `BG_Pavement.png` — (create) generated background art layers.
- 'Assets/Scripts/UITheme.cs' — (create) palette constants, kit sprite refs, `ApplyButton/ApplyPanel/ApplyBadge` helpers, debug logging.
- 'Assets/Scripts/MainMenu.cs' — (modify) replace `ApplyMenuStyle()` with themed title + ribbon, hero boy, cream how-to-play card with three numbered step rows, PLAY / HOW TO PLAY / GOT IT.
- 'Assets/Scripts/GameManager.cs' — (modify) replace `ApplyGameStyle()` with LEVEL banner, SCORE chip, restyled hearts, orange JUMP + arrow buttons, "NICE JUMP! / ROUND CLEARED" win panel and "TRY AGAIN / YOU HIT THE GARTER" lose panel (CONTINUE / RETRY).
- 'Assets/Scenes/MainMenu.unity', 'Assets/Scenes/Game.unity' — add the new background layers, ribbon, step-row icons and badge Images; keep every existing object name and event listener.

## Relevant Assets and Quirks
- Unity **6000.3.23f1**, URP **17.3.0** (2D renderer, `Global Light 2D` in Game). Camera is orthographic size 5 → 10 world units tall, ~5.6 wide in portrait 1080×1920.
- UI is authored in-scene and then re-styled at runtime by `GameManager.ApplyGameStyle()` / `MainMenu.ApplyMenuStyle()`. Both scripts resolve objects by **name** (`GameObject.Find`, `FindObjectsByType`) — object names must not change.
- Serialized wiring that must survive: `MainMenuManager.howToPlayPanel` (fileID 1058241674), `StartButton.onClick → StartGame`, `HowToPlayButton → ShowHowToPlay`, `BackButton → HideHowToPlay`, `JUMP → PlayerJump.Jump`, `RestartButton → RestartGame`, `PlayAgainButton → PlayAgain`.
- Objects present: `Canvas/LevelText`, `LivesText`, `LivesPanel/Heart1..3`, `GameOverPanel/GameOverText`, `WinPanel/WinText`, `LeftButton/◀`, `RightButton/▶`, `JUMP`; `ScoreText` is instantiated at runtime by `GameManager`.
- Only TMP font available is **LiberationSans.ttf** — no rounded display font exists. Simulate the sheet's weight with Bold + outline (0.10–0.16, `#48301F`) + TMP drop shadow; all-caps text.
- Existing sprites reusable as panel icons: `01_Player/Animations/Boy_Jump|Boy_Celebrate|Boy_Die`, `02_Garter/Garter_Strap|Garter_InGame_Icon`, `04_Collectibles/Heart_One`, `05_Decorations/Clouds|Plants|Flowers`.
- `06_UI/Buttons/JumpButton|LeftButton|RightButton.png` are the current flat buttons — the new kit replaces them as `Image.sprite`.
- `CanvasScaler` is forced to ScaleWithScreenSize 1080×1920 in both scripts — keep that single source of truth.
- Reference palette: sky `#70CDDE`, cream `#FFF7CE`, brown `#8B5C2B`, deep brown `#48301F`, orange `#FFB83A`, ribbon red `#E03B36`, accent yellow `#FFE04A`.

## Steps
- [x] 1. Write `Assets/Scripts/Editor/UIRoundedSpriteGenerator.cs` (rounded-rect + shadow drawing, `TextureImporter.spriteBorder` set per sprite) and run it with **execute_script** to produce the seven kit sprites in `Assets/Sprites/06_UI/Kit/`. [depends: none]
- [x] 2. Generate background art with **generate_images**: `BG_Schoolyard` (portrait schoolyard with building, trees, fence) and `BG_Pavement` (horizontal tileable path strip); import as Sprites and place `Background_Art` behind the gameplay in `Game.unity` and behind the menu Canvas in `MainMenu.unity` (sorting order below ground). [depends: none]
- [x] 3. Create `Assets/Scripts/UITheme.cs`: palette `Color32` constants, static refs to the kit sprites, `ApplyButton(Button, Variant)` / `ApplyPanel(Image)` / `ApplyBadge(Image)` / `ApplyLabel(TMP_Text, size, color)` helpers with `Debug.Log` on each application. [depends: 1]
- [x] 4. Rewrite `MainMenu.ApplyMenuStyle()` to the sheet layout — `TitleText` "CHINESE GARTER" in two-tone yellow with outline, `Ribbon_Red` strip "A Playground Jump Challenge", hero `Boy_Main_Idle` image on the left, `StartButton` = `Btn_Primary` orange "PLAY", `HowToPlayButton` = `Btn_Secondary` brown, `HowToPlayPanel` = `Panel_Cream` card with three numbered step rows (garter strap / jumping boy / cleared band icons) and `BackButton` = brown "GOT IT"; open `MainMenu.unity` and add the new child objects with **create_ui_element / set_rect_transform / set_ui_text / set_property**. [depends: 1,3]
- [x] 5. Rewrite `GameManager.ApplyGameStyle()` / `UpdateUI()` copy to the sheet — `Banner_Brown` LEVEL badge reading "LEVEL n · EASY/NORMAL/HARD", `Chip_Score` dark "SCORE 000", hearts restyled in the same palette top-right, `JUMP` = `Btn_Primary` and arrow buttons = `Btn_Arrow`, win panel "NICE JUMP! / ROUND CLEARED" with `Boy_Celebrate` + "CONTINUE", lose panel "TRY AGAIN / YOU HIT THE GARTER" with `Boy_Die` + "RETRY"; open `Game.unity` and add the badge/icon objects with the UI tools. [depends: 1,3]
- [x] 6. Verify with **unity_verification_agent**: compile clean, play `MainMenu` (title/ribbon/buttons/How-to-Play card) then `Game` (banner, score chip, hearts, JUMP, win and lose panels), capture screenshots of both scenes and confirm no console errors. [depends: 4,5]

## Verify
- `check_compile_errors` returns no errors and both scripts log their theme application once at start.
- In Play mode on `MainMenu`: title + red ribbon + hero boy visible, PLAY orange, HOW TO PLAY brown, card opens with three numbered rows, GOT IT closes it, PLAY loads `Game`.
- In Play mode on `Game`: brown LEVEL banner + dark SCORE chip + 3 hearts top-right, orange JUMP and arrow buttons respond, clearing the garter raises the level text, losing all lives shows the "TRY AGAIN" panel and RETRY reloads the scene.
- Play-mode capture of both scenes matches the reference sheet's palette, corner radius and panel stacking.
