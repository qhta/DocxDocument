#!/usr/bin/env python3
"""
Scan DocumentModel.InOpenXml for properties where:
- getter simply returns a backing field
- setter calls UpdateField(ref <same backing field>, value)

Examples matched:
    public T? Prop { get => _Prop; set => UpdateField(ref _Prop, value); }
    public T? Prop
    {
        get { return _Prop; }
        set { UpdateField(ref _Prop, value); }
    }
"""

from __future__ import annotations
import argparse
import re
from pathlib import Path
from collections import defaultdict

# Class declarations (public/internal + optional partial/abstract/sealed)
CLASS_RE = re.compile(
    r'\b(?:public|internal)\s+'
    r'(?:abstract\s+|sealed\s+)?'
    r'(?:partial\s+)?class\s+([A-Za-z_]\w*(?:<[^>{}]+>)?)'
)

# Public property with inline body: public Type Name { ... }
# Excludes methods by requiring no '(' before '{'
PROPERTY_RE = re.compile(
    r'\bpublic\s+'
    r'(?!\s*(?:partial\s+|abstract\s+|sealed\s+)*(?:class|struct|interface|enum)\b)'
    r'[^:;{}()\n]+\s+([A-Za-z_]\w*)\s*'
    r'\{(?P<body>[^{}]*(?:\{[^{}]*\}[^{}]*)*)\}',
    re.DOTALL
)

GET_EXPR_RE = re.compile(r'\bget\s*=>\s*(_[A-Za-z_]\w*)\s*;')
GET_BLOCK_RE = re.compile(r'\bget\s*\{\s*return\s+(_[A-Za-z_]\w*)\s*;\s*\}', re.DOTALL)

SET_EXPR_RE = re.compile(r'\bset\s*=>\s*UpdateField\s*\(\s*ref\s*(_[A-Za-z_]\w*)\s*,\s*value\s*\)\s*;')
SET_BLOCK_RE = re.compile(r'\bset\s*\{\s*UpdateField\s*\(\s*ref\s*(_[A-Za-z_]\w*)\s*,\s*value\s*\)\s*;\s*\}', re.DOTALL)


def nearest_class_name(class_spans: list[tuple[int, str]], pos: int) -> str:
    name = "<no class found>"
    for start, cls in class_spans:
        if start <= pos:
            name = cls
        else:
            break
    return name


def extract_matching_properties(text: str) -> list[tuple[str, str]]:
    class_spans = [(m.start(), m.group(1)) for m in CLASS_RE.finditer(text)]
    hits: list[tuple[str, str]] = []

    for pm in PROPERTY_RE.finditer(text):
        prop_name = pm.group(1)
        body = pm.group("body")

        g1 = GET_EXPR_RE.search(body)
        g2 = GET_BLOCK_RE.search(body)
        getter_field = (g1 or g2).group(1) if (g1 or g2) else None

        s1 = SET_EXPR_RE.search(body)
        s2 = SET_BLOCK_RE.search(body)
        setter_field = (s1 or s2).group(1) if (s1 or s2) else None

        if getter_field and setter_field and getter_field == setter_field:
            cls = nearest_class_name(class_spans, pm.start())
            hits.append((cls, prop_name))

    return hits


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument(
        "root",
        nargs="?",
        default="",
        help="Root folder to scan (default: current directory)",
    )
    parser.add_argument(
        "--output",
        default="updatefield_getter_field_report.txt",
        help="Output report file path",
    )
    args = parser.parse_args()

    root = Path(args.root).resolve()
    if not root.exists():
        raise SystemExit(f"Path not found: {root}")

    files = sorted(root.rglob("*.cs"))
    total = len(files)
    if total == 0:
        raise SystemExit("No .cs files found.")

    grouped: dict[str, set[str]] = defaultdict(set)
    total_hits = 0

    print(f"Scanning: {root}")
    print(f"Files found: {total}")
    print("-" * 70)

    for i, file_path in enumerate(files, start=1):
        try:
            text = file_path.read_text(encoding="utf-8", errors="ignore")
        except Exception as ex:
            print(f"[{i:4}/{total}] SKIP {file_path.name}: {ex}")
            continue

        matches = extract_matching_properties(text)
        for cls, prop in matches:
            grouped[f"{cls} ({file_path.relative_to(root)})"].add(prop)
            total_hits += 1

        pct = (i / total) * 100
        print(f"[{i:4}/{total}] {pct:6.2f}% | {file_path.name:45} | hits: {len(matches)}")

    print("-" * 70)
    print(f"Done. Total matching properties: {total_hits}")
    print(f"Classes with matches: {len(grouped)}")

    lines: list[str] = []
    for class_key in sorted(grouped):
        props = ", ".join(sorted(grouped[class_key]))
        lines.append(f"{class_key}\n  - {props}\n")

    out_path = Path(args.output).resolve()
    out_path.write_text("\n".join(lines), encoding="utf-8")
    print(f"Report written to: {out_path}")


if __name__ == "__main__":
    main()