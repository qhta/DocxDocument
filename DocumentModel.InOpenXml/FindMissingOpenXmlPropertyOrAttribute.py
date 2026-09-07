#!/usr/bin/env python3
"""
Reads updatefield_getter_field_report.txt and generates a similar report containing
only properties that DO NOT have [OpenXmlProperty(...)] and DO NOT have [OpenXmlElement(...)].

Progress is printed during:
- input parsing
- class/file processing
- property checks
"""

from __future__ import annotations
import argparse
import re
from pathlib import Path
from collections import defaultdict
from dataclasses import dataclass


@dataclass
class ReportEntry:
		class_name: str
		rel_file: str
		properties: list[str]


ENTRY_RE = re.compile(r"^(?P<class>.+?)\s+\((?P<file>.+\.cs)\)\s*$")
PROPS_RE = re.compile(r"^\s*-\s*(.+?)\s*$")

# Capture optional attribute block + one-line public property declaration
# (This matches the style used by most entries in your generated report.)
PROPERTY_WITH_ATTRS_RE = re.compile(
		r"(?P<attrs>(?:^\s*\[[^\]\r\n]+\]\s*$\r?\n)*)"
		r"^\s*public\s+(?!class\b|struct\b|interface\b|enum\b)"
		r"[^\(\r\n;{=]*\b(?P<name>[A-Za-z_]\w*)\s*\{",
		re.MULTILINE,
)

OPENXML_ATTR_RE = re.compile(
		r"\[\s*(?:[A-Za-z_]\w*\.)*(OpenXmlProperty|OpenXmlElement)(?:Attribute)?\b",
		re.IGNORECASE,
)


def parse_input_report(report_path: Path) -> list[ReportEntry]:
		lines = report_path.read_text(encoding="utf-8", errors="ignore").splitlines()
		entries: list[ReportEntry] = []

		i = 0
		total = len(lines)
		print(f"[parse] Reading report: {report_path}")
		print(f"[parse] Total lines: {total}")

		while i < total:
				line = lines[i].strip()
				i += 1
				if not line:
						continue

				m = ENTRY_RE.match(line)
				if not m:
						continue

				class_name = m.group("class").strip()
				rel_file = m.group("file").strip()
				props: list[str] = []

				# Read following indented property lines (until blank/next entry)
				while i < total:
						nxt = lines[i]
						if not nxt.strip():
								i += 1
								break
						if ENTRY_RE.match(nxt.strip()):
								break
						pm = PROPS_RE.match(nxt.strip())
						if pm:
								props_text = pm.group(1)
								props.extend([p.strip() for p in props_text.split(",") if p.strip()])
						i += 1

				if props:
						entries.append(ReportEntry(class_name=class_name, rel_file=rel_file, properties=props))

		print(f"[parse] Parsed class entries with properties: {len(entries)}")
		return entries


def collect_property_attribute_info(file_text: str) -> dict[str, str]:
		"""
		Returns map: property_name -> raw attribute block (text immediately above property).
		If property appears multiple times in file, later match overwrites previous one.
		"""
		result: dict[str, str] = {}
		for m in PROPERTY_WITH_ATTRS_RE.finditer(file_text):
				name = m.group("name")
				attrs = m.group("attrs") or ""
				result[name] = attrs
		return result


def has_openxml_property_or_element(attrs_block: str) -> bool:
		return OPENXML_ATTR_RE.search(attrs_block) is not None


def main() -> None:
		parser = argparse.ArgumentParser()
		parser.add_argument(
				"--root",
				default="",
				help="Root folder of current project (default: current directory)",
		)
		parser.add_argument(
				"--input",
				default="updatefield_getter_field_report.txt",
				help="Input report path from previous step",
		)
		parser.add_argument(
				"--output",
				default="updatefield_missing_openxml_attr_report.txt",
				help="Output report path",
		)
		args = parser.parse_args()

		root = Path(args.root).resolve()
		in_path = Path(args.input).resolve()
		out_path = Path(args.output).resolve()

		if not root.exists():
				raise SystemExit(f"Root path not found: {root}")
		if not in_path.exists():
				raise SystemExit(f"Input report not found: {in_path}")

		entries = parse_input_report(in_path)
		total_entries = len(entries)
		if total_entries == 0:
				out_path.write_text("", encoding="utf-8")
				print("[done] No entries to process. Empty report generated.")
				return

		# Cache file text + discovered property attrs per file for performance
		file_cache: dict[Path, dict[str, str]] = {}
		missing_by_class: dict[tuple[str, str], list[str]] = defaultdict(list)

		print("[scan] Starting class/property checks...")
		processed_props = 0
		total_props = sum(len(e.properties) for e in entries)

		for idx, entry in enumerate(entries, start=1):
				file_path = (root / entry.rel_file).resolve()

				if not file_path.exists():
						print(f"[scan {idx}/{total_entries}] MISSING FILE: {entry.rel_file}")
						continue

				if file_path not in file_cache:
						txt = file_path.read_text(encoding="utf-8", errors="ignore")
						file_cache[file_path] = collect_property_attribute_info(txt)

				prop_attrs = file_cache[file_path]
				print(f"[scan {idx}/{total_entries}] {entry.class_name} ({entry.rel_file})")

				for p in entry.properties:
						processed_props += 1
						attrs = prop_attrs.get(p, "")
						has_attr = has_openxml_property_or_element(attrs)
						status = "has attr" if has_attr else "MISSING attr"
						print(f"  [prop {processed_props}/{total_props}] {p}: {status}")

						if not has_attr:
								missing_by_class[(entry.class_name, entry.rel_file)].append(p)

		# Build output in the same style as input report
		out_lines: list[str] = []
		for (class_name, rel_file) in sorted(missing_by_class.keys(), key=lambda k: (k[0].lower(), k[1].lower())):
				props = sorted(set(missing_by_class[(class_name, rel_file)]), key=str.lower)
				out_lines.append(f"{class_name} ({rel_file})")
				out_lines.append(f"  - {', '.join(props)}")
				out_lines.append("")

		out_path.parent.mkdir(parents=True, exist_ok=True)
		out_path.write_text("\n".join(out_lines).rstrip() + ("\n" if out_lines else ""), encoding="utf-8")

		print("------------------------------------------------------------")
		print(f"[done] Classes with missing attrs: {len(missing_by_class)}")
		print(f"[done] Output written to: {out_path}")


if __name__ == "__main__":
		main()