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
from typing import Dict, List, Optional, Set, Tuple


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
HAS_OPENXML_ELEM_COLLECTION_RE = re.compile(r"\[\s*OpenXmlElementCollection\b")
HAS_OPENXML_NOT_MAPPED_RE = re.compile(r"\[\s*OpenXmlNotMapped\b")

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

# Property-declaration matchers (line-based, including multiline declaration headers)
PROP_DECL_SAME_LINE_TEMPLATE = r"^\s*public\s+.*?\b{prop}\b\s*\{{"
PROP_DECL_HEADER_TEMPLATE = r"^\s*public\s+.*?\b{prop}\b\s*$"

OPENXML_TYPE_NAMEOF_RE = re.compile(r"\[\s*OpenXmlProperty\s*\(\s*nameof\s*\(\s*([A-Za-z_][\w\.]*)\s*\.\s*([A-Za-z_]\w*)\s*\)\s*\)\s*\]")
OPENXML_TYPE_ATTR_RE = re.compile(r"\[\s*OpenXmlType\s*\(\s*typeof\s*\(\s*([A-Za-z_][\w\.]*)\s*\)\s*\)\s*\]")
CLASS_DECL_LINE_RE = re.compile(r"^\s*public\s+(?:abstract\s+|sealed\s+)?(?:partial\s+)?class\s+([A-Za-z_]\w*(?:<[^>]+>)?)")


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


def find_class_range(lines: List[str], class_name: str) -> Optional[Tuple[int, int, Optional[str]]]:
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
		regexes = [
				(
						name,
						re.compile(PROP_DECL_SAME_LINE_TEMPLATE.format(prop=re.escape(name))),
						re.compile(PROP_DECL_HEADER_TEMPLATE.format(prop=re.escape(name))),
				)
				for name in prop_names
		]
		for i in range(start, end + 1):
				for name, rx_same, rx_header in regexes:
						line = lines[i]
						if rx_same.search(line):
								return i, name
						if rx_header.search(line):
								# Support multiline property declaration where '{' is on next line.
								for j in range(i + 1, min(i + 6, end + 1)):
									next_line = lines[j].strip()
									if not next_line:
											continue
									if next_line.startswith("{"):
											return i, name
									break
		return None


def get_property_declared_type(line: str, property_name: str) -> Optional[str]:
		m = re.search(rf"^\s*public\s+(?P<type>.+?)\s+{re.escape(property_name)}\s*(?:\{{|$)", line)
		if not m:
				return None
		type_name = m.group("type").strip()
		for token in ["virtual", "override", "abstract", "sealed", "new", "required"]:
			type_name = re.sub(rf"\b{token}\b", "", type_name).strip()
		return re.sub(r"\s+", " ", type_name)


def attribute_block_start(lines: List[str], prop_line_idx: int) -> int:
		i = prop_line_idx - 1
		while i >= 0 and lines[i].strip().startswith("[") and lines[i].strip().endswith("]"):
				i -= 1
		return i + 1


def has_openxml_attr(lines: List[str], attr_start: int, prop_line_idx: int) -> bool:
		for i in range(attr_start, prop_line_idx):
				s = lines[i]
				if HAS_OPENXML_PROP_RE.search(s) or HAS_OPENXML_ELEM_RE.search(s) or HAS_OPENXML_ELEM_COLLECTION_RE.search(s) or HAS_OPENXML_NOT_MAPPED_RE.search(s):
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


def normalize_type_name(type_name: Optional[str]) -> str:
		if not type_name:
				return ""
		t = type_name.strip()
		t = t.replace("global::", "")
		t = re.sub(r"\?", "", t)
		t = re.sub(r"\[\]", "", t)
		t = re.sub(r"\s+", "", t)
		return t


def owner_has_openxml_property(owner_openxml_type: Optional[str], property_name: str, openxml_property_map: Dict[str, Set[str]]) -> bool:
		if not owner_openxml_type:
				return False

		owner_props = openxml_property_map.get(owner_openxml_type, set())
		if property_name in owner_props:
				return True

		owner_simple = get_simple_type_name(owner_openxml_type)
		if not owner_simple:
				return False

		# Heuristic fallback: infer availability from similar OpenXml type names
		# (e.g. DXD.BodyProperties vs DXO10WDS.TextBodyProperties).
		for typ, props in openxml_property_map.items():
				if property_name not in props:
						continue
				typ_simple = get_simple_type_name(typ)
				if not typ_simple:
						continue
				if typ_simple == owner_simple or typ_simple.endswith(owner_simple) or owner_simple.endswith(typ_simple):
						print(f"    [INFER] Treating {owner_openxml_type}.{property_name} as available based on {typ}.{property_name}")
						return True

		return False


def get_simple_type_name(type_name: Optional[str]) -> str:
		t = normalize_type_name(type_name)
		if not t:
				return ""
		t = t.split("<", 1)[0]
		if "." in t:
			t = t.split(".")[-1]
		return t


def build_openxml_indexes(root: Path) -> tuple[Dict[str, Set[str]], Dict[str, List[str]], Set[str]]:
		property_map: Dict[str, Set[str]] = {}
		model_to_openxml: Dict[str, List[str]] = {}
		openxml_types: Set[str] = set()

		cs_files = sorted(root.rglob("*.cs"))
		print(f"[index] Building OpenXml indexes from {len(cs_files)} files...")

		for idx, cs in enumerate(cs_files, start=1):
				try:
						text = cs.read_text(encoding="utf-8", errors="ignore")
				except Exception as ex:
						print(f"[index {idx}/{len(cs_files)}] SKIP {cs.name}: {ex}")
						continue

				for m in OPENXML_TYPE_NAMEOF_RE.finditer(text):
						typ = m.group(1).strip()
						prop = m.group(2).strip()
						property_map.setdefault(typ, set()).add(prop)
						openxml_types.add(typ)

				lines = text.splitlines()
				for i, line in enumerate(lines):
						class_m = CLASS_DECL_LINE_RE.search(line)
						if not class_m:
								continue
						class_name = class_m.group(1).split("<", 1)[0]
						openxml_type = None
						for j in range(max(0, i - 40), i + 1):
								om = OPENXML_TYPE_ATTR_RE.search(lines[j])
								if om:
										openxml_type = om.group(1).strip()
						if openxml_type:
								model_to_openxml.setdefault(class_name, []).append(openxml_type)
								openxml_types.add(openxml_type)

				if idx % 200 == 0 or idx == len(cs_files):
						print(f"[index {idx}/{len(cs_files)}] processed")

		for k, v in list(model_to_openxml.items()):
				model_to_openxml[k] = sorted(set(v))

		print(f"[index] OpenXml types known: {len(openxml_types)}")
		print(f"[index] OpenXml property maps: {len(property_map)}")
		print(f"[index] Model->OpenXml mappings: {len(model_to_openxml)}")
		return property_map, model_to_openxml, openxml_types


def find_openxml_element_type_for_property(property_declared_type: Optional[str], owner_openxml_type: Optional[str], model_to_openxml: Dict[str, List[str]], openxml_types: Set[str]) -> Optional[str]:
		simple_name = get_simple_type_name(property_declared_type)
		if not simple_name:
				return None

		candidates = model_to_openxml.get(simple_name, [])
		if not candidates:
				return None

		if owner_openxml_type:
				owner_ns = owner_openxml_type.rsplit(".", 1)[0] if "." in owner_openxml_type else owner_openxml_type
				for cand in candidates:
						if cand in openxml_types and cand.startswith(owner_ns + "."):
								return cand

		for cand in candidates:
				if cand in openxml_types:
						return cand

		return None


def process_entry(root: Path, entry: ReportEntry, openxml_property_map: Dict[str, Set[str]], model_to_openxml: Dict[str, List[str]], openxml_types: Set[str]) -> Tuple[int, int, int]:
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
				print(f"  [WARN] Class not resolvable: {entry.class_name} ({entry.rel_path})")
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

				declared_type = get_property_declared_type(plain[prop_line], matched_property_name)
				indent = infer_indent(plain, prop_line, attr_start)

				openxml_prop = resolve_openxml_property_name(prop)
				if openxml_prop == prop and matched_property_name in OPENXML_PROPERTY_NAME_ALIASES.values():
						openxml_prop = matched_property_name

				if owner_has_openxml_property(openxml_type_expr, openxml_prop, openxml_property_map):
						attr_line = f"{indent}[OpenXmlProperty(nameof({openxml_type_expr}.{openxml_prop}))]\n"
						print(f"    [ADD] {prop} -> OpenXmlProperty nameof({openxml_type_expr}.{openxml_prop})")
				else:
						element_type = find_openxml_element_type_for_property(declared_type, openxml_type_expr, model_to_openxml, openxml_types)
						if element_type:
								attr_line = f"{indent}[OpenXmlElement(typeof({element_type}))]\n"
								print(f"    [ADD] {prop} -> OpenXmlElement typeof({element_type})")
						else:
								print(f"    [SKIP] No OpenXml member/type match for {prop} (owner={openxml_type_expr}, declaredType={declared_type})")
								skipped += 1
								continue

				# Insert directly above property declaration (after existing non-OpenXml attrs if present)
				lines.insert(prop_line, attr_line)
				plain.insert(prop_line, attr_line.rstrip("\r\n"))
				shift += 1
				added += 1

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

		openxml_property_map, model_to_openxml, openxml_types = build_openxml_indexes(root)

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
				added, skipped, failed = process_entry(root, entry, openxml_property_map, model_to_openxml, openxml_types)
				total_added += added
				total_skipped += skipped
				total_failed += failed

		print("-" * 72)
		print(f"[DONE] Added attributes : {total_added}")
		print(f"[DONE] Skipped         : {total_skipped}")
		print(f"[DONE] Failed          : {total_failed}")


if __name__ == "__main__":
		main()