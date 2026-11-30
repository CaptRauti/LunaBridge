#!/usr/bin/env python
# -*- coding: utf-8 -*-
"""Markdown -> druckfertiges HTML fuer die PDF-Erzeugung (build-docs.ps1).

Warum HTML und nicht direkt PDF: das eigentliche Rendern macht der Chromium-Drucker
(Edge/Chrome --print-to-pdf). Der versteht CSS-Seitenumbrueche, Tabellen und Umlaute
zuverlaessig - und ist auf jedem Windows-Rechner schon da. Dieses Skript liefert nur
das HTML dafuer, damit die Doku-Quelle EINE Datei bleibt (die .md im Repo).

Aufruf:  python packaging/md2html.py <eingabe.md> <ausgabe.html> [Titel]
"""
import html
import os
import re
import sys

try:
    import markdown
except ImportError:  # pragma: no cover - Hinweis statt Traceback
    sys.exit('python-markdown fehlt. Installieren mit:  pip install markdown')

CSS = """
@page { size: A4; margin: 18mm 16mm 20mm 16mm; }
html { font-size: 10.5pt; }
body { font-family: "Segoe UI", "Segoe UI Variable Text", system-ui, sans-serif;
       color: #1a1a1a; line-height: 1.45; margin: 0; }
h1 { font-size: 21pt; margin: 0 0 2mm 0; border-bottom: 2px solid #2563eb; padding-bottom: 2mm; }
h2 { font-size: 14pt; margin: 7mm 0 2mm 0; border-bottom: 1px solid #d4d4d8; padding-bottom: 1mm;
     page-break-after: avoid; }
h3 { font-size: 11.5pt; margin: 5mm 0 1.5mm 0; page-break-after: avoid; }
h1 + p, h2 + p, h3 + p { margin-top: 1mm; }
p, li { orphans: 3; widows: 3; }
p { margin: 1.6mm 0; }
a { color: #1d4ed8; text-decoration: none; word-break: break-word; }
code { font-family: "Cascadia Mono", Consolas, monospace; font-size: 9pt;
       background: #f4f4f5; padding: 0.3mm 1mm; border-radius: 2px; }
pre { background: #f4f4f5; border: 1px solid #e4e4e7; border-left: 3px solid #2563eb;
      padding: 2mm 3mm; font-size: 8.6pt; line-height: 1.35; white-space: pre-wrap;
      page-break-inside: avoid; }
pre code { background: none; padding: 0; font-size: 8.6pt; }
table { border-collapse: collapse; width: 100%; margin: 2mm 0 3mm 0; font-size: 9.3pt; }
th, td { border: 1px solid #d4d4d8; padding: 1.2mm 2mm; text-align: left; vertical-align: top; }
th { background: #eff3fb; }
tr { page-break-inside: avoid; }
blockquote { margin: 2mm 0; padding: 1.5mm 3mm; background: #fffbeb;
             border-left: 3px solid #f59e0b; page-break-inside: avoid; }
blockquote p { margin: 0.8mm 0; }
hr { border: 0; border-top: 1px solid #e4e4e7; margin: 5mm 0; }
nav.toc { background: #fafafa; border: 1px solid #e4e4e7; padding: 2mm 5mm; margin: 0 0 5mm 0; }
nav.toc > ul { margin: 1mm 0; padding-left: 4mm; }
nav.toc ul { list-style: none; }
nav.toc li { margin: 0.6mm 0; font-size: 9.5pt; }
nav.toc a { color: #1a1a1a; }
img { max-width: 100%; }
"""


def build(md_path: str, out_path: str, title: str) -> None:
    with open(md_path, encoding='utf-8') as fh:
        text = fh.read()

    # Inhaltsverzeichnis fuer den Ausdruck: die .md bleibt ohne, damit die
    # GitHub-Seite ihr eigenes, klickbares Verzeichnis behaelt.
    if '[TOC]' not in text:
        parts = re.split(r'^(##\s)', text, maxsplit=1, flags=re.M)
        if len(parts) == 3:
            text = parts[0] + '[TOC]\n\n' + parts[1] + parts[2]

    body = markdown.markdown(
        text,
        extensions=['extra', 'sane_lists', 'toc', 'admonition'],
        extension_configs={'toc': {'title': 'Inhalt', 'toc_depth': '2-3'}},
        output_format='html5',
    )

    doc = f"""<!DOCTYPE html>
<html lang="{'de' if 'BEDIENUNG' in os.path.basename(md_path).upper() else 'en'}">
<head>
<meta charset="utf-8">
<title>{html.escape(title)}</title>
<style>{CSS}</style>
</head>
<body>
{body}
</body>
</html>
"""
    with open(out_path, 'w', encoding='utf-8') as fh:
        fh.write(doc)
    print(f'HTML geschrieben: {out_path} ({len(doc)} Zeichen)')


if __name__ == '__main__':
    if len(sys.argv) < 3:
        sys.exit(__doc__)
    build(sys.argv[1], sys.argv[2], sys.argv[3] if len(sys.argv) > 3 else 'LunaBridge')
