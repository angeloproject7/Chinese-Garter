"""Builds the submission PDFs from the Markdown sources in Project_Submission.

    pip install pymupdf markdown pillow
    python Project_Submission/Shared/tools/build_pdfs.py            # all documents
    python Project_Submission/Shared/tools/build_pdfs.py Week_13     # only files under Week_13

Rules:
- Every `Cauilan_ChrisAngelo_*.md` under Project_Submission becomes a PDF with the same name next to it.
- Images use paths relative to the Markdown file (e.g. ../Evidence/W13_E01_main_menu.jpg).
- `<!-- ALSO: Week_18/PA2/Some_Name.pdf -->` writes an extra copy of the PDF (path relative to Project_Submission).
- Reflections: the marker `<!-- SIGNATURE -->` is replaced by the student's own signature image
  (Shared/Signature/student_signature.jpg, kept out of git) when that file exists; otherwise by a blank line.
  While the text still contains a "[Write" placeholder, every page is stamped "DRAFT - answers not written yet".
- After writing, each PDF is reopened and its page count and text are checked.
"""
import os, re, sys, glob, shutil
import markdown
import pymupdf

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
SIG = os.path.join(ROOT, 'Shared', 'Signature', 'student_signature.jpg')
HEADER = 'UNIVERSITY OF LA SALETTE, INC.  |  COLLEGE OF INFORMATION TECHNOLOGY  |  MOBILE DEV 002'
CSS = """
* { font-family: sans-serif; }
body { font-size: 10pt; line-height: 1.35; color: #222; }
h1 { font-size: 17pt; color: #5A2D0C; margin: 0 0 6px 0; }
h2 { font-size: 13pt; color: #7A3E12; margin: 14px 0 4px 0; border-bottom: 1px solid #C9A97A; }
h3 { font-size: 11pt; color: #333; margin: 10px 0 3px 0; }
p { margin: 3px 0 5px 0; }
table { border-collapse: collapse; width: 100%; margin: 4px 0 8px 0; }
th { background-color: #F3E6CF; font-weight: bold; }
th, td { border: 1px solid #9A8466; padding: 2px 4px; font-size: 8.5pt; vertical-align: top; }
code { font-family: monospace; font-size: 8.5pt; color: #4A2A10; }
pre { font-family: monospace; font-size: 8pt; background-color: #F6F2EA; padding: 4px; }
blockquote { margin: 4px 0 6px 10px; padding-left: 6px; color: #444; border-left: 3px solid #C9A97A; }
img { width: 100%; }
li { margin: 1px 0; }
"""
A4 = pymupdf.paper_rect('a4')
CONTENT = A4 + (48, 58, -48, -50)


def to_html(md_text, md_dir):
    def fix(m):
        alt, src = m.group(1), m.group(2)
        if re.match(r'^[a-z]+:', src):
            return m.group(0)
        rel = os.path.relpath(os.path.normpath(os.path.join(md_dir, src)), ROOT).replace(os.sep, '/')
        return '![%s](%s)' % (alt, rel)
    md_text = re.sub(r'!\[([^\]]*)\]\(([^)]+)\)', fix, md_text)
    if '<!-- SIGNATURE -->' in md_text:
        if os.path.exists(SIG):
            sig = os.path.relpath(SIG, ROOT).replace(os.sep, '/')
            md_text = md_text.replace('<!-- SIGNATURE -->', '<img src="%s" style="width:190px"/>' % sig)
        else:
            md_text = md_text.replace('<!-- SIGNATURE -->', '[signature image not provided]')
    # a list directly under a paragraph line needs a blank line in Markdown
    lines, prev = [], ''
    for line in md_text.split('\n'):
        is_item = re.match(r'^\s*([-*]|\d+\.)\s', line) is not None
        prev_item = re.match(r'^\s*([-*]|\d+\.)\s', prev) is not None
        if is_item and prev.strip() and not prev_item and not prev.lstrip().startswith(('|', '>', '#')):
            lines.append('')
        lines.append(line)
        prev = line
    md_text = '\n'.join(lines)
    html = markdown.markdown(md_text, extensions=['tables', 'fenced_code', 'sane_lists'])
    # long identifiers in <code> may break after . / _ (zero-width space), so tables stay on the page
    html = re.sub(r'<code>(.*?)</code>',
                  lambda m: '<code>' + re.sub(r'([./_])', '\\1\u200b', m.group(1)) + '</code>', html)
    # images inside paragraphs: keep a sensible width; signature keeps its own width
    html = html.replace('<img alt=', '<img style="width:100%" alt=')
    return '<html><body>' + html + '</body></html>'


def build(md_path):
    text = open(md_path, encoding='utf-8').read()
    out = md_path[:-3] + '.pdf'
    story = pymupdf.Story(html=to_html(text, os.path.dirname(md_path)), user_css=CSS,
                          archive=pymupdf.Archive(ROOT))
    writer = pymupdf.DocumentWriter(out)
    more = True
    while more:
        dev = writer.begin_page(A4)
        more, _ = story.place(CONTENT)
        story.draw(dev)
        writer.end_page()
    writer.close()

    draft = '[Write' in text
    title = os.path.basename(out)
    doc = pymupdf.open(out)
    for i, page in enumerate(doc, 1):
        page.insert_text((48, 34), HEADER, fontsize=7.5, color=(0.35, 0.25, 0.15))
        page.draw_line((48, 40), (A4.width - 48, 40), color=(0.7, 0.6, 0.45), width=0.6)
        page.insert_text((48, A4.height - 26), 'Chinese Garter  |  ' + title, fontsize=7, color=(0.4, 0.4, 0.4))
        page.insert_text((A4.width - 110, A4.height - 26), 'Page %d of %d' % (i, doc.page_count), fontsize=7, color=(0.4, 0.4, 0.4))
        if draft:
            page.insert_text((A4.width - 260, 52), 'DRAFT - answers not written yet', fontsize=9, color=(0.75, 0.1, 0.1))
    doc.saveIncr()
    doc.close()

    # reopen and check
    doc = pymupdf.open(out)
    pages = doc.page_count
    chars = sum(len(p.get_text()) for p in doc)
    imgs = sum(len(p.get_images()) for p in doc)
    doc.close()
    for extra in re.findall(r'<!-- ALSO: ([^ ]+) -->', text):
        dst = os.path.join(ROOT, extra)
        os.makedirs(os.path.dirname(dst), exist_ok=True)
        shutil.copyfile(out, dst)
    return out, pages, chars, imgs, draft


if __name__ == '__main__':
    only = sys.argv[1] if len(sys.argv) > 1 else ''
    files = sorted(glob.glob(os.path.join(ROOT, '**', 'Cauilan_ChrisAngelo_*.md'), recursive=True))
    for f in files:
        rel = os.path.relpath(f, ROOT).replace(os.sep, '/')
        if only and not rel.startswith(only):
            continue
        out, pages, chars, imgs, draft = build(f)
        print('%-78s pages=%-3d chars=%-6d images=%-3d %s' % (os.path.relpath(out, ROOT), pages, chars, imgs, 'DRAFT' if draft else ''))
