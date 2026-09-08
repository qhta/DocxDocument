#!/usr/bin/env python3
"""
Add [DataMember] to properties that have one of:
- [OpenXmlProperty(...)]
- [OpenXmlElement(...)]
- [OpenXmlUpdateData(...)]
- [OpenXmlLoadData(...)]
and do not already have [DataMember].

Default root directory is the current directory.
"""

from __future__ import annotations

import argparse
import re
from pathlib import Path

TARGET_ATTR_RE = re.compile(
		r"\[\s*(?:[A-Za-z_]\w*\.)*(OpenXmlProperty|OpenXmlElement|OpenXmlUpdateData|OpenXmlLoadData)(?:Attribute)?\b",
		re.IGNORECASE,
)
DATAMEMBER_RE = re.compile(
		r"\[\s*(?:[A-Za-z_]\w*\.)*DataMember(?:Attribute)?\b",
		re.IGNORECASE,
)
ACCESS_RE = re.compile(r"^\s*(public|internal|protected|private)\b")
SKIP_DECL_RE = re.compile(r"\b(class|struct|interface|enum|delegate|event)\b")


def is_property_declaration(lines: list[str], index: int) -> bool:
		line = lines[index]
		if not ACCESS_RE.search(line):
				return False
		if SKIP_DECL_RE.search(line):
				return False
		if "(" in line:
				return False
		if ";" in line and "{" not in line:
				return False

		window = "".join(lines[index : min(index + 12, len(lines))])
		if "{" not in window:
				return False

		return bool(re.search(r"\bget\b|\bset\b|\binit\b", window))


def get_attribute_block_start(lines: list[str], prop_line: int) -> int | None:
		i = prop_line - 1
		if i < 0:
				return None

		if not lines[i].strip().startswith("["):
				return None

		while i >= 0 and lines[i].strip().startswith("[") and lines[i].strip().endswith("]"):
				i -= 1

		return i + 1


def process_file(file_path: Path) -> tuple[int, int]:
		text = file_path.read_text(encoding="utf-8", errors="ignore")
		lines = text.splitlines(keepends=True)

		added = 0
		candidates = 0
		i = 0
		while i < len(lines):
				if not is_property_declaration(lines, i):
						i += 1
						continue

				attr_start = get_attribute_block_start(lines, i)
				if attr_start is None:
						i += 1
						continue

				attrs_block = "".join(lines[attr_start:i])
				if not TARGET_ATTR_RE.search(attrs_block):
						i += 1
						continue

				candidates += 1

				if DATAMEMBER_RE.search(attrs_block):
						i += 1
						continue

				indent_match = re.match(r"^(\s*)", lines[attr_start])
				indent = indent_match.group(1) if indent_match else ""
				lines.insert(attr_start, f"{indent}[DataMember]\n")
				added += 1
				i += 1  # skip the inserted line

		if added > 0:
				file_path.write_text("".join(lines), encoding="utf-8")

		return added, candidates


def main() -> None:
		parser = argparse.ArgumentParser()
		parser.add_argument(
				"--root",
				default=".",
				help="Root directory to scan (default: current directory)",
		)
		args = parser.parse_args()

		root = Path(args.root).resolve()
		if not root.exists():
				raise SystemExit(f"Root path not found: {root}")

		cs_files = sorted(root.rglob("*.cs"))
		total_files = len(cs_files)
		if total_files == 0:
				raise SystemExit("No .cs files found.")

		print(f"[START] Scanning: {root}")
		print(f"[START] C# files: {total_files}")
		print("-" * 72)

		total_added = 0
		total_candidates = 0
		touched_files = 0

		for idx, file_path in enumerate(cs_files, start=1):
				try:
						added, candidates = process_file(file_path)
				except Exception as ex:
						print(f"[{idx}/{total_files}] ERROR {file_path}: {ex}")
						continue

				total_added += added
				total_candidates += candidates
				if added > 0:
						touched_files += 1

				rel = file_path.relative_to(root)
				print(f"[{idx}/{total_files}] {rel} | candidates: {candidates} | added: {added}")

		print("-" * 72)
		print(f"[DONE] Candidates checked : {total_candidates}")
		print(f"[DONE] DataMember added  : {total_added}")
		print(f"[DONE] Files changed     : {touched_files}")


if __name__ == "__main__":
		main()
