#!/usr/bin/env python3
"""
Format C# class properties so that:
- getter and setter are on separate lines,
- backing field is placed immediately after the property (no empty line),
- exactly one empty line exists between that field and the next property.

Default root directory: current directory.
"""

from __future__ import annotations

import argparse
import re
from pathlib import Path
from typing import Optional

PROPERTY_LINE_RE = re.compile(
		r"^(?P<indent>\s*)(?P<decl>(?:public|protected|internal|private)\s+[^\{;=]+?\s+[A-Za-z_]\w*)\s*\{(?P<body>.*)\}\s*$"
)
FIELD_LINE_RE = re.compile(r"^\s*private\s+[^;]+\s+(?P<field>_[A-Za-z_]\w*)\s*;\s*$")
CLASS_RE = re.compile(r"\b(?:public|internal)\s+(?:abstract\s+|sealed\s+)?(?:partial\s+)?class\b")
SKIP_DECL_RE = re.compile(r"\b(class|struct|interface|enum|delegate|event)\b")

GET_EXPR_RE = re.compile(r"\bget\s*=>\s*(?P<expr>[^;]+);", re.S)
SET_EXPR_RE = re.compile(r"\bset\s*=>\s*(?P<expr>[^;]+);", re.S)
GET_BLOCK_RE = re.compile(r"\bget\s*\{(?P<body>[^}]*)\}", re.S)
SET_BLOCK_RE = re.compile(r"\bset\s*\{(?P<body>[^}]*)\}", re.S)
PROPERTY_CLOSE_RE = re.compile(r"^\s*\}\s*$")
PROPERTY_DECL_START_RE = re.compile(r"^\s*(public|protected|internal|private)\s+")


def normalize_accessor_block(text: str) -> str:
		return " ".join(text.strip().split())


def extract_accessors(prop_body: str) -> tuple[Optional[str], Optional[str]]:
		get_acc = None
		set_acc = None

		m = GET_EXPR_RE.search(prop_body)
		if m:
				get_acc = f"get => {m.group('expr').strip()};"
		else:
				m = GET_BLOCK_RE.search(prop_body)
				if m:
						get_acc = f"get {{ {normalize_accessor_block(m.group('body'))} }}"

		m = SET_EXPR_RE.search(prop_body)
		if m:
				set_acc = f"set => {m.group('expr').strip()};"
		else:
				m = SET_BLOCK_RE.search(prop_body)
				if m:
						set_acc = f"set {{ {normalize_accessor_block(m.group('body'))} }}"

		return get_acc, set_acc


def extract_backing_field_name(prop_text: str) -> Optional[str]:
		# Prefer UpdateField(ref _Field, ...) pattern
		m = re.search(r"UpdateField\s*\(\s*ref\s*(?P<field>_[A-Za-z_]\w*)\s*,", prop_text)
		if m:
				return m.group("field")

		# Fallback: direct field access in getter
		m = re.search(r"get\s*=>\s*(?P<field>_[A-Za-z_]\w*)\s*;", prop_text)
		if m:
				return m.group("field")

		return None


def format_property(indent: str, declaration: str, get_acc: str, set_acc: str) -> list[str]:
		return [
				f"{indent}{declaration}\n",
				f"{indent}{{\n",
				f"{indent}  {get_acc}\n",
				f"{indent}  {set_acc}\n",
				f"{indent}}}\n",
		]


def normalize_property_field_spacing(lines: list[str]) -> list[str]:
		"""
		Normalize spacing so field is directly after property closing brace,
		and there is exactly one empty line after the field before next member.
		"""
		result: list[str] = []
		i = 0
		while i < len(lines):
				line = lines[i]

				# Remove blank lines between property close brace and directly following backing field.
				if PROPERTY_CLOSE_RE.match(line):
						result.append(line)
						j = i + 1
						while j < len(lines) and lines[j].strip() == "":
								j += 1
						if j < len(lines) and FIELD_LINE_RE.match(lines[j].rstrip("\r\n")):
								i = j
								continue
						i += 1
						continue

				# Ensure exactly one blank line after private backing field (unless end of class/file).
				if FIELD_LINE_RE.match(line.rstrip("\r\n")):
						result.append(line)
						j = i + 1
						while j < len(lines) and lines[j].strip() == "":
								j += 1
						if j < len(lines) and lines[j].strip() != "}":
								result.append("\n")
						i = j
						continue

				result.append(line)
				i += 1

		return result


def process_file(path: Path) -> tuple[int, int]:
		text = path.read_text(encoding="utf-8", errors="ignore")
		lines = text.splitlines(keepends=True)

		# Pre-index private field declarations by field name
		field_positions: dict[str, int] = {}
		for i, line in enumerate(lines):
				m = FIELD_LINE_RE.match(line.rstrip("\r\n"))
				if m:
						field_positions[m.group("field")] = i

		consumed_field_lines: set[int] = set()
		output: list[str] = []
		changed = 0
		checked = 0

		i = 0
		while i < len(lines):
				raw = lines[i]
				line = raw.rstrip("\r\n")

				if i in consumed_field_lines:
						i += 1
						continue

				m = PROPERTY_LINE_RE.match(line)
				if not m or SKIP_DECL_RE.search(line):
						output.append(raw)
						i += 1
						continue

				declaration = m.group("decl").strip()
				prop_body = m.group("body")
				checked += 1

				get_acc, set_acc = extract_accessors(prop_body)
				if not get_acc or not set_acc:
						output.append(raw)
						i += 1
						continue

				prop_text = line
				field_name = extract_backing_field_name(prop_text)

				formatted = format_property(m.group("indent"), declaration, get_acc, set_acc)
				output.extend(formatted)

				if field_name and field_name in field_positions:
						field_idx = field_positions[field_name]
						field_line = lines[field_idx]
						# Remove original empty lines surrounding the field in its old location.
						j = field_idx - 1
						while j >= 0 and lines[j].strip() == "":
								consumed_field_lines.add(j)
								j -= 1
						consumed_field_lines.add(field_idx)
						j = field_idx + 1
						while j < len(lines) and lines[j].strip() == "":
								consumed_field_lines.add(j)
								j += 1
						output.append(field_line)
						output.append("\n")
				changed += 1
				i += 1

		# Normalize property/field spacing even for already multiline properties.
		output = normalize_property_field_spacing(output)

		# Remove repeated blank lines added around converted properties
		compacted: list[str] = []
		for j, line in enumerate(output):
				if line == "\n" and compacted and compacted[-1] == "\n":
						continue
				compacted.append(line)

		new_text = "".join(compacted)
		if new_text != text:
				path.write_text(new_text, encoding="utf-8")
				if changed == 0:
						changed = 1

		return checked, changed


def discover_class_files(root: Path) -> list[Path]:
		files = sorted(root.rglob("*.cs"))
		result: list[Path] = []
		for f in files:
				try:
						txt = f.read_text(encoding="utf-8", errors="ignore")
				except Exception:
						continue
				if CLASS_RE.search(txt):
						result.append(f)
		return result


def main() -> None:
		parser = argparse.ArgumentParser()
		parser.add_argument("--root", default=".", help="Root directory to scan (default: current directory)")
		parser.add_argument("--file", default="", help="Single file relative to root (optional)")
		args = parser.parse_args()

		root = Path(args.root).resolve()
		if not root.exists():
				raise SystemExit(f"Root not found: {root}")

		if args.file:
				targets = [(root / args.file).resolve()]
		else:
				targets = discover_class_files(root)

		targets = [t for t in targets if t.exists() and t.suffix.lower() == ".cs"]
		if not targets:
				raise SystemExit("No C# files to process.")

		print(f"[START] Root: {root}")
		print(f"[START] Files: {len(targets)}")
		print("-" * 72)

		total_checked = 0
		total_changed = 0

		for idx, file_path in enumerate(targets, start=1):
				checked, changed = process_file(file_path)
				total_checked += checked
				total_changed += changed
				rel = file_path.relative_to(root) if file_path.is_relative_to(root) else file_path
				print(f"[{idx}/{len(targets)}] {rel} | properties checked: {checked} | changed: {changed}")

		print("-" * 72)
		print(f"[DONE] Properties checked: {total_checked}")
		print(f"[DONE] Properties changed: {total_changed}")


if __name__ == "__main__":
		main()
