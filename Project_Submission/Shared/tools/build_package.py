"""Build the Drive-style submission package (DOCX + XLSX + PPTX; PDFs are exported afterwards by Word/PowerPoint).

Source of truth: the Markdown documents in Project_Submission (content is transferred, not rewritten).
Layout follows the reference Drive folder (Week_13 of the November package): US Letter, university header,
"CHINESE GARTER | WEEK nn | page" footer, cover page (WEEK nn / title / assessment subtitle / identification
block / status line), "Project Identification" table, numbered sections, grey-header tables.

Usage:  python build_package.py <output_root>
Then:   powershell -File export_office_pdfs.ps1 <output_root>
"""
import csv
import os
import re
import shutil
import sys

from docx import Document
from docx.enum.section import WD_SECTION, WD_ORIENT
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_BREAK
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Inches, Pt, RGBColor, Emu
from openpyxl import Workbook
from openpyxl.styles import Alignment, Font, PatternFill
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.abspath(os.path.join(HERE, "..", ".."))           # Project_Submission
REPO = os.path.dirname(SRC)
SIGNATURE = os.path.join(SRC, "Shared", "Signature", "student_signature.jpg")

STUDENT = "Chris Angelo T. Cauilan"
STUDENT_NO = "23-11228"
COURSE = "MOBILE DEV 002 - Advanced Mobile Application Development"
INSTRUCTOR = "Jayson S. Nacorda, MIT"
HEADER = "UNIVERSITY OF LA SALETTE, INC.  |  COLLEGE OF INFORMATION TECHNOLOGY"
DEADLINES = {13: "Friday, October 30, 2026, 11:59 PM", 14: "Friday, November 6, 2026, 11:59 PM",
             15: "Friday, November 13, 2026, 11:59 PM", 16: "Friday, November 20, 2026, 11:59 PM",
             17: "Friday, November 27, 2026, 11:59 PM", 18: "Friday, December 4, 2026, 11:59 PM"}
BODY_FONT, HEAD_FONT, MONO_FONT = "Arial", "Calibri", "Consolas"
INK = RGBColor(0x1F, 0x1F, 0x1F)

# ---------------------------------------------------------------- manifest
# kind: report (cover page) | reflection | simple (title block, no cover)
DOCS = [
    dict(src="Week_13/SA5/Cauilan_ChrisAngelo_SA5.md", week=13, kind="report", code="SA5",
         title="Theme, Player, and Advanced Game-Integration Analysis",
         subtitle="SA5 - Individual Thematic Mobile Game Analysis",
         status="Analysis complete; read from the 1.0.0 source code, assets and Unity Play-mode logs of 2026-12-05."),
    dict(src="Week_13/PT5/Cauilan_ChrisAngelo_PT5.md", week=13, kind="report", code="PT5",
         title="Player Profile and Local Save Component",
         subtitle="PT5 - Practical Service Component Implementation and Verification",
         status="Implemented and verified in the Unity Editor (EditMode tests 30/30, Play mode). Not yet verified on a physical Android device."),
    dict(src="Week_13/Reflection/Cauilan_ChrisAngelo_Week13_Reflection.md", week=13, kind="reflection"),
    dict(src="Week_14/PT6/Cauilan_ChrisAngelo_PT6.md", week=14, kind="report", code="PT6",
         title="Cross-Platform Gameplay and Usability / Accessibility Evaluation",
         subtitle="PT6 - Mobile Gameplay, Player Evaluation, and Accessibility",
         status="INCOMPLETE: protocol, accessibility audit and editor layout evidence done; playtests with real testers PENDING."),
    dict(src="Week_14/Reflection/Cauilan_ChrisAngelo_Week14_Reflection.md", week=14, kind="reflection"),
    dict(src="Week_15/AS3_Testing/Cauilan_ChrisAngelo_AS3_Milestone.md", week=15, kind="report", code="AS3",
         title="Game Testing, Defect Correction, and Quality Evidence",
         subtitle="AS3 Milestone - Test Plan, Execution, Defect Log, Regression, and Acceptance",
         status="Executed in the Unity Editor (EditMode + Play mode). Android emulator launch FAILED (DEF-12); physical device tests NOT RUN."),
    dict(src="Week_15/Reflection/Cauilan_ChrisAngelo_Week15_Reflection.md", week=15, kind="reflection"),
    dict(src="Week_16/SA6/Cauilan_ChrisAngelo_SA6.md", week=16, kind="report", code="SA6",
         title="Mobile Game Profiling and Performance Resource Analysis",
         subtitle="SA6 - Controlled Performance Baseline, Bottleneck Analysis, and Optimization Priorities",
         status="PARTIAL: APK size measured and analysed; runtime profiling on an Android device PENDING."),
    dict(src="Week_16/AS3_Optimization/Cauilan_ChrisAngelo_AS3.md", week=16, kind="report", code="AS3",
         title="Testing, Optimization, and Evaluation Report",
         subtitle="AS3 - Consolidated Quality, Performance, Optimization, and Regression Report",
         status="INCOMPLETE: optimization before/after measurements PENDING (no device measurements exist yet)."),
    dict(src="Week_16/Reflection/Cauilan_ChrisAngelo_Week16_Reflection.md", week=16, kind="reflection"),
    dict(src="Week_17/PT7/Cauilan_ChrisAngelo_PT7.md", week=17, kind="report", code="PT7",
         title="Final Game Refinement and Release Candidate",
         subtitle="PT7 - Feature Freeze, Release Readiness, Documentation, and Evidence Index",
         status="Complete for release candidate 1.0.0; open items (device test, audio credit, final tag) are listed in the document."),
    dict(src="Week_17/Documentation/Cauilan_ChrisAngelo_Technical_Documentation.md", week=17, kind="report", code="PT7",
         title="Chinese Garter - Technical Documentation",
         subtitle="PT7 - System Overview, Architecture, Data, Implementation, Testing, and Release Notes",
         status="Complete for release 1.0.0 (describes the actual project)."),
    dict(src="Week_17/Documentation/Cauilan_ChrisAngelo_User_Guide.md", week=17, kind="report", code="PT7",
         title="Chinese Garter - User Guide",
         subtitle="PT7 - Installation, Objective, Controls, Gameplay, Recovery, and Troubleshooting",
         status="Complete for release 1.0.0."),
    dict(src="Week_17/Reflection/Cauilan_ChrisAngelo_Week17_Reflection.md", week=17, kind="reflection"),
    dict(src="Week_18/PA2/Cauilan_ChrisAngelo_PA2.md", week=18, kind="report", code="PA2",
         title="Final Practical Demonstration and Individual Defense",
         subtitle="PA2 - Final Game Package, Evidence Portfolio, Presentation, and Demonstration Plan",
         status="Package records complete; checklist items, signing, final tag and repository URL are for the student."),
    dict(src="Week_17/Documentation/Cauilan_ChrisAngelo_Technical_Documentation.md", week=18, kind="report", code="PA2",
         out="Week_18/Cauilan_ChrisAngelo_PA2_Technical_Report", pdf_only=True,
         title="Technical Report",
         subtitle="PA2 - Final Project Technical Documentation",
         status="Same content as the Week 17 Technical Documentation (editable DOCX in Week_17)."),
    dict(src="Week_17/Documentation/Cauilan_ChrisAngelo_User_Guide.md", week=18, kind="report", code="PA2",
         out="Week_18/Cauilan_ChrisAngelo_PA2_User_Guide", pdf_only=True,
         title="User Guide",
         subtitle="PA2 - Final Project User Guide",
         status="Same content as the Week 17 User Guide (editable DOCX in Week_17)."),
    dict(src="Week_18/PA2/Cauilan_ChrisAngelo_Originality_Declaration.md", week=18, kind="simple", code="PA2",
         label="ORIGINALITY DECLARATION", draft="UNSIGNED - to be read, corrected and signed by the student"),
    dict(src="Week_18/Evidence_Portfolio/Cauilan_ChrisAngelo_Evidence_Portfolio.md", week=18, kind="report", code="PA2",
         title="Evidence Portfolio",
         subtitle="PA2 - Final Demonstration and Defense Evidence Index (Weeks 13-18)",
         status="Every listed file exists in this package (checked 2026-12-05). Missing evidence is listed in the last section."),
    dict(src="Week_18/E3_Records/Cauilan_ChrisAngelo_E3_Technical_Evidence_Index.md", week=18, kind="simple", code="E3",
         label="E3 TECHNICAL EVIDENCE INDEX"),
    dict(src="Week_18/Presentation/Cauilan_ChrisAngelo_PA2_Presentation_Outline.md", week=18, kind="simple", code="PA2",
         label="PRESENTATION OUTLINE"),
    dict(src="Week_18/Reflection/Cauilan_ChrisAngelo_Week18_Reflection.md", week=18, kind="reflection"),
    dict(src="Shared/Cauilan_ChrisAngelo_AI_and_Third_Party_Disclosure.md", week=None, kind="simple",
         label="RESPONSIBLE AI AND THIRD-PARTY DISCLOSURE"),
    dict(src="Shared/Cauilan_ChrisAngelo_Submission_Inventory_and_Compliance.md", week=None, kind="simple",
         label="SUBMISSION INVENTORY AND COMPLIANCE"),
]


def out_base(d):
    if "out" in d:
        return d["out"]
    parts = d["src"].split("/")
    folder = parts[0]                                   # Week_nn or Shared
    return folder + "/" + os.path.splitext(parts[-1])[0]


# ---------------------------------------------------------------- path mapping master -> package
def map_master(rel):
    """Project_Submission-relative path -> package-relative path (or None if not part of the package)."""
    rel = rel.replace("\\", "/").rstrip("/")
    p = rel.split("/")
    if p[0].startswith("Week_"):
        wk = p[0]
        if len(p) == 1:
            return wk
        if p[1] == "Evidence":
            return "/".join([wk, "Evidence"] + p[2:])
        if p[1] == "Evidence_Portfolio":
            if len(p) == 2:
                return wk
            if p[-1].endswith(".md") or p[-1].endswith(".pdf"):
                return wk + "/" + os.path.splitext(p[-1])[0] + ".pdf"
            return "/".join([wk, "Evidence"] + p[2:])
        if p[1] in ("Release_Candidate", "Final_Build"):
            return "/".join(p)
        # assessment sub-folders (SA5, PT5, Reflection, AS3_Testing, PA2, ...)
        if len(p) == 2:
            return wk
        name = p[-1]
        if name.endswith(".md"):
            name = name[:-3] + ".pdf"
        return wk + "/" + name
    if p[0] == "Shared":
        if len(p) >= 2 and p[1] in ("Signature", "tools", "archive"):
            return None
        if p[-1].endswith(".md"):
            return "/".join(p[:-1] + [p[-1][:-3] + ".pdf"])
        return "/".join(p)
    if rel == "README.md":
        return "README.md"
    return None


def rewrite_path(token, src_md):
    """Rewrite a backticked path from the master layout to the package layout; leave others untouched."""
    t = token.strip()
    if not t or " " in t or t.startswith(("http", "cg.", "Assets/", "Packages/", "Build/", "Builds/")):
        return token
    md_dir = os.path.dirname(os.path.join(SRC, src_md))
    pkg_doc_dir = os.path.dirname(map_master(src_md) or "")
    cands = []
    if t.startswith(("../", "./")) or "/" not in t:
        cands.append(("rel", os.path.normpath(os.path.join(md_dir, t))))
    cands.append(("root", os.path.normpath(os.path.join(SRC, t))))
    for mode, absp in cands:
        if not os.path.exists(absp):
            continue
        relm = os.path.relpath(absp, SRC).replace("\\", "/")
        if relm.startswith(".."):
            continue
        mapped = map_master(relm)
        if mapped is None:
            return token
        if mode == "rel":
            r = os.path.relpath(os.path.join("PKG", mapped), os.path.join("PKG", pkg_doc_dir)).replace("\\", "/")
            if t.endswith("/") and not r.endswith("/"):
                r += "/"
            return r
        return mapped + ("/" if t.endswith("/") else "")
    return token


# ---------------------------------------------------------------- markdown parsing
def parse_blocks(text):
    lines = text.replace("\r\n", "\n").split("\n")
    blocks, i, n = [], 0, len(lines)
    while i < n:
        ln = lines[i]
        s = ln.strip()
        if s.startswith("<!--"):
            j = i
            while "-->" not in lines[j]:
                j += 1
            chunk = " ".join(lines[i:j + 1])
            if "SIGNATURE" in chunk:
                blocks.append(("signature",))
            i = j + 1
            continue
        if s.startswith("```"):
            j = i + 1
            code = []
            while j < n and not lines[j].strip().startswith("```"):
                code.append(lines[j]); j += 1
            blocks.append(("code", code)); i = j + 1
            continue
        if not s:
            i += 1; continue
        m = re.match(r"^(#{1,6})\s+(.*)$", s)
        if m:
            blocks.append(("h", len(m.group(1)), m.group(2).strip())); i += 1; continue
        m = re.match(r"^!\[([^\]]*)\]\(([^)]+)\)\s*$", s)
        if m:
            blocks.append(("img", m.group(1), m.group(2))); i += 1; continue
        if s.startswith("|"):
            rows = []
            while i < n and lines[i].strip().startswith("|"):
                rows.append(lines[i].strip()); i += 1
            cells = [split_row(r) for r in rows]
            # drop separator rows (|---|---|); keep empty header rows (| | |)
            cells = [c for c in cells if not (any(x.strip() for x in c)
                                              and all(re.fullmatch(r":?-{2,}:?", x.strip()) for x in c if x.strip()))]
            blocks.append(("table", cells))
            continue
        if s.startswith(">"):
            q, cur = [], []
            while i < n and lines[i].strip().startswith(">"):
                t = lines[i].strip()[1:].strip(); i += 1
                if t:
                    cur.append(t)
                elif cur:
                    q.append(" ".join(cur)); cur = []
            if cur:
                q.append(" ".join(cur))
            blocks.append(("quote", q)); continue
        if re.match(r"^(\s*)([-*]|\d+\.)\s+", ln):
            items = []
            while i < n:
                m = re.match(r"^(\s*)([-*]|\d+\.)\s+(.*)$", lines[i])
                if m:
                    items.append([len(m.group(1).replace("\t", "    ")), m.group(2), m.group(3)]); i += 1; continue
                if lines[i].strip() == "":
                    # a list continues after a blank line only if the next line is indented content or another item
                    if i + 1 < n and (re.match(r"^\s+\S", lines[i + 1]) or re.match(r"^([-*]|\d+\.)\s+", lines[i + 1])):
                        if re.match(r"^\s+\S", lines[i + 1]) and not re.match(r"^\s*([-*]|\d+\.)\s+", lines[i + 1]):
                            items.append([items[-1][0] + 3, "para", lines[i + 1].strip()]); i += 2; continue
                        i += 1; continue
                    break
                if re.match(r"^\s+\S", lines[i]) and items:
                    items[-1][2] += " " + lines[i].strip(); i += 1; continue
                break
            blocks.append(("list", items)); continue
        if s == "---":
            blocks.append(("hr",)); i += 1; continue
        para = [s]
        i += 1
        while i < n and lines[i].strip() and not re.match(r"^(#{1,6}\s|\||>|!\[|```|<!--|\s*([-*]|\d+\.)\s+)", lines[i]):
            para.append(lines[i].strip()); i += 1
        blocks.append(("p", para))
    return blocks


def split_row(r):
    r = r.strip()
    if r.startswith("|"):
        r = r[1:]
    if r.endswith("|"):
        r = r[:-1]
    out, cur, code = [], "", False
    for ch in r:
        if ch == "`":
            code = not code
        if ch == "|" and not code:
            out.append(cur.strip()); cur = ""
        else:
            cur += ch
    out.append(cur.strip())
    return out


INLINE = re.compile(r"(\*\*(.+?)\*\*|`([^`]+)`|\[([^\]]+)\]\(([^)]+)\)|(?<![\w*])\*(?!\s)(.+?)(?<!\s)\*(?!\w)|(?<![\w])_(?!\s)([^_]+?)(?<!\s)_(?![\w]))")


def inline_runs(text, src_md, bold=False, italic=False):
    """-> list of (text, bold, italic, code)."""
    text = text.replace("\\|", "|").replace("<br>", "\n")
    runs, pos = [], 0
    for m in INLINE.finditer(text):
        if m.start() > pos:
            runs.append((text[pos:m.start()], bold, italic, False))
        if m.group(2) is not None:
            runs += inline_runs(m.group(2), src_md, True, italic)
        elif m.group(3) is not None:
            runs.append((rewrite_path(m.group(3), src_md), bold, italic, True))
        elif m.group(4) is not None:
            runs += inline_runs(m.group(4), src_md, bold, italic)
        elif m.group(6) is not None:
            runs += inline_runs(m.group(6), src_md, bold, True)
        elif m.group(7) is not None:
            runs += inline_runs(m.group(7), src_md, bold, True)
        pos = m.end()
    if pos < len(text):
        runs.append((text[pos:], bold, italic, False))
    return [(t.replace("[ ]", "☐").replace("[x]", "☑"), b, it, c) for t, b, it, c in runs]


def plain(text, src_md=""):
    return "".join(t for t, *_ in inline_runs(text, src_md))


# ---------------------------------------------------------------- docx helpers
def set_cell_shading(cell, hex_fill):
    tcPr = cell._tc.get_or_add_tcPr()
    shd = OxmlElement("w:shd")
    shd.set(qn("w:val"), "clear"); shd.set(qn("w:color"), "auto"); shd.set(qn("w:fill"), hex_fill)
    tcPr.append(shd)


def para_shading(p, hex_fill, left_border=None):
    pPr = p._p.get_or_add_pPr()
    if left_border:
        bdr = OxmlElement("w:pBdr")
        lb = OxmlElement("w:left")
        lb.set(qn("w:val"), "single"); lb.set(qn("w:sz"), "18"); lb.set(qn("w:space"), "6"); lb.set(qn("w:color"), left_border)
        bdr.append(lb); pPr.append(bdr)
    shd = OxmlElement("w:shd")
    shd.set(qn("w:val"), "clear"); shd.set(qn("w:color"), "auto"); shd.set(qn("w:fill"), hex_fill)
    pPr.append(shd)


def add_field(run, instr):
    for tag, text in (("begin", None), ("instr", instr), ("separate", None), ("text", "1"), ("end", None)):
        if tag == "instr":
            el = OxmlElement("w:instrText"); el.set(qn("xml:space"), "preserve"); el.text = text
        elif tag == "text":
            el = OxmlElement("w:t"); el.text = text
        else:
            el = OxmlElement("w:fldChar"); el.set(qn("w:fldCharType"), tag)
        run._r.append(el)


def write_runs(p, runs, size=None, color=None):
    for text, b, it, code in runs:
        parts = text.split("\n")
        for k, part in enumerate(parts):
            r = p.add_run(part)
            if b:
                r.bold = True
            if it:
                r.italic = True
            if code:
                r.font.name = MONO_FONT
                r._r.get_or_add_rPr().get_or_add_rFonts().set(qn("w:hAnsi"), MONO_FONT)
                r.font.color.rgb = RGBColor(0x5A, 0x2E, 0x0E)
                if size:
                    r.font.size = Pt(size - 0.5)
            elif size:
                r.font.size = Pt(size)
            if color is not None and not code:
                r.font.color.rgb = color
            if k < len(parts) - 1:
                r.add_break()


def no_split_rows(table):
    for row in table.rows:
        trPr = row._tr.get_or_add_trPr()
        cs = OxmlElement("w:cantSplit"); cs.set(qn("w:val"), "true"); trPr.append(cs)


def repeat_header(row):
    trPr = row._tr.get_or_add_trPr()
    th = OxmlElement("w:tblHeader"); th.set(qn("w:val"), "true"); trPr.append(th)


def table_full_width(table):
    tblPr = table._tbl.tblPr
    w = tblPr.find(qn("w:tblW"))
    if w is None:
        w = OxmlElement("w:tblW"); tblPr.append(w)
    w.set(qn("w:type"), "pct"); w.set(qn("w:w"), "5000")


class DocBuilder:
    def __init__(self, meta):
        self.meta = meta
        self.doc = Document()
        st = self.doc.styles["Normal"]
        st.font.name = BODY_FONT
        st.element.rPr.rFonts.set(qn("w:eastAsia"), BODY_FONT)
        st.font.size = Pt(10)
        st.font.color.rgb = INK
        st.paragraph_format.space_after = Pt(5)
        st.paragraph_format.line_spacing = 1.12
        for lvl, size in ((1, 18), (2, 15), (3, 12.5), (4, 11)):
            hs = self.doc.styles[f"Heading {lvl}"]
            hs.font.name = HEAD_FONT
            hs.element.rPr.rFonts.set(qn("w:ascii"), HEAD_FONT); hs.element.rPr.rFonts.set(qn("w:hAnsi"), HEAD_FONT)
            hs.font.size = Pt(size); hs.font.bold = True; hs.font.italic = False
            hs.font.color.rgb = RGBColor(0, 0, 0)
            hs.paragraph_format.space_before = Pt(14 if lvl <= 2 else 10)
            hs.paragraph_format.space_after = Pt(4)
            hs.paragraph_format.keep_with_next = True
        sec = self.doc.sections[0]
        sec.page_width, sec.page_height = Inches(8.5), Inches(11)
        sec.left_margin = sec.right_margin = Inches(0.9)
        sec.top_margin = Inches(0.85); sec.bottom_margin = Inches(0.8)
        sec.header_distance = Inches(0.35); sec.footer_distance = Inches(0.35)
        self.text_width = sec.page_width - sec.left_margin - sec.right_margin
        hp = sec.header.paragraphs[0]
        hp.alignment = WD_ALIGN_PARAGRAPH.CENTER
        hr = hp.add_run(HEADER); hr.bold = True; hr.font.size = Pt(7.5); hr.font.name = BODY_FONT
        fp = sec.footer.paragraphs[0]
        fp.alignment = WD_ALIGN_PARAGRAPH.CENTER
        wk = meta.get("week")
        label = meta.get("footer") or ("CHINESE GARTER  |  " + (f"WEEK {wk}" if wk else "SHARED")
                                       + ("  REFLECTION" if meta["kind"] == "reflection" else "") + "  |  ")
        fr = fp.add_run(label); fr.font.size = Pt(7.5)
        pr = fp.add_run(); pr.font.size = Pt(7.5); add_field(pr, "PAGE")
        self.src = meta["src"]

    # -- building blocks
    def para(self, runs, align=None, size=None, space_after=None, italic=False, color=None, style=None):
        p = self.doc.add_paragraph(style=style)
        if align is not None:
            p.alignment = align
        if italic:
            runs = [(t, b, True, c) for t, b, _, c in runs]
        write_runs(p, runs, size=size, color=color)
        if space_after is not None:
            p.paragraph_format.space_after = Pt(space_after)
        return p

    def simple(self, text, **kw):
        return self.para([(text, kw.pop("bold", False), False, False)], **kw)

    def cover(self, m):
        d = self.doc
        for _ in range(2):
            d.add_paragraph()
        self.simple(f"WEEK {m['week']}", bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, size=13, space_after=10)
        p = self.simple(m["title"], bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, size=24, space_after=14)
        for r in p.runs:
            r.font.name = HEAD_FONT
        self.simple(m["subtitle"], bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, size=12, space_after=16)
        groups = [["Game: Chinese Garter", "Theme: Philippine Games and Sports"],
                  [f"Student: {STUDENT}", f"Student Number: {STUDENT_NO}", f"Course: {COURSE}", f"Instructor: {INSTRUCTOR}"],
                  ["Engine: Unity 6000.3.23f1 (URP 2D)", "Platform: Android (landscape)"],
                  [f"Assessment: {m['code']}", f"Deadline: {DEADLINES[m['week']]}"]]
        for g in groups:
            for k, line in enumerate(g):
                self.simple(line, align=WD_ALIGN_PARAGRAPH.CENTER, size=10, space_after=12 if k == len(g) - 1 else 1)
        self.simple(m["status"], align=WD_ALIGN_PARAGRAPH.CENTER, size=9.5, italic=True, space_after=0)
        d.add_paragraph().add_run().add_break(WD_BREAK.PAGE)

    def title_block(self, h1, m):
        wk = m.get("week")
        top = (f"WEEK {wk}  |  " if wk else "") + m.get("label", "")
        self.simple(top, bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, size=10, space_after=4)
        p = self.para(inline_runs(h1, self.src, bold=True), align=WD_ALIGN_PARAGRAPH.CENTER, size=19, space_after=4)
        for r in p.runs:
            r.font.name = HEAD_FONT
        self.simple(f"Chinese Garter  |  MOBILE DEV 002  |  {STUDENT}  |  {STUDENT_NO}", bold=True,
                    align=WD_ALIGN_PARAGRAPH.CENTER, size=9.5, space_after=10)

    def draft_banner(self, text):
        p = self.simple(text, bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, size=9.5,
                        color=RGBColor(0xB0, 0x1C, 0x1C), space_after=8)
        para_shading(p, "FBE9E7")

    def table(self, rows, header_override=None, key_value=False):
        ncol = max(len(r) for r in rows)
        rows = [r + [""] * (ncol - len(r)) for r in rows]
        if header_override:
            rows = [header_override] + rows[1:]
        t = self.doc.add_table(rows=len(rows), cols=ncol)
        t.style = "Table Grid"
        t.alignment = WD_TABLE_ALIGNMENT.CENTER
        table_full_width(t)
        size = 8.5 if ncol >= 4 else 9
        for ri, row in enumerate(rows):
            for ci, cell_text in enumerate(row):
                cell = t.cell(ri, ci)
                p = cell.paragraphs[0]
                p.paragraph_format.space_after = Pt(1)
                p.paragraph_format.line_spacing = 1.0
                runs = inline_runs(cell_text, self.src, bold=(ri == 0))
                write_runs(p, runs, size=size)
                if ri == 0:
                    set_cell_shading(cell, "D9D9D9")
                elif key_value and ci == 0:
                    set_cell_shading(cell, "F2F2F2")
        repeat_header(t.rows[0])
        no_split_rows(t)
        self.fix_widths(t, rows, size, key_value)
        self.doc.add_paragraph().paragraph_format.space_after = Pt(2)

    def col_metrics(self, rows, size):
        ncol = len(rows[0])
        char_w = size / 72.0 * 0.55                                # average Arial glyph width (inches)
        mins, prefs = [], []
        for c in range(ncol):
            col = [plain(r[c], self.src) for r in rows]
            tokens = [tok for cell in col for tok in re.split(r"[\s/_]+", cell) if tok]
            longest = max([len(tok) for tok in tokens] or [3])
            longest = max(longest, max(len(w) for w in re.split(r"\s+", col[0]) or [""]) * 1.1)   # bold header
            mn = longest * char_w + 0.16
            body = [len(x) for x in col[1:]] or [len(col[0])]
            pref = max(mn, (sum(body) / len(body)) * 0.6 * char_w + max(body) * 0.25 * char_w + 0.16)
            mins.append(mn); prefs.append(pref)
        return mins, prefs

    def needs_landscape(self, rows):
        ncol = max(len(r) for r in rows)
        if ncol < 6:
            return False
        rows = [r + [""] * (ncol - len(r)) for r in rows]
        mins, _ = self.col_metrics(rows, 8.5)
        return sum(mins) > 6.7

    def set_orientation(self, landscape):
        if landscape == self.landscape:
            return
        first = self.doc.sections[0]
        sec = self.doc.add_section(WD_SECTION.NEW_PAGE)
        sec.orientation = WD_ORIENT.LANDSCAPE if landscape else WD_ORIENT.PORTRAIT
        sec.page_width, sec.page_height = (Inches(11), Inches(8.5)) if landscape else (Inches(8.5), Inches(11))
        for a in ("left_margin", "right_margin", "top_margin", "bottom_margin", "header_distance", "footer_distance"):
            setattr(sec, a, getattr(first, a))
        self.text_width = sec.page_width - sec.left_margin - sec.right_margin
        self.landscape = landscape

    def fix_widths(self, t, rows, size, key_value):
        """Column widths from content: never narrower than the longest unbreakable word."""
        ncol = len(rows[0])
        total = self.text_width / 914400.0                         # inches
        mins, prefs = self.col_metrics(rows, size)
        if key_value and ncol == 2:
            prefs = [max(mins[0], 1.9), max(mins[1], total - 1.9)]
        if sum(mins) >= total:
            widths = [m * total / sum(mins) for m in mins]
        else:
            extra = total - sum(mins)
            grow = [p - m for p, m in zip(prefs, mins)]
            g = sum(grow)
            widths = [m + (extra * gr / g if g > 0 else extra / ncol) for m, gr in zip(mins, grow)]
        tblPr = t._tbl.tblPr
        lay = OxmlElement("w:tblLayout"); lay.set(qn("w:type"), "fixed"); tblPr.append(lay)
        w = tblPr.find(qn("w:tblW")); w.set(qn("w:type"), "dxa"); w.set(qn("w:w"), str(int(total * 1440)))
        grid = t._tbl.tblGrid
        for gc, wd in zip(grid.findall(qn("w:gridCol")), widths):
            gc.set(qn("w:w"), str(int(wd * 1440)))
        for row in t.rows:
            for cell, wd in zip(row.cells, widths):
                cell.width = Inches(wd)

    def image(self, path, alt):
        absp = os.path.normpath(os.path.join(SRC, os.path.dirname(self.src), path))
        if not os.path.exists(absp):
            raise FileNotFoundError(absp)
        w, h = Image.open(absp).size
        maxw, maxh = self.text_width, Inches(4.6)
        width = maxw
        if width * h / w > maxh:
            width = Emu(int(maxh * w / h))
        p = self.doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.keep_with_next = True
        p.add_run().add_picture(absp, width=width)
        self.images += 1
        return absp

    def signature(self):
        if os.path.exists(SIGNATURE):
            p = self.doc.add_paragraph()
            p.add_run().add_picture(SIGNATURE, width=Inches(1.9))
            p.paragraph_format.space_after = Pt(0)
            self.images += 1
        else:
            self.simple("______________________________")

    def code(self, lines):
        for k, ln in enumerate(lines):
            p = self.doc.add_paragraph()
            r = p.add_run(ln if ln else " ")
            r.font.name = MONO_FONT; r.font.size = Pt(8.5)
            r._r.get_or_add_rPr().get_or_add_rFonts().set(qn("w:hAnsi"), MONO_FONT)
            p.paragraph_format.space_after = Pt(0); p.paragraph_format.line_spacing = 1.0
            p.paragraph_format.left_indent = Inches(0.15)
            para_shading(p, "F3F3F3")
        self.doc.add_paragraph().paragraph_format.space_after = Pt(2)

    def lst(self, items):
        numbered_counter = {}
        for indent, marker, text in items:
            level = 0 if indent < 2 else (1 if indent < 6 else 2)
            if marker == "para":
                p = self.para(inline_runs(text, self.src))
                p.paragraph_format.left_indent = Inches(0.3 + 0.3 * max(level - 1, 0))
                continue
            if marker[0].isdigit():
                style = "List Number" if level == 0 else "List Number 2"
                p = self.doc.add_paragraph(style="List Bullet" if False else None)
                p.paragraph_format.left_indent = Inches(0.3 + 0.3 * level)
                p.paragraph_format.first_line_indent = Inches(-0.22)
                write_runs(p, [(marker + "\t", False, False, False)] + inline_runs(text, self.src))
                p.paragraph_format.tab_stops.add_tab_stop(Inches(0.3 + 0.3 * level))
            else:
                p = self.doc.add_paragraph()
                p.paragraph_format.left_indent = Inches(0.3 + 0.3 * level)
                p.paragraph_format.first_line_indent = Inches(-0.18)
                p.paragraph_format.tab_stops.add_tab_stop(Inches(0.3 + 0.3 * level))
                bullet = "•" if level == 0 else "–"
                write_runs(p, [(bullet + "\t", False, False, False)] + inline_runs(text, self.src))
            p.paragraph_format.space_after = Pt(2)
        self.doc.paragraphs[-1].paragraph_format.space_after = Pt(6)

    # -- whole document
    def build(self, md_text):
        m = self.meta
        self.images = 0
        blocks = parse_blocks(md_text)
        h1 = None
        if blocks and blocks[0][0] == "h" and blocks[0][1] == 1:
            h1 = blocks.pop(0)[2]
        if m["kind"] == "report":
            self.cover(m)
            if blocks and blocks[0][0] == "table" and not "".join(blocks[0][1][0]).strip():
                self.doc.add_heading("Project Identification", level=2)
                self.table(blocks.pop(0)[1], header_override=["Field", "Value"], key_value=True)
        elif m["kind"] == "reflection":
            wk = m["week"]
            p = self.simple(f"WEEK {wk} - SELF-ASSESSMENT AND REFLECTION", bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, size=18, space_after=4)
            for r in p.runs:
                r.font.name = HEAD_FONT
            self.simple(f"Chinese Garter  |  MOBILE DEV 002  |  {STUDENT}", bold=True, align=WD_ALIGN_PARAGRAPH.CENTER, size=10, space_after=8)
            self.draft_banner("DRAFT - the answers below are to be written by the student. Remove this line when complete.")
            if blocks and blocks[0][0] == "table":
                self.table(blocks.pop(0)[1], header_override=["Identification", "Details"], key_value=True)
        else:
            self.title_block(h1 or "", m)
            if m.get("draft"):
                self.draft_banner(m["draft"])
        pending_caption = False
        self.landscape = False
        land = [b[0] == "table" and self.needs_landscape(b[1]) for b in blocks]
        for j in range(len(blocks)):
            if blocks[j][0] == "table" and land[j]:
                k = j - 1
                while k >= 0 and k >= j - 2 and blocks[k][0] in ("h", "p"):
                    land[k] = True
                    if blocks[k][0] == "h":
                        break
                    k -= 1
        for bi, b in enumerate(blocks):
            kind = b[0]
            self.set_orientation(land[bi])
            if kind == "h":
                lvl = min(b[1], 4)
                hp = self.doc.add_heading(level=max(2, lvl) if m["kind"] != "reflection" else 3)
                write_runs(hp, inline_runs(b[2], self.src))
            elif kind == "p":
                text = " ".join(b[1])
                is_caption = pending_caption and text.startswith("*") and text.endswith("*")
                p = self.para(inline_runs(text, self.src), align=WD_ALIGN_PARAGRAPH.CENTER if is_caption else None,
                              size=8.5 if is_caption else None)
                if is_caption:
                    p.paragraph_format.space_after = Pt(10)
                pending_caption = False
                continue
            elif kind == "img":
                self.image(b[2], b[1])
                pending_caption = True
                continue
            elif kind == "table":
                self.table(b[1])
            elif kind == "quote":
                for k, q in enumerate(b[1]):
                    p = self.para(inline_runs(q, self.src), size=9.5)
                    p.paragraph_format.left_indent = Inches(0.15)
                    p.paragraph_format.space_after = Pt(0 if k < len(b[1]) - 1 else 8)
                    para_shading(p, "F5F0E6", left_border="B08A55")
            elif kind == "list":
                self.lst(b[1])
            elif kind == "code":
                self.code(b[1])
            elif kind == "signature":
                self.signature()
            elif kind == "hr":
                pass
            pending_caption = False
        return self.doc


# ---------------------------------------------------------------- xlsx from markdown tables
def md_tables_with_headings(md_text):
    blocks = parse_blocks(md_text)
    out, heading = [], "Table"
    for b in blocks:
        if b[0] == "h":
            heading = b[2]
        elif b[0] == "table":
            out.append((heading, b[1]))
    return out


def sheet_name(s, used):
    s = re.sub(r"[\[\]\*\?/\\:`]", "", s)
    s = re.sub(r"^\d+(\.\d+)*\.?\s*", "", s).strip() or "Sheet"
    s = s[:28]
    base, k = s, 2
    while s in used:
        s = f"{base[:25]}_{k}"; k += 1
    used.add(s)
    return s


def style_sheet(ws, widths=None):
    hdr_fill = PatternFill("solid", fgColor="D9D9D9")
    for c in ws[1]:
        c.font = Font(bold=True); c.fill = hdr_fill
        c.alignment = Alignment(wrap_text=True, vertical="top")
    for row in ws.iter_rows(min_row=2):
        for c in row:
            c.alignment = Alignment(wrap_text=True, vertical="top")
    ws.freeze_panes = "A2"
    for col in ws.columns:
        letter = col[0].column_letter
        longest = max((len(str(c.value)) if c.value is not None else 0) for c in col)
        ws.column_dimensions[letter].width = max(8, min(60, longest * 0.9 + 2))


def build_xlsx(path, md_sources, extra_sheets=(), note=None):
    wb = Workbook()
    ws0 = wb.active
    ws0.title = "README"
    ws0.append(["Item", "Value"])
    ws0.append(["Project", "Chinese Garter 1.0.0"])
    ws0.append(["Student", f"{STUDENT} ({STUDENT_NO})"])
    ws0.append(["Source", "; ".join(md_sources)])
    ws0.append(["Note", note or "Tables transferred unchanged from the source document(s); rows marked PENDING / NOT RUN were not executed."])
    style_sheet(ws0)
    used = {"README"}
    count = 0
    for src in md_sources:
        with open(os.path.join(SRC, src), encoding="utf-8") as f:
            md = f.read()
        for heading, rows in md_tables_with_headings(md):
            if not "".join(rows[0]).strip():
                rows = [["Field", "Value"]] + rows[1:]
            ws = wb.create_sheet(sheet_name(heading, used))
            for r in rows:
                ws.append([plain(c, src) for c in r])
            style_sheet(ws)
            count += 1
    for name, rows in extra_sheets:
        ws = wb.create_sheet(sheet_name(name, used))
        for r in rows:
            ws.append(r)
        style_sheet(ws)
        count += 1
    wb.save(path)
    return count


# ---------------------------------------------------------------- main
def copytree_files(src_dir, dst_dir, skip=()):
    os.makedirs(dst_dir, exist_ok=True)
    n = 0
    for name in sorted(os.listdir(src_dir)):
        s = os.path.join(src_dir, name)
        if os.path.isfile(s) and not name.endswith(".md") and name not in skip and not name.startswith("Cauilan_"):
            shutil.copy2(s, os.path.join(dst_dir, name)); n += 1
    return n


def main(out_root):
    os.makedirs(out_root, exist_ok=True)
    report = []
    # 1. documents
    for d in DOCS:
        with open(os.path.join(SRC, d["src"]), encoding="utf-8") as f:
            md = f.read()
        doc = DocBuilder(d).build(md)
        base = os.path.join(out_root, out_base(d).replace("/", os.sep))
        os.makedirs(os.path.dirname(base), exist_ok=True)
        docx_path = base + ".docx"
        if d.get("pdf_only"):
            docx_path = base + ".__pdfonly__.docx"
        doc.save(docx_path)
        report.append(("doc", os.path.relpath(docx_path, out_root)))
    # 2. evidence folders
    for wk in range(13, 19):
        w = f"Week_{wk}"
        ev = os.path.join(SRC, w, "Evidence")
        if os.path.isdir(ev):
            n = copytree_files(ev, os.path.join(out_root, w, "Evidence"))
            report.append(("evidence", f"{w}/Evidence ({n} files)"))
    n = copytree_files(os.path.join(SRC, "Week_18", "Evidence_Portfolio"), os.path.join(out_root, "Week_18", "Evidence"))
    report.append(("evidence", f"Week_18/Evidence ({n} files)"))
    for sub in ("Week_17/Release_Candidate", "Week_18/Final_Build"):
        d = os.path.join(out_root, sub.replace("/", os.sep))
        os.makedirs(d, exist_ok=True)
        for name in os.listdir(os.path.join(SRC, sub)):
            shutil.copy2(os.path.join(SRC, sub, name), os.path.join(d, name))
    dd = os.path.join(out_root, "Shared", "Diagrams")
    os.makedirs(dd, exist_ok=True)
    for name in os.listdir(os.path.join(SRC, "Shared", "Diagrams")):
        shutil.copy2(os.path.join(SRC, "Shared", "Diagrams", name), os.path.join(dd, name))
    shutil.copy2(os.path.join(REPO, "README.md"), os.path.join(out_root, "Shared", "README_Repository.md"))
    # 3. spreadsheets
    n = build_xlsx(os.path.join(out_root, "Week_14", "Cauilan_ChrisAngelo_PT6_Evaluation_Tables.xlsx"),
                   ["Week_14/PT6/Cauilan_ChrisAngelo_PT6.md"],
                   note="Protocol, observation sheet, accessibility audit and cross-platform tables from PT6. Playtest result rows are PENDING (no real sessions yet).")
    report.append(("xlsx", f"Week_14 PT6 tables ({n} sheets)"))
    n = build_xlsx(os.path.join(out_root, "Week_15", "Cauilan_ChrisAngelo_AS3_Test_Matrix_and_Defect_Log.xlsx"),
                   ["Week_15/AS3_Testing/Cauilan_ChrisAngelo_AS3_Milestone.md"],
                   note="All results come from the Unity Editor (EditMode / Play mode) unless the row says emulator. Physical-device rows are NOT RUN.")
    report.append(("xlsx", f"Week_15 AS3 matrix ({n} sheets)"))
    with open(os.path.join(SRC, "Week_16", "Evidence", "W16_apk_size_breakdown.csv"), encoding="utf-8") as f:
        size_rows = [r for r in csv.reader(f)]
    for r in size_rows[1:]:
        for k, v in enumerate(r):
            if re.fullmatch(r"-?\d+", v.strip()):
                r[k] = int(v)
            elif re.fullmatch(r"-?\d+\.\d+", v.strip()):
                r[k] = float(v)
    profiling = [["Run", "Device", "Scenario", "Avg FPS", "1% low FPS", "CPU main thread (ms)", "Memory (MB)", "Status"]] + \
                [[f"{ph}_run{k}", "", "", "", "", "", "", "PENDING - to be measured on an Android device"]
                 for ph in ("baseline", "after_OPT-01") for k in (1, 2, 3)]
    n = build_xlsx(os.path.join(out_root, "Week_16", "Cauilan_ChrisAngelo_SA6_Performance_Data.xlsx"),
                   ["Week_16/SA6/Cauilan_ChrisAngelo_SA6.md", "Week_16/AS3_Optimization/Cauilan_ChrisAngelo_AS3.md"],
                   extra_sheets=[("APK size breakdown (CSV)", size_rows), ("Device profiling (PENDING)", profiling)],
                   note="APK size figures are measured from the 1.0.0 APK. The device-profiling sheet is an empty run sheet: no device measurements exist yet.")
    report.append(("xlsx", f"Week_16 SA6 data ({n} sheets)"))
    n = build_xlsx(os.path.join(out_root, "Week_18", "Cauilan_ChrisAngelo_Evidence_Register.xlsx"),
                   ["Week_18/Evidence_Portfolio/Cauilan_ChrisAngelo_Evidence_Portfolio.md"],
                   note="Evidence register from the Evidence Portfolio. Paths point to the files in this package.")
    report.append(("xlsx", f"Week_18 evidence register ({n} sheets)"))
    for r in report:
        print(*r)


if __name__ == "__main__":
    main(sys.argv[1])
