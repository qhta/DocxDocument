#!/usr/bin/env python3
# -*- coding: utf-8 -*-

"""
Add "Multi" and "Alt" columns to openxml-children.csv using OpenXML XSD schemas.

Multi: value from xsd:element/@maxOccurs for the parent->child relation.
Alt: true when the child element is inside an xsd:choice branch.

Usage:
	python EnrichOpenXmlChildrenCsv.py \
		--csv ".\\openxml-children.csv" \
		--xsd-dir "d:\\OneDrive\\VS\\Docs\\OpenXML\\Schemas"
"""

from __future__ import annotations

import argparse
import csv
import os
from collections import defaultdict
from dataclasses import dataclass
from typing import Dict, List, Optional, Tuple
import xml.etree.ElementTree as ET

XSD_NS = "http://www.w3.org/2001/XMLSchema"
X = f"{{{XSD_NS}}}"


@dataclass(frozen=True)
class Relation:
		max_occurs: str
		in_choice: bool
		source_file: str


def local_name(qname: Optional[str]) -> str:
		if not qname:
				return ""
		if ":" in qname:
				return qname.split(":", 1)[1]
		return qname


def iter_xsd_files(root_dir: str):
		for root, _dirs, files in os.walk(root_dir):
				for name in files:
						if name.lower().endswith(".xsd"):
								yield os.path.join(root, name)


def get_child(node: ET.Element, child_tag: str) -> Optional[ET.Element]:
		for c in node:
				if c.tag == child_tag:
						return c
		return None


def build_relations_from_schema(path: str) -> Dict[Tuple[str, str], List[Relation]]:
		relations: Dict[Tuple[str, str], List[Relation]] = defaultdict(list)

		tree = ET.parse(path)
		root = tree.getroot()

		global_elements: Dict[str, ET.Element] = {}
		global_complex_types: Dict[str, ET.Element] = {}
		global_groups: Dict[str, ET.Element] = {}

		for node in root:
				if node.tag == f"{X}element":
						name = node.attrib.get("name")
						if name:
								global_elements[name] = node
				elif node.tag == f"{X}complexType":
						name = node.attrib.get("name")
						if name:
								global_complex_types[name] = node
				elif node.tag == f"{X}group":
						name = node.attrib.get("name")
						if name:
								global_groups[name] = node

		def resolve_complex_type(element_node: ET.Element) -> Optional[ET.Element]:
				inline = get_child(element_node, f"{X}complexType")
				if inline is not None:
						return inline

				type_name = local_name(element_node.attrib.get("type"))
				if type_name:
						return global_complex_types.get(type_name)
				return None

		def walk_particle(parent_name: str, node: ET.Element, in_choice: bool):
				for child in node:
						if child.tag in (f"{X}sequence", f"{X}all", f"{X}choice"):
								walk_particle(parent_name, child, in_choice or child.tag == f"{X}choice")
								continue

						if child.tag == f"{X}group":
								ref = local_name(child.attrib.get("ref"))
								if ref and ref in global_groups:
										walk_particle(parent_name, global_groups[ref], in_choice)
								continue

						if child.tag != f"{X}element":
								continue

						child_name = local_name(child.attrib.get("ref") or child.attrib.get("name"))
						if not child_name:
								continue

						max_occurs = child.attrib.get("maxOccurs", "1")
						relations[(parent_name, child_name)].append(
								Relation(max_occurs=max_occurs, in_choice=in_choice, source_file=path)
						)

		def walk_complex_type(parent_name: str, ctype: ET.Element):
				# Direct model groups
				for model in ctype:
						if model.tag in (f"{X}sequence", f"{X}all", f"{X}choice"):
								walk_particle(parent_name, model, model.tag == f"{X}choice")

				# complexContent/extension model groups
				complex_content = get_child(ctype, f"{X}complexContent")
				if complex_content is not None:
						extension = get_child(complex_content, f"{X}extension")
						if extension is not None:
								base_name = local_name(extension.attrib.get("base"))
								if base_name and base_name in global_complex_types:
										walk_complex_type(parent_name, global_complex_types[base_name])
								for model in extension:
										if model.tag in (f"{X}sequence", f"{X}all", f"{X}choice"):
												walk_particle(parent_name, model, model.tag == f"{X}choice")

		for parent_name, elem in global_elements.items():
				ctype = resolve_complex_type(elem)
				if ctype is not None:
						walk_complex_type(parent_name, ctype)

		return relations


def merge_relation_maps(items: List[Dict[Tuple[str, str], List[Relation]]]) -> Dict[Tuple[str, str], List[Relation]]:
		merged: Dict[Tuple[str, str], List[Relation]] = defaultdict(list)
		for rel_map in items:
				for key, values in rel_map.items():
						merged[key].extend(values)
		return merged


def summarize(relations: List[Relation]) -> Tuple[str, str]:
		if not relations:
				return "", ""

		unique_max = sorted({r.max_occurs for r in relations}, key=lambda v: (v != "1", v))
		multi = unique_max[0] if len(unique_max) == 1 else ";".join(unique_max)
		alt = "true" if any(r.in_choice for r in relations) else "false"
		return multi, alt


def enrich_csv(csv_path: str, relation_index: Dict[Tuple[str, str], List[Relation]]):
		with open(csv_path, "r", encoding="utf-8-sig", newline="") as f:
				rows = list(csv.DictReader(f))
				fieldnames = list(rows[0].keys()) if rows else []

		if "Multi" not in fieldnames:
				fieldnames.append("Multi")
		if "Alt" not in fieldnames:
				fieldnames.append("Alt")

		total = len(rows)
		for i, row in enumerate(rows, 1):
				parent_tag = local_name(row.get("xml tag for this class"))
				child_tag = local_name(row.get("xml tag for this child type"))

				rels = relation_index.get((parent_tag, child_tag), [])
				if not rels:
						# case-insensitive fallback
						match = None
						p_low = parent_tag.lower()
						c_low = child_tag.lower()
						for (p, c), vals in relation_index.items():
								if p.lower() == p_low and c.lower() == c_low:
										match = vals
										break
						rels = match or []

				multi, alt = summarize(rels)
				row["Multi"] = multi
				row["Alt"] = alt

				if i % 500 == 0 or i == total:
						print(f"CSV progress: {i}/{total}")

		backup = csv_path + ".bak"
		if os.path.exists(backup):
				os.remove(backup)
		os.replace(csv_path, backup)

		with open(csv_path, "w", encoding="utf-8-sig", newline="") as f:
				writer = csv.DictWriter(f, fieldnames=fieldnames)
				writer.writeheader()
				writer.writerows(rows)

		print(f"Done. Updated: {csv_path}")
		print(f"Backup created: {backup}")


def main():
		parser = argparse.ArgumentParser()
		parser.add_argument("--csv", required=True, help="Path to openxml-children.csv")
		parser.add_argument("--xsd-dir", default=r"d:\OneDrive\VS\Docs\OpenXML\Schemas", help="Directory with XSD files")
		args = parser.parse_args()

		csv_path = os.path.abspath(args.csv)
		xsd_dir = os.path.abspath(args.xsd_dir)

		if not os.path.exists(csv_path):
				print(f"ERROR: CSV not found: {csv_path}")
				raise SystemExit(1)
		if not os.path.isdir(xsd_dir):
				print(f"ERROR: XSD directory not found: {xsd_dir}")
				raise SystemExit(1)

		xsd_files = list(iter_xsd_files(xsd_dir))
		if not xsd_files:
				print(f"ERROR: No XSD files found in: {xsd_dir}")
				raise SystemExit(1)

		print(f"Found {len(xsd_files)} XSD files")
		maps = []
		for idx, xsd_path in enumerate(xsd_files, 1):
				try:
						rels = build_relations_from_schema(xsd_path)
						maps.append(rels)
				except Exception as ex:
						print(f"WARN: Skipping {xsd_path}: {ex}")

				if idx % 20 == 0 or idx == len(xsd_files):
						print(f"XSD progress: {idx}/{len(xsd_files)}")

		merged = merge_relation_maps(maps)
		print(f"Indexed parent-child pairs: {len(merged)}")

		enrich_csv(csv_path, merged)


if __name__ == "__main__":
		main()
