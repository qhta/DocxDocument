#!/usr/bin/env python3
"""
Add missing [OpenXmlProperty(nameof(TypeName.PropertyName))] attributes based on
a report file generated in the previous step.

Default working directory: current directory.
Default input report: "uupdatefield_missing_openxml_attr_report.txt"
Fallback input report:    "updatefield_missing_openxml_attr_report.txt"

Progress is printed to console.
"""

from __future__ import annotations
import argparse
import re
from dataclasses import dataclass
from pathlib import Path
from typing import List, Optional, Tuple


@dataclass
class ReportEntry:
		class_name: str
		rel_path: str
		properties: List[str]


ENTRY_RE = re.compile(r"^(?P<class>.+?)\s+\((?P<file>.+?\.cs)\)\s*$")
PROPS_RE = re.compile(r"^\s*-\s*(?P<props>.+?)\s*$")

CLASS_DECL_RE = re.compile(r"\bclass\s+([A-Za-z_]\w*(?:<[^>]+>)?)\b")
OPENXML_TYPE_RE = re.compile(r"\[OpenXmlType\s*\(\s*typeof\s*\(\s*([^)]+?)\s*\)\s*\)\s*\]")
HAS_OPENXML_PROP_RE = re.compile(r"\[\s*OpenXmlProperty\b")
HAS_OPENXML_ELEM_RE = re.compile(r"\[\s*OpenXmlElement\b")

# Known OpenXml SDK property-name typos/differences.
# Key: model property name from report, Value: OpenXml property name used in nameof(...)
OPENXML_PROPERTY_NAME_ALIASES = {
		"Transparency": "Transparancy",
}


def get_property_lookup_candidates(property_name: str) -> List[str]:
		"""
		Returns candidate property names to search in model classes.
		This handles known spelling differences between report names and code names.
		"""
		candidates = [property_name]
		# forward alias (e.g. Transparency -> Transparancy)
		aliased = OPENXML_PROPERTY_NAME_ALIASES.get(property_name)
		if aliased and aliased not in candidates:
				candidates.append(aliased)
		# reverse alias (e.g. if report contains Transparancy)
		for src, dst in OPENXML_PROPERTY_NAME_ALIASES.items():
				if dst == property_name and src not in candidates:
						candidates.append(src)
		return candidates

# Simple property-declaration matcher (line-based)
PROP_DECL_RE_TEMPLATE = r"^\s*public\s+.*?\b{prop}\b\s*\{{"


def normalize_class_name(name: str) -> str:
		return re.sub(r"\s+", "", name.strip())


def parse_report(report_path: Path) -> List[ReportEntry]:
		lines = report_path.read_text(encoding="utf-8", errors="ignore").splitlines()
		entries: List[ReportEntry] = []

		i = 0
		while i < len(lines):
				m = ENTRY_RE.match(lines[i].strip())
				if not m:
						i += 1
						continue

				class_name = m.group("class").strip()
				rel_path = m.group("file").strip()
				i += 1
				props: List[str] = []

				while i < len(lines):
						s = lines[i].strip()
						if not s:
								i += 1
								break
						if ENTRY_RE.match(s):
								break
						pm = PROPS_RE.match(s)
						if pm:
								props.extend([p.strip() for p in pm.group("props").split(",") if p.strip()])
						i += 1

				if props:
						entries.append(ReportEntry(class_name=class_name, rel_path=rel_path, properties=props))

		return entries


def find_class_range(lines: List[str], class_name: str) -> Optional[Tuple[int, int, str]]:
		"""
		Returns: (class_decl_line_idx, class_end_line_idx, openxml_type_expr)
		class_end_line_idx is inclusive.
		"""
		target = normalize_class_name(class_name)
		class_decl_idx = None

		for i, line in enumerate(lines):
				m = CLASS_DECL_RE.search(line)
				if not m:
						continue
				found = normalize_class_name(m.group(1))
				if found == target or found.split("<", 1)[0] == target.split("<", 1)[0]:
						class_decl_idx = i
						break

		if class_decl_idx is None:
				return None

		# Find OpenXmlType attribute above class declaration
		openxml_type_expr = None
		for j in range(max(0, class_decl_idx - 40), class_decl_idx + 1):
				mm = OPENXML_TYPE_RE.search(lines[j])
				if mm:
						openxml_type_expr = mm.group(1).strip()

		if not openxml_type_expr:
				return None  # not possible per requirement

		# Find class body range by brace balancing from first '{' after decl
		start = class_decl_idx
		while start < len(lines) and "{" not in lines[start]:
				start += 1
		if start >= len(lines):
				return None

		depth = 0
		started = False
		end = start
		for k in range(start, len(lines)):
				depth += lines[k].count("{")
				if lines[k].count("{") > 0:
						started = True
				depth -= lines[k].count("}")
				if started and depth == 0:
						end = k
						break

		return class_decl_idx, end, openxml_type_expr


def find_property_line(lines: List[str], start: int, end: int, prop_names: List[str]) -> Optional[Tuple[int, str]]:
		regexes = [(name, re.compile(PROP_DECL_RE_TEMPLATE.format(prop=re.escape(name)))) for name in prop_names]
		for i in range(start, end + 1):
				for name, rx in regexes:
						if rx.search(lines[i]):
								return i, name
		return None


def attribute_block_start(lines: List[str], prop_line_idx: int) -> int:
		i = prop_line_idx - 1
		while i >= 0 and lines[i].strip().startswith("[") and lines[i].strip().endswith("]"):
				i -= 1
		return i + 1


def has_openxml_attr(lines: List[str], attr_start: int, prop_line_idx: int) -> bool:
		for i in range(attr_start, prop_line_idx):
				s = lines[i]
				if HAS_OPENXML_PROP_RE.search(s) or HAS_OPENXML_ELEM_RE.search(s):
						return True
		return False


def infer_indent(lines: List[str], prop_line_idx: int, attr_start: int) -> str:
		# prefer indent of existing attributes
		if attr_start < prop_line_idx:
				m = re.match(r"^(\s*)", lines[attr_start])
				return m.group(1) if m else ""
		# fallback: indent of property line
		m = re.match(r"^(\s*)", lines[prop_line_idx])
		return m.group(1) if m else ""


def resolve_openxml_property_name(property_name: str) -> str:
		mapped = OPENXML_PROPERTY_NAME_ALIASES.get(property_name, property_name)
		if mapped != property_name:
				print(f"    [MAP] OpenXml name override: {property_name} -> {mapped}")
		return mapped


def process_entry(root: Path, entry: ReportEntry) -> Tuple[int, int, int]:
		"""
		Returns tuple: (added_count, skipped_count, failed_count)
		"""
		file_path = (root / entry.rel_path).resolve()
		if not file_path.exists():
				print(f"  [WARN] File not found: {entry.rel_path}")
				return 0, 0, len(entry.properties)

		lines = file_path.read_text(encoding="utf-8", errors="ignore").splitlines(keepends=True)
		plain = [ln.rstrip("\r\n") for ln in lines]

		class_info = find_class_range(plain, entry.class_name)
		if not class_info:
				print(f"  [WARN] Class/OpenXmlType not resolvable: {entry.class_name} ({entry.rel_path})")
				return 0, 0, len(entry.properties)

		class_decl_idx, class_end_idx, openxml_type_expr = class_info
		_ = class_decl_idx  # not used further

		added = 0
		skipped = 0
		failed = 0

		# offsets after insertions
		shift = 0

		for prop in entry.properties:
				effective_end = class_end_idx + shift
				lookup_candidates = get_property_lookup_candidates(prop)
				found = find_property_line(plain, class_decl_idx, effective_end, lookup_candidates)
				if found is None:
						print(f"    [MISS] Property not found: {prop}")
						failed += 1
						continue
				prop_line, matched_property_name = found
				if matched_property_name != prop:
						print(f"    [MAP] Property name override: {prop} -> {matched_property_name}")

				attr_start = attribute_block_start(plain, prop_line)
				if has_openxml_attr(plain, attr_start, prop_line):
						print(f"    [SKIP] Already has OpenXml attr: {prop}")
						skipped += 1
						continue

				indent = infer_indent(plain, prop_line, attr_start)
				openxml_prop = resolve_openxml_property_name(prop)
				if openxml_prop == prop and matched_property_name in OPENXML_PROPERTY_NAME_ALIASES.values():
						# Keep OpenXml name unchanged when matched property already uses SDK spelling.
						openxml_prop = matched_property_name
				attr_line = f"{indent}[OpenXmlProperty(nameof({openxml_type_expr}.{openxml_prop}))]\n"

				# Insert directly above property declaration (after existing non-OpenXml attrs if present)
				lines.insert(prop_line, attr_line)
				plain.insert(prop_line, attr_line.rstrip("\r\n"))
				shift += 1
				added += 1
				print(f"    [ADD] {prop} -> nameof({openxml_type_expr}.{openxml_prop})")

		if added > 0:
				file_path.write_text("".join(lines), encoding="utf-8")
				print(f"  [WRITE] Updated: {entry.rel_path}")

		return added, skipped, failed


def main() -> None:
		parser = argparse.ArgumentParser()
		parser.add_argument("--root", default=".", help="Root directory (default: current directory)")
		parser.add_argument(
				"--report",
				default="uupdatefield_missing_openxml_attr_report.txt",
				help="Input report path (default: uupdatefield_missing_openxml_attr_report.txt)",
		)
		args = parser.parse_args()

		root = Path(args.root).resolve()
		report = (root / args.report).resolve()

		if not report.exists():
				fallback = (root / "updatefield_missing_openxml_attr_report.txt").resolve()
				if fallback.exists():
						print(f"[INFO] Report not found: {report.name}, using fallback: {fallback.name}")
						report = fallback
				else:
						raise SystemExit(f"Report not found: {report} (and fallback missing)")

		print(f"[START] Root: {root}")
		print(f"[START] Report: {report}")

		entries = parse_report(report)
		if not entries:
				raise SystemExit("No entries parsed from report.")

		print(f"[INFO] Parsed class entries: {len(entries)}")
		print("-" * 72)

		total_added = 0
		total_skipped = 0
		total_failed = 0

		for idx, entry in enumerate(entries, start=1):
				print(f"[{idx}/{len(entries)}] {entry.class_name} ({entry.rel_path})")
				added, skipped, failed = process_entry(root, entry)
				total_added += added
				total_skipped += skipped
				total_failed += failed

		print("-" * 72)
		print(f"[DONE] Added attributes : {total_added}")
		print(f"[DONE] Skipped         : {total_skipped}")
		print(f"[DONE] Failed          : {total_failed}")


if __name__ == "__main__":
		main()