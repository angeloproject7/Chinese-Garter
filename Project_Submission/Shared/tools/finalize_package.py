"""Write the package README + file inventory (XLSX) and zip the package.

Usage: python finalize_package.py <package_root>
"""
import hashlib
import os
import sys
import zipfile

from openpyxl import Workbook
from openpyxl.styles import Alignment, Font, PatternFill

ROOT = sys.argv[1].rstrip("/\\")
NAME = os.path.basename(ROOT)
APK_SHA = "9d3ab3622447940dcb3a1fcd280e3cda0219c92a5012dbec1986ce101d4ed64d"

FORMATS = {".docx": "DOCX (editable)", ".pdf": "PDF (submission)", ".pptx": "PPTX (editable)", ".xlsx": "XLSX",
           ".csv": "CSV", ".jpg": "JPG (screenshot)", ".png": "PNG", ".txt": "TXT (log / record)", ".md": "Markdown",
           ".apk": "APK (Android build)", ".py": "Python (diagram source)"}


def status(rel):
    n = os.path.basename(rel)
    if "_Reflection" in n:
        return "DRAFT - prompts and signature image in place; answers and date to be written by the student"
    if "Originality_Declaration" in n:
        return "UNSIGNED - to be read, corrected and signed by the student"
    if "_PT6" in n:
        return "INCOMPLETE - protocol and accessibility audit done; real playtests PENDING"
    if n.startswith("Cauilan_ChrisAngelo_SA6"):
        return "PARTIAL - APK size measured; device profiling PENDING (profiling sheet empty)"
    if rel.startswith("Week_16") and n.startswith("Cauilan_ChrisAngelo_AS3"):
        return "INCOMPLETE - optimization before/after measurements PENDING"
    if "_AS3_Milestone" in n or "AS3_Test_Matrix" in n:
        return "Complete for the Unity Editor; physical-device tests NOT RUN, emulator launch failed (DEF-12)"
    if "PA2_Presentation." in n:
        return "Complete from available evidence; playtest findings and device profiling shown as PENDING; no speaker notes"
    if "Presentation_Outline" in n:
        return "Complete (outline)"
    if n.endswith(".apk"):
        return "Release build 1.0.0 (debug-signed); SHA-256 checked"
    if n.endswith(".sha256.txt") or n.endswith("build_result.txt"):
        return "Record (real)"
    if "/Evidence/" in rel.replace("\\", "/"):
        if "BEFORE" in n:
            return "Real capture (before the landscape redesign, 2026-12-04)"
        return "Real capture / log / diagram from the project (see Evidence Portfolio)"
    if "Diagrams" in rel:
        return "Diagram generated from the project structure"
    if n == "README_Repository.md":
        return "Complete (repository README)"
    if "Inventory" in n:
        return "Complete"
    return "Complete"


def sha256(p):
    h = hashlib.sha256()
    with open(p, "rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


# --- verify APKs
for sub in ("Week_17/Release_Candidate/Cauilan_ChrisAngelo_PT7.apk", "Week_18/Final_Build/Cauilan_ChrisAngelo_PA2.apk"):
    got = sha256(os.path.join(ROOT, sub))
    assert got == APK_SHA, (sub, got)

README = f"""# Chinese Garter – MAD2 Weeks 13–18 Submission Package

| | |
|---|---|
| Student | Chris Angelo T. Cauilan (23-11228) |
| Course / instructor | MOBILE DEV 002 – Advanced Mobile Application Development / Jayson S. Nacorda, MIT |
| Game | Chinese Garter 1.0.0 – Philippine Games and Sports – Android, landscape |
| Final APK | `Week_18/Final_Build/Cauilan_ChrisAngelo_PA2.apk`, 51,509,787 bytes, SHA-256 `{APK_SHA}` |
| Package built | 2026-12-05 from the project documents and real evidence. Not uploaded to Google Drive. |

## Layout (follows the reference Drive folder `Week_13`)

The reference has the week's documents at the top of each `Week_nn` folder and an `Evidence/` subfolder. Documents use
the reference presentation: US Letter, university header, "CHINESE GARTER | WEEK nn | page" footer, a cover page with
the assessment title, a Project Identification table and numbered sections.

| Folder | Contents |
|---|---|
| `Week_13/` | SA5, PT5, Week 13 reflection (DOCX + PDF); `Evidence/` screenshots, diagrams, session log |
| `Week_14/` | PT6 (DOCX + PDF), PT6 tables (XLSX), reflection; `Evidence/` layouts and BEFORE captures |
| `Week_15/` | AS3 Milestone (DOCX + PDF), test matrix and defect log (XLSX), reflection; `Evidence/` screens and test logs |
| `Week_16/` | SA6, AS3 Optimization (DOCX + PDF), performance data (XLSX), reflection; `Evidence/` APK size CSV |
| `Week_17/` | PT7, Technical Documentation, User Guide (DOCX + PDF), reflection; `Evidence/`; `Release_Candidate/` APK + SHA-256 + build record |
| `Week_18/` | PA2, Evidence Portfolio, E3 evidence index, originality declaration, presentation outline (DOCX + PDF); PA2 Technical Report and User Guide (PDF; editable DOCX in Week_17); presentation (PPTX + PDF); evidence register (XLSX); reflection; `Evidence/`; `Final_Build/` APK + SHA-256 |
| `Shared/` | AI and third-party disclosure, submission inventory and compliance (DOCX + PDF), package inventory (XLSX), repository README, `Diagrams/` |

## Naming

The reference names files `SA5_ChineseGarter_Week13.pdf`. The module brief requires `Lastname_Firstname_AssessmentCode`
and `Lastname_Firstname_Week##_Reflection.pdf`, so this package keeps `Cauilan_ChrisAngelo_<Assessment>`. **Naming
conflict reported, not guessed:** rename the files if your instructor wants the reference pattern.

## Status

- Results are from the Unity Editor (EditMode tests and Play mode) unless a file says "emulator". **No physical Android
  phone test, playtest with real testers, device profiling or optimization measurement exists yet**; those parts are
  marked PENDING or NOT RUN.
- The reflections contain the official prompts, your signature image and a blank date. The answers must be written by you.
- The originality declaration is not signed.
- No MP4 recording exists, so none is included.

The file-by-file inventory with format, folder and status is in `Shared/Cauilan_ChrisAngelo_Package_Inventory.xlsx`.
"""
with open(os.path.join(ROOT, "README.md"), "w", encoding="utf-8") as f:
    f.write(README)

# --- inventory
rows = []
for dp, dn, fn in os.walk(ROOT):
    dn.sort()
    for n in sorted(fn):
        p = os.path.join(dp, n)
        rel = os.path.relpath(p, ROOT).replace("\\", "/")
        if rel == "Shared/Cauilan_ChrisAngelo_Package_Inventory.xlsx":
            continue
        ext = os.path.splitext(n)[1].lower()
        rows.append([os.path.dirname(rel) or ".", n, FORMATS.get(ext, ext), os.path.getsize(p), status(rel)])
rows.append(["Shared", "Cauilan_ChrisAngelo_Package_Inventory.xlsx", "XLSX", 0, "This inventory"])
wb = Workbook()
ws = wb.active
ws.title = "Inventory"
ws.append(["Folder", "File", "Format", "Size (bytes)", "Status"])
for r in rows:
    ws.append(r)
for c in ws[1]:
    c.font = Font(bold=True); c.fill = PatternFill("solid", fgColor="D9D9D9")
for row in ws.iter_rows(min_row=2):
    for c in row:
        c.alignment = Alignment(wrap_text=True, vertical="top")
for col, w in zip("ABCDE", (34, 62, 20, 14, 90)):
    ws.column_dimensions[col].width = w
ws.freeze_panes = "A2"
ws.auto_filter.ref = f"A1:E{len(rows) + 1}"
inv = os.path.join(ROOT, "Shared", "Cauilan_ChrisAngelo_Package_Inventory.xlsx")
wb.save(inv)
for r in rows:
    if r[1] == "Cauilan_ChrisAngelo_Package_Inventory.xlsx":
        r[3] = os.path.getsize(inv)

# --- zip
zpath = ROOT + ".zip"
with zipfile.ZipFile(zpath, "w", zipfile.ZIP_DEFLATED) as z:
    for dp, dn, fn in os.walk(ROOT):
        for n in fn:
            p = os.path.join(dp, n)
            z.write(p, os.path.join(NAME, os.path.relpath(p, ROOT)))
with zipfile.ZipFile(zpath) as z:
    bad = z.testzip()
    count = len(z.namelist())
print(f"files={len(rows)} zip={zpath} entries={count} size={os.path.getsize(zpath)} testzip={bad}")
by = {}
for r in rows:
    by[r[2]] = by.get(r[2], 0) + 1
print(by)
