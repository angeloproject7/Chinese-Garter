"""Editable PA2 presentation (PPTX) built from the PA2 presentation outline and the facts in the submission documents.

Slides contain facts and real evidence only: no speaker notes, no speaking script, no defense answers.
Items without real evidence (playtests, device profiling) are marked PENDING on the slide.
Usage: python build_presentation.py <output.pptx>
"""
import os
import sys

from pptx import Presentation
from pptx.chart.data import CategoryChartData
from pptx.dml.color import RGBColor
from pptx.enum.chart import XL_CHART_TYPE, XL_LABEL_POSITION
from pptx.enum.shapes import MSO_SHAPE
from pptx.enum.text import PP_ALIGN, MSO_ANCHOR
from pptx.util import Inches, Pt, Emu
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.abspath(os.path.join(HERE, "..", ".."))

CREAM = RGBColor(0xFB, 0xF4, 0xE4)
BROWN = RGBColor(0x5A, 0x3A, 0x22)
YELLOW = RGBColor(0xF6, 0xC3, 0x43)
RED = RGBColor(0xB0, 0x1C, 0x1C)
INK = RGBColor(0x2B, 0x22, 0x1A)
GREY = RGBColor(0x6B, 0x63, 0x5B)
FONT = "Calibri"

prs = Presentation()
prs.slide_width, prs.slide_height = Inches(13.333), Inches(7.5)
BLANK = prs.slide_layouts[6]
W, H = prs.slide_width, prs.slide_height


def ev(rel):
    p = os.path.join(SRC, rel)
    if not os.path.exists(p):
        raise FileNotFoundError(p)
    return p


def bg(slide, color=CREAM):
    f = slide.background.fill
    f.solid(); f.fore_color.rgb = color


def text(slide, x, y, w, h, paras, size=18, color=INK, bold=False, align=PP_ALIGN.LEFT, anchor=MSO_ANCHOR.TOP):
    tb = slide.shapes.add_textbox(x, y, w, h)
    tf = tb.text_frame
    tf.word_wrap = True
    tf.vertical_anchor = anchor
    tf.margin_left = tf.margin_right = Inches(0.05)
    if isinstance(paras, str):
        paras = [paras]
    for i, para in enumerate(paras):
        p = tf.paragraphs[0] if i == 0 else tf.add_paragraph()
        p.alignment = align
        segs = para if isinstance(para, list) else [(para, bold, color)]
        for seg in segs:
            t, b, c = (seg + (color,))[:3] if len(seg) == 2 else seg
            r = p.add_run(); r.text = t
            r.font.size = Pt(size); r.font.bold = b; r.font.color.rgb = c; r.font.name = FONT
    return tb


def bullets(slide, x, y, w, h, items, size=17):
    tb = slide.shapes.add_textbox(x, y, w, h)
    tf = tb.text_frame; tf.word_wrap = True
    for i, it in enumerate(items):
        p = tf.paragraphs[0] if i == 0 else tf.add_paragraph()
        level = 1 if it.startswith("  ") else 0
        t = it.strip()
        p.space_after = Pt(6)
        r0 = p.add_run(); r0.text = ("•  " if level == 0 else "      –  ")
        r0.font.size = Pt(size); r0.font.color.rgb = BROWN; r0.font.bold = True; r0.font.name = FONT
        warn = "PENDING" in t or t.startswith("Open")
        for k, seg in enumerate(t.split("**")):          # **bold** anywhere in the line
            if not seg:
                continue
            r = p.add_run(); r.text = seg; r.font.bold = (k % 2 == 1)
            r.font.size = Pt(size if level == 0 else size - 2); r.font.name = FONT
            r.font.color.rgb = RED if warn else INK
    return tb


def picture(slide, rel, x, y, maxw, maxh, caption=None):
    p = ev(rel)
    w, h = Image.open(p).size
    scale = min(maxw / w, maxh / h)
    pw, ph = int(w * scale), int(h * scale)
    px = x + (maxw - pw) // 2
    pic = slide.shapes.add_picture(p, px, y, pw, ph)
    pic.line.color.rgb = BROWN; pic.line.width = Pt(1.25)
    if caption:
        text(slide, x, y + ph + Inches(0.05), maxw, Inches(0.4), caption, size=11, color=GREY, align=PP_ALIGN.CENTER)
    return pic


def table(slide, x, y, w, rows, col_w=None, size=12, row_h=0.36):
    nr, nc = len(rows), len(rows[0])
    shape = slide.shapes.add_table(nr, nc, x, y, w, Inches(row_h * nr))
    t = shape.table
    if col_w:
        tot = sum(col_w)
        for i, cw in enumerate(col_w):
            t.columns[i].width = int(w * cw / tot)
    for r in range(nr):
        for c in range(nc):
            cell = t.cell(r, c)
            cell.margin_left = cell.margin_right = Inches(0.06)
            cell.margin_top = cell.margin_bottom = Inches(0.03)
            tf = cell.text_frame; tf.word_wrap = True
            p = tf.paragraphs[0]
            run = p.add_run(); run.text = rows[r][c]
            run.font.size = Pt(size); run.font.name = FONT
            run.font.bold = (r == 0)
            run.font.color.rgb = RGBColor(0xFF, 0xFF, 0xFF) if r == 0 else (RED if "PENDING" in rows[r][c] or rows[r][c].startswith("Open") else INK)
            cell.fill.solid()
            cell.fill.fore_color.rgb = BROWN if r == 0 else (RGBColor(0xFF, 0xFF, 0xFF) if r % 2 else RGBColor(0xF3, 0xE9, 0xD2))
    return shape


def slide(title, n, subtitle=None):
    s = prs.slides.add_slide(BLANK)
    bg(s)
    bar = s.shapes.add_shape(MSO_SHAPE.RECTANGLE, 0, 0, W, Inches(1.05))
    bar.fill.solid(); bar.fill.fore_color.rgb = BROWN; bar.line.fill.background()
    acc = s.shapes.add_shape(MSO_SHAPE.RECTANGLE, 0, Inches(1.05), W, Inches(0.07))
    acc.fill.solid(); acc.fill.fore_color.rgb = YELLOW; acc.line.fill.background()
    text(s, Inches(0.5), Inches(0.12), Inches(11.6), Inches(0.85), title, size=30, color=YELLOW, bold=True, anchor=MSO_ANCHOR.MIDDLE)
    text(s, Inches(12.0), Inches(0.12), Inches(1.0), Inches(0.85), f"{n}/12", size=14, color=CREAM, align=PP_ALIGN.RIGHT, anchor=MSO_ANCHOR.MIDDLE)
    if subtitle:
        text(s, Inches(0.5), Inches(1.2), Inches(12.3), Inches(0.45), subtitle, size=15, color=GREY)
    text(s, Inches(0.5), Inches(7.05), Inches(12.3), Inches(0.35),
         "Chinese Garter 1.0.0  |  PA2  |  Chris Angelo T. Cauilan (23-11228)  |  MOBILE DEV 002", size=10, color=GREY)
    return s


# 1 Title -------------------------------------------------------------------------------------------
s = prs.slides.add_slide(BLANK)
bg(s, BROWN)
picture(s, "Week_17/Evidence/W17_E01_final_main_menu.jpg", Inches(6.55), Inches(1.25), Inches(6.35), Inches(4.6))
text(s, Inches(0.6), Inches(1.3), Inches(5.8), Inches(1.2), "CHINESE GARTER", size=48, color=YELLOW, bold=True)
text(s, Inches(0.6), Inches(2.45), Inches(5.8), Inches(0.6), "A 2D landscape Android game based on the Filipino playground game", size=18, color=CREAM)
text(s, Inches(0.6), Inches(3.4), Inches(5.8), Inches(2.6), [
    [("Theme: ", True, YELLOW), ("Philippine Games and Sports", False, CREAM)],
    [("Student: ", True, YELLOW), ("Chris Angelo T. Cauilan (23-11228)", False, CREAM)],
    [("Course: ", True, YELLOW), ("MOBILE DEV 002 – Advanced Mobile Application Development", False, CREAM)],
    [("Instructor: ", True, YELLOW), ("Jayson S. Nacorda, MIT", False, CREAM)],
    [("Build: ", True, YELLOW), ("1.0.0 (versionCode 1), Unity 6000.3.23f1, Android", False, CREAM)],
], size=16)
text(s, Inches(6.55), Inches(6.0), Inches(6.35), Inches(0.4), "Main menu, release 1.0.0 (W17_E01, Unity Play mode capture)", size=11, color=CREAM, align=PP_ALIGN.CENTER)
text(s, Inches(0.6), Inches(6.7), Inches(12), Inches(0.4), "PA2 – Final Practical Demonstration  |  Week 18", size=13, color=YELLOW)

# 2 Theme -------------------------------------------------------------------------------------------
s = slide("Selected theme and why it fits", 2, "Each real playground element became a game rule (SA5 §1)")
table(s, Inches(0.5), Inches(1.75), Inches(12.3), [
    ["Real playground element", "Game mechanic in Chinese Garter"],
    ["Two \"holders\" stretch the garter", "Two NPC holders; their arms track the band ends every frame"],
    ["The band is raised after each clear", "CONTINUE → the holders raise the band to the next level (~0.9 s)"],
    ["Holders bounce the band", "Upward sway: the player has to time the jump"],
    ["Running start (buwelo)", "Run-up momentum adds up to +0.35 jump height (RUN-UP meter)"],
    ["Higher bands need moves", "SCISSOR, CARTWHEEL and SIRKO unlock by band height"],
    ["Touching the garter = out", "One verdict per jump; a hit costs one of three hearts"],
    ["Friends react", "Holders cheer, celebrate, look concerned, raise the band"],
], col_w=[4, 7], size=15, row_h=0.55)

# 3 Target player -----------------------------------------------------------------------------------
s = slide("Target player and intended experience", 3, "Design assumptions from SA5 §2 – to be checked by real playtests (PT6)")
bullets(s, Inches(0.5), Inches(1.8), Inches(6.6), Inches(5), [
    "**Players: **Filipino children and teenagers (about 8–16), adults who played it at school, casual mobile players",
    "**Context: **short sessions (one run about 1–3 minutes), phone held sideways, one thumb per side",
    "**Motivation: **cultural familiarity, mastery (timing, run-up, moves), beating one's own best score",
    "**Experience: **short, cheerful, nostalgic; tension rises with every level",
    "**Goal: **clear all five levels without losing three hearts",
])
picture(s, "Week_14/Evidence/W14_E04_how_to_play.jpg", Inches(7.3), Inches(1.85), Inches(5.6), Inches(4.4),
        caption="HOW TO PLAY card (W14_E04)")

# 4 Core mechanics ----------------------------------------------------------------------------------
s = slide("Core mechanics and gameplay loop", 4)
picture(s, "Week_13/Evidence/W13_D_gameplay_loop.png", Inches(0.4), Inches(1.35), Inches(6.2), Inches(5.2),
        caption="Gameplay loop (W13_D_gameplay_loop)")
picture(s, "Week_15/Evidence/W15_E04_cartwheel_level3.jpg", Inches(6.9), Inches(1.35), Inches(3.0), Inches(2.0))
picture(s, "Week_15/Evidence/W15_E06_sirko_level5.jpg", Inches(10.05), Inches(1.35), Inches(3.0), Inches(2.0))
text(s, Inches(6.9), Inches(3.1), Inches(6.15), Inches(0.35), "CARTWHEEL at level 3 (W15_E04)  ·  SIRKO at level 5 (W15_E06)", size=11, color=GREY, align=PP_ALIGN.CENTER)
bullets(s, Inches(6.9), Inches(3.55), Inches(6.15), Inches(3.4), [
    "**Joystick** (left) to walk and build a run-up",
    "**JUMP** – normal jump; **SCISSOR** +0.10 (from level 1)",
    "**CARTWHEEL** +0.20 (level 3, needs a run-up) and **SIRKO** +0.30 (level 5, needs a full run-up): own movement path",
    "Clear → +100, NICE JUMP, CONTINUE; hit → −1 heart (OUCH)",
], size=15)

# 5 Five levels -------------------------------------------------------------------------------------
s = slide("Five-level progression", 5, "Values from Normal.asset and the game's own log (SA5 §1)")
table(s, Inches(0.5), Inches(1.75), Inches(12.3), [
    ["Level", "Band centre (y)", "Band top, % of hero height", "Extra sway (up)", "Moves available", "Intended playground tier (design)"],
    ["1", "0.65", "57 %", "+0.60", "JUMP, SCISSOR", "EASY – ankle and knee"],
    ["2", "0.78", "60 %", "+0.65", "JUMP, SCISSOR", "NORMAL – waist and hip"],
    ["3", "0.91", "63 %", "+0.70", "+ CARTWHEEL", "HARD – chest and shoulder"],
    ["4", "1.04", "67 %", "+0.75", "+ CARTWHEEL", "VERY HARD – head"],
    ["5", "1.17", "70 %", "+0.80", "+ SIRKO", "EXTREME – \"mother/father\" jump"],
], col_w=[1, 2, 2.6, 1.8, 2.4, 3.6], size=15, row_h=0.5)
bullets(s, Inches(0.5), Inches(5.0), Inches(12.3), Inches(1.9), [
    "Every level is clearable at the band's lowest point (margins +0.77 … +0.25)",
    "Known limitation: the in-game heights do not follow the named tiers; the HUD shows LEVEL n OF 5 (SA5 §1)",
], size=16)

# 6 Architecture -----------------------------------------------------------------------------------
s = slide("Architecture", 6, "Two scenes; rules in GameManager and the detector/physics scripts; UI only reads state")
picture(s, "Week_17/Evidence/W17_D_architecture_overview.png", Inches(0.5), Inches(1.75), Inches(12.3), Inches(5.1),
        caption=None)

# 7 Player data and security ------------------------------------------------------------------------
s = slide("Player data, service and security", 7, "PT5: offline local profile (PlayerPrefs cg.profile.v1)")
picture(s, "Week_13/Evidence/W13_D_player_data_flow.png", Inches(0.4), Inches(1.75), Inches(6.6), Inches(4.6),
        caption="Player data flow (W13_D_player_data_flow)")
bullets(s, Inches(7.25), Inches(1.75), Inches(5.7), Inches(5.2), [
    "Stores only a nickname and game statistics on the device; no account, no network call",
    "Name validation: 1–16 characters, letters, numbers, space, - _ . ; rich-text tags refused",
    "Corrupted data: backed up, new default profile, message shown (W13_E05)",
    "RESET PROFILE with confirmation; no secrets or keys in the repository",
    "EditMode tests: 30 passed, 0 failed (2026-12-05)",
], size=16)

# 8 Usability and accessibility ---------------------------------------------------------------------
s = slide("Usability and accessibility", 8, "PT6 developer self-audit A1–A13 (not a test with real users)")
picture(s, "Week_14/Evidence/W14_B02_BEFORE_portrait_game_2026-12-04.jpg", Inches(0.5), Inches(1.75), Inches(2.4), Inches(3.6),
        caption="Before: portrait (W14_B02)")
picture(s, "Week_14/Evidence/W14_E05_game_hud_1920x1080.jpg", Inches(3.15), Inches(1.75), Inches(5.0), Inches(3.6),
        caption="After: landscape HUD (W14_E05)")
bullets(s, Inches(8.45), Inches(1.75), Inches(4.5), Inches(5.2), [
    "**Pass: **touch targets, not colour-only, sound optional, volume, pause, screen sizes",
    "**Partly: **text size (Credits small), timing pressure, motion",
    "**Not supported: **screen reader",
    "Real playtest findings: PENDING – no sessions with real testers yet",
], size=15)

# 9 Testing and defects -----------------------------------------------------------------------------
s = slide("Testing and defects", 9, "AS3 §10 – Unity Editor results unless stated; physical phone NOT tested")
table(s, Inches(0.5), Inches(1.75), Inches(7.6), [
    ["Suite", "Executed", "Passed", "Failed"],
    ["EditMode tests", "30", "30", "0"],
    ["Play-mode technique tests", "8", "8", "0"],
    ["Functional FT-01…25", "25", "25", "0"],
    ["Negative NT-01…12", "11", "10", "1 (NT-10)"],
    ["Boundary BT-01…08", "7", "7", "0"],
    ["Android DV-01…04 (emulator)", "4", "3", "DV-04 blocked"],
], col_w=[4, 1.4, 1.4, 1.8], size=14, row_h=0.48)
bullets(s, Inches(8.4), Inches(1.75), Inches(4.55), Inches(5.2), [
    "12 defects logged; DEF-01 … DEF-11 fixed and retested",
    "Open: DEF-12 – on the x86_64 emulator the app stops responding before the menu; needs a physical ARM64 phone",
    "Open: OBS-01 – Credits text very small",
], size=15)

# 10 Performance ------------------------------------------------------------------------------------
s = slide("Performance", 10, "SA6 §10 – APK size measured (51,509,787 bytes); runtime profiling on a phone PENDING")
cd = CategoryChartData()
cats = ["libil2cpp.so", "libunity.so", "Other Unity data", "Scene + shared assets", "IL2CPP metadata",
        "globalgamemanagers", "classes.dex", "Unity Resources", "Other native libs", "Android res/"]
vals = [40.9, 18.6, 9.3, 7.5, 6.8, 5.6, 5.6, 2.2, 1.4, 1.2]
cd.categories = list(reversed(cats))
cd.add_series("Share of APK (%)", list(reversed(vals)))
gf = s.shapes.add_chart(XL_CHART_TYPE.BAR_CLUSTERED, Inches(0.5), Inches(1.75), Inches(7.6), Inches(5.1), cd)
ch = gf.chart
ch.has_legend = False
ch.plots[0].has_data_labels = True
dl = ch.plots[0].data_labels; dl.number_format = '0.0"%"'; dl.number_format_is_linked = False
dl.position = XL_LABEL_POSITION.OUTSIDE_END; dl.font.size = Pt(12)
ch.series[0].format.fill.solid(); ch.series[0].format.fill.fore_color.rgb = BROWN
ch.category_axis.tick_labels.font.size = Pt(12)
ch.value_axis.visible = False
ch.value_axis.has_major_gridlines = False
bullets(s, Inches(8.4), Inches(1.75), Inches(4.55), Inches(5.2), [
    "**B1: **code size – IL2CPP code + metadata = 47.7 % of the APK",
    "**B2: **unused Purchasing / Analytics SDKs add BILLING and INTERNET permissions",
    "**Recommended: **OPT-01 remove unused packages; OPT-02 stripping level",
    "Device profiler capture (FPS, CPU, memory): PENDING",
    "Optimization before/after: PENDING",
], size=15)

# 11 Limitations ------------------------------------------------------------------------------------
s = slide("Limitations and next steps", 11, "Technical Report §14")
bullets(s, Inches(0.5), Inches(1.75), Inches(12.3), Inches(5.2), [
    "Gameplay on a physical Android phone not verified yet; emulator launch stopped responding (DEF-12)",
    "Debug-signed APK – not for store publication",
    "INTERNET / BILLING / ACCESS_NETWORK_STATE permissions from unused Unity packages",
    "Named height tiers (ankle … head, mother/father jump) not implemented",
    "No timing assist, reduce-motion option or screen-reader support; Credits text small",
    "Moves use whole-body poses; Run reuses the Idle art",
    "Audio source and licence not confirmed yet",
], size=17)

# 12 Live demo ---------------------------------------------------------------------------------------
s = slide("Live demonstration", 12, "Order of the demo (PA2 §9 checklist)")
bullets(s, Inches(0.5), Inches(1.75), Inches(6.4), Inches(5.2), [
    "Submitted APK – SHA-256 9d3ab362…d64d",
    "Launcher name and icon; landscape",
    "HOW TO PLAY card",
    "Level 1 jump → NICE JUMP → CONTINUE → band rises",
    "Run-up meter, CARTWHEEL (level 3+), SIRKO (level 5)",
    "Deliberate hit → OUCH; game over → RETRY",
    "Pause, Settings volumes, CREDITS",
    "PLAYER card: blank-name error, save a name, best score",
], size=16)
picture(s, "Week_15/Evidence/W15_E07_you_win_after_level5.jpg", Inches(7.2), Inches(1.85), Inches(5.7), Inches(4.4),
        caption="YOU WIN after level 5 (W15_E07, Unity Play mode)")

out = sys.argv[1]
os.makedirs(os.path.dirname(out), exist_ok=True)
prs.save(out)
print("saved", out, len(prs.slides), "slides")
