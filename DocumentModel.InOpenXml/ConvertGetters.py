#!/usr/bin/env python3
"""
Replace property getters that directly return backing fields with GetProperty/GetElement calls,
when the property has OpenXmlProperty/OpenXmlElement attribute.

Rules:
- Only convert getters that are exactly direct field returns.
- [OpenXmlProperty("Literal")] => get => GetProperty(ref _Field, GetBackstageElement(), "Literal");
- [OpenXmlProperty(nameof(Type.Member))] => get => GetProperty(ref _Field, GetBackstageElement()?.Member);
- [OpenXmlElement(typeof(OpenXmlType))] => get => GetElement<ModelType, OpenXmlType>(ref _Field, GetBackstageElement());
"""

from __future__ import annotations

import argparse
import re
from pathlib import Path
from typing import Optional

PROP_DECL_RE = re.compile(r"^\s*public\s+(?P<type>.+?)\s+(?P<name>[A-Za-z_]\w*)\s*(?:\{|$)")
ATTR_OPENXML_PROP_RE = re.compile(r"\[\s*(?:[A-Za-z_]\w*\.)*OpenXmlProperty\s*\((?P<arg>[^\)]*\)|(?P<arg2>.*))\s*\]\s*$")
ATTR_OPENXML_ELEM_RE = re.compile(r"\[\s*(?:[A-Za-z_]\w*\.)*OpenXmlElement\s*\(\s*typeof\s*\(\s*(?P<otype>[A-Za-z_][\w\.]*)\s*\)\s*\)\s*\]\s*$")
GET_EXPR_RE = re.compile(r"^(?P<indent>\s*)get\s*=>\s*(?P<field>_[A-Za-z_]\w*)\s*;\s*$")
GET_BLOCK_START_RE = re.compile(r"^\s*get\s*\{\s*$")
GET_BLOCK_ONE_LINE_RE = re.compile(r"^(?P<indent>\s*)get\s*\{\s*return\s+(?P<field>_[A-Za-z_]\w*)\s*;\s*\}\s*$")
GET_BLOCK_RETURN_RE = re.compile(r"^(?P<indent>\s*)return\s+(?P<field>_[A-Za-z_]\w*)\s*;\s*$")
INLINE_GET_EXPR_RE = re.compile(r"get\s*=>\s*(?P<field>_[A-Za-z_]\w*)\s*;")
INLINE_GET_BLOCK_RE = re.compile(r"get\s*\{\s*return\s+(?P<field>_[A-Za-z_]\w*)\s*;\s*\}")

NAMEOF_RE = re.compile(r"nameof\s*\(\s*(?P<expr>[^\)]+)\s*\)")
LITERAL_RE = re.compile(r'"(?P<text>[^"\\]*(?:\\.[^"\\]*)*)"')

SKIP_DECL_RE = re.compile(r"\b(class|struct|interface|enum|record|delegate)\b")


def clean_model_type(type_text: str) -> str:
		t = type_text.strip()
		for token in ["virtual", "override", "abstract", "sealed", "new", "required", "static"]:
				t = re.sub(rf"\b{token}\b", "", t).strip()
		return re.sub(r"\s+", " ", t)


def find_attr_block_start(lines: list[str], decl_idx: int) -> Optional[int]:
		i = decl_idx - 1
		if i < 0 or not lines[i].strip().startswith("["):
				return None
		while i >= 0 and lines[i].strip().startswith("[") and lines[i].strip().endswith("]"):
				i -= 1
		return i + 1


def parse_openxml_info(attrs_lines: list[str]) -> tuple[Optional[tuple[str, str]], Optional[str]]:
		"""
		Returns:
			("property", accessorExprOrLiteral) or ("property-literal", literal)
			("element", openXmlType)
		"""
		prop_info: Optional[tuple[str, str]] = None
		elem_type: Optional[str] = None

		for line in attrs_lines:
				m_elem = ATTR_OPENXML_ELEM_RE.search(line.strip())
				if m_elem:
						elem_type = m_elem.group("otype").strip()

				m_prop = re.search(r"\[\s*(?:[A-Za-z_]\w*\.)*OpenXmlProperty\s*\((?P<arg>.+)\)\s*\]\s*$", line.strip())
				if m_prop:
						arg = m_prop.group("arg").strip()
						m_lit = LITERAL_RE.fullmatch(arg)
						if m_lit:
								prop_info = ("property-literal", m_lit.group("text"))
								continue
						m_nameof = NAMEOF_RE.fullmatch(arg)
						if m_nameof:
								expr = m_nameof.group("expr").strip()
								member = expr.split(".")[-1].strip()
								prop_info = ("property", member)
								continue

		return prop_info, elem_type


def find_property_block_end(lines: list[str], start_idx: int) -> Optional[int]:
		depth = 0
		started = False
		for i in range(start_idx, len(lines)):
				depth += lines[i].count("{")
				if lines[i].count("{") > 0:
						started = True
				depth -= lines[i].count("}")
				if started and depth == 0:
						return i
		return None


def replace_getter_in_block(lines: list[str], block_start: int, block_end: int, replacement_getter_line: str, getter_field: str) -> bool:
		replacement_expr = replacement_getter_line.strip()
		for i in range(block_start, block_end + 1):
				# One-line property declaration form: public T P { get => _Field; set => ...; }
				if INLINE_GET_EXPR_RE.search(lines[i]) and re.search(rf"get\s*=>\s*{re.escape(getter_field)}\s*;", lines[i]):
						lines[i] = re.sub(rf"get\s*=>\s*{re.escape(getter_field)}\s*;", replacement_expr, lines[i], count=1)
						return True

				# One-line getter block form embedded in declaration: get { return _Field; }
				if INLINE_GET_BLOCK_RE.search(lines[i]) and re.search(rf"get\s*\{{\s*return\s*{re.escape(getter_field)}\s*;\s*\}}", lines[i]):
						lines[i] = re.sub(rf"get\s*\{{\s*return\s*{re.escape(getter_field)}\s*;\s*\}}", replacement_expr, lines[i], count=1)
						return True

				m_expr = GET_EXPR_RE.match(lines[i])
				if m_expr:
						lines[i] = replacement_getter_line
						return True

				m_one = GET_BLOCK_ONE_LINE_RE.match(lines[i])
				if m_one:
						lines[i] = replacement_getter_line
						return True

				if GET_BLOCK_START_RE.match(lines[i]):
						if i + 2 <= block_end and GET_BLOCK_RETURN_RE.match(lines[i + 1]) and re.match(r"^\s*\}\s*$", lines[i + 2]):
								lines[i : i + 3] = [replacement_getter_line]
								return True
		return False


def process_file(file_path: Path) -> tuple[int, int, int]:
		text = file_path.read_text(encoding="utf-8", errors="ignore")
		lines = text.splitlines(keepends=True)

		converted = 0
		checked = 0
		skipped = 0

		i = 0
		while i < len(lines):
				line = lines[i]
				m_decl = PROP_DECL_RE.match(line)
				if not m_decl or SKIP_DECL_RE.search(line):
						i += 1
						continue

				prop_type = clean_model_type(m_decl.group("type"))
				prop_name = m_decl.group("name")

				# Ensure this is actually a property block
				if "{" not in line:
						j = i + 1
						while j < len(lines) and not lines[j].strip():
								j += 1
						if j >= len(lines) or not lines[j].lstrip().startswith("{"):
								i += 1
								continue

				end = find_property_block_end(lines, i)
				if end is None:
						i += 1
						continue

				attr_start = find_attr_block_start(lines, i)
				if attr_start is None:
						i = end + 1
						continue

				attrs_lines = lines[attr_start:i]
				prop_info, elem_type = parse_openxml_info(attrs_lines)
				if not prop_info and not elem_type:
						i = end + 1
						continue

				checked += 1

				# locate direct field getter first
				getter_indent = None
				getter_field = None
				for gi in range(i, end + 1):
						m_inline_expr = INLINE_GET_EXPR_RE.search(lines[gi])
						if m_inline_expr:
								getter_indent = re.match(r"^(\s*)", lines[gi]).group(1)
								getter_field = m_inline_expr.group("field")
								break
						m_inline_block = INLINE_GET_BLOCK_RE.search(lines[gi])
						if m_inline_block:
								getter_indent = re.match(r"^(\s*)", lines[gi]).group(1)
								getter_field = m_inline_block.group("field")
								break

						m_expr = GET_EXPR_RE.match(lines[gi])
						if m_expr:
								getter_indent = m_expr.group("indent")
								getter_field = m_expr.group("field")
								break
						m_one = GET_BLOCK_ONE_LINE_RE.match(lines[gi])
						if m_one:
								getter_indent = m_one.group("indent")
								getter_field = m_one.group("field")
								break
						if GET_BLOCK_START_RE.match(lines[gi]):
								if gi + 2 <= end:
										m_ret = GET_BLOCK_RETURN_RE.match(lines[gi + 1])
										if m_ret and re.match(r"^\s*\}\s*$", lines[gi + 2]):
												getter_indent = re.match(r"^(\s*)", lines[gi]).group(1)
												getter_field = m_ret.group("field")
												break

				if not getter_field or getter_indent is None:
						skipped += 1
						i = end + 1
						continue

				if prop_info:
						kind, value = prop_info
						if kind == "property-literal":
								replacement = f'{getter_indent}get => GetProperty(ref {getter_field}, GetBackstageElement(), "{value}");\n'
						else:
								replacement = f"{getter_indent}get => GetProperty(ref {getter_field}, GetBackstageElement()?.{value});\n"
				else:
						replacement = f"{getter_indent}get => GetElement<{prop_type}, {elem_type}>(ref {getter_field}, GetBackstageElement());\n"

				if replace_getter_in_block(lines, i, end, replacement, getter_field):
						converted += 1
				else:
						skipped += 1

				i = end + 1

		if converted > 0:
				file_path.write_text("".join(lines), encoding="utf-8")

		return converted, checked, skipped


def main() -> None:
		parser = argparse.ArgumentParser()
		parser.add_argument("--root", default=".", help="Root directory to scan (default: current directory)")
		parser.add_argument("--file", default="", help="Single .cs file path relative to root (optional)")
		args = parser.parse_args()

		root = Path(args.root).resolve()
		if not root.exists():
				raise SystemExit(f"Root path not found: {root}")

		if args.file:
				targets = [(root / args.file).resolve()]
		else:
				targets = sorted(root.rglob("*.cs"))

		targets = [t for t in targets if t.exists() and t.suffix.lower() == ".cs"]
		if not targets:
				raise SystemExit("No target .cs files found.")

		print(f"[START] Root: {root}")
		print(f"[START] Files: {len(targets)}")
		print("-" * 72)

		total_converted = 0
		total_checked = 0
		total_skipped = 0

		for idx, file_path in enumerate(targets, start=1):
				conv, chk, skp = process_file(file_path)
				total_converted += conv
				total_checked += chk
				total_skipped += skp
				rel = file_path.relative_to(root) if file_path.is_relative_to(root) else file_path
				print(f"[{idx}/{len(targets)}] {rel} | checked: {chk} | converted: {conv} | skipped: {skp}")

		print("-" * 72)
		print(f"[DONE] Checked properties : {total_checked}")
		print(f"[DONE] Converted getters : {total_converted}")
		print(f"[DONE] Skipped           : {total_skipped}")


if __name__ == "__main__":
		main()
