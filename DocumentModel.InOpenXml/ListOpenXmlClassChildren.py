#!/usr/bin/env python3
# -*- coding: utf-8 -*-

"""
Extract OpenXml class -> child type/tag mappings to CSV.

Requirements:
		pip install pythonnet pywin32 tqdm

Usage:
		python extract_openxml_children.py \
				--dll "C:\\Users\\<you>\\.nuget\\packages\\documentformat.openxml\\3.5.1\\lib\\net8.0\\DocumentFormat.OpenXml.dll" \
				--csv "openxml-children.csv" \
				--vs-prog-id "VisualStudio.DTE.18.0"

Notes:
- Script enumerates all public classes from DocumentFormat.OpenXml.dll.
- It tries to fetch decompiled text from active Visual Studio instance (best effort).
- If VS fetch fails for a type, it falls back to DocumentFormat.OpenXml.xml docs.
- Progress is shown continuously.
"""

import argparse
import csv
import os
import re
import sys
import time
from typing import List, Tuple, Optional

try:
		from tqdm import tqdm
except Exception:
		tqdm = None

# pythonnet (optional)
try:
		import clr  # type: ignore
		import System  # type: ignore
		HAS_CLR = True
except Exception:
		HAS_CLR = False


def setup_assembly_resolver(dll_path: str) -> None:
		if not HAS_CLR:
				return

		base_dir = os.path.dirname(os.path.abspath(dll_path))

		def _resolve(_sender, args):
				try:
						assembly_name = System.Reflection.AssemblyName(args.Name).Name + ".dll"
						candidate = os.path.join(base_dir, assembly_name)
						if os.path.exists(candidate):
								return System.Reflection.Assembly.LoadFrom(candidate)
				except Exception:
						return None
				return None

		System.AppDomain.CurrentDomain.AssemblyResolve += _resolve

# VS COM (best effort)
try:
		import win32com.client  # type: ignore
except Exception:
		win32com = None


CLASS_QNAME_RE = re.compile(
		r"qualified name is\s+([A-Za-z0-9_:\-\.]+)\.", re.IGNORECASE
)

# Decompiled-text style:
# <see cref="T:DocumentFormat.OpenXml.Drawing.Pictures.BlipFill" /> <c>&lt;pic:blipFill&gt;</c>
CHILD_RE_DECOMPILED = re.compile(
		r'<see\s+cref="T:(?P<type>[^"]+)"\s*/>\s*<c>&lt;(?P<tag>[^&]+)&gt;</c>',
		re.IGNORECASE,
)

# XML-doc style:
# <see cref="T:..."/><c>&lt;pic:blipFill&gt;</c> OR <c><pic:blipFill></c>
CHILD_RE_XMLDOC = re.compile(
		r'<see\s+cref="T:(?P<type>[^"]+)"\s*/>\s*<c>(?:&lt;|<)(?P<tag>[^>&]+)(?:&gt;|>)</c>',
		re.IGNORECASE,
)


def get_public_classes(dll_path: str) -> List[str]:
		asm = System.Reflection.Assembly.LoadFrom(dll_path)
		classes = []
		for t in asm.GetExportedTypes():
				if t.IsClass and t.IsPublic:
						# drop arity suffix for generics in output readability
						classes.append(str(t.FullName))
		classes.sort()
		return classes


def get_public_classes_from_xml(xml_root) -> List[str]:
		classes = set()
		for m in xml_root.findall(".//member"):
				name = m.attrib.get("name", "")
				if not name.startswith("T:"):
						continue
				type_name = name[2:]
				if not type_name:
						continue
				# Skip compiler-generated generic type signatures.
				if "`" in type_name:
						continue
				classes.add(type_name)
		return sorted(classes)


def connect_vs_dte(prog_id: str):
		if win32com is None:
				return None
		try:
				return win32com.client.GetActiveObject(prog_id)
		except Exception:
				return None


def read_active_document_text(dte) -> Optional[str]:
		try:
				doc = dte.ActiveDocument
				if doc is None:
						return None
				text_doc = doc.Object("TextDocument")
				start = text_doc.StartPoint.CreateEditPoint()
				return start.GetText(text_doc.EndPoint)
		except Exception:
				return None


def fetch_decompiled_text_via_vs(dte, type_full_name: str, timeout_sec: float = 5.0) -> Optional[str]:
		"""
		Best effort: asks VS to navigate to symbol, then reads active document.
		Command availability depends on installed extensions/keyboard bindings.
		"""
		if dte is None:
				return None

		commands_to_try = [
				# ReSharper command names vary by setup
				("ReSharper.ReSharper_GotoType", type_full_name),
				("ReSharper_GotoType", type_full_name),
				# Fallback: Go To All may accept argument in some setups
				("Edit.GoToAll", type_full_name),
		]

		for cmd, arg in commands_to_try:
				try:
						dte.ExecuteCommand(cmd, arg)
				except Exception:
						continue

				t0 = time.time()
				while time.time() - t0 < timeout_sec:
						text = read_active_document_text(dte)
						if text and (f"Type: {type_full_name}" in text or f"class {type_full_name.split('.')[-1]}" in text):
								return text
						time.sleep(0.2)

		return None


def parse_class_tag_and_children_from_text(text: str) -> Tuple[Optional[str], List[Tuple[str, str]]]:
		class_tag = None
		m = CLASS_QNAME_RE.search(text)
		if m:
				class_tag = m.group(1)

		children = [(m.group("type"), m.group("tag")) for m in CHILD_RE_DECOMPILED.finditer(text)]
		return class_tag, children


def load_xml_doc(xml_path: str):
		import xml.etree.ElementTree as ET
		return ET.parse(xml_path).getroot()


def get_member_node(xml_root, type_full_name: str):
		member_name = f"T:{type_full_name}"
		# try exact
		for m in xml_root.findall(".//member"):
				if m.attrib.get("name") == member_name:
						return m
		# fallback for nested types (+) vs (.)
		alt = member_name.replace("+", ".")
		for m in xml_root.findall(".//member"):
				if m.attrib.get("name") == alt:
						return m
		return None


def parse_from_xml_docs(xml_root, type_full_name: str) -> Tuple[Optional[str], List[Tuple[str, str]]]:
		import xml.etree.ElementTree as ET

		node = get_member_node(xml_root, type_full_name)
		if node is None:
				return None, []

		node_xml = ET.tostring(node, encoding="unicode")

		class_tag = None
		m = CLASS_QNAME_RE.search(node_xml)
		if m:
				class_tag = m.group(1)

		children = [(m.group("type"), m.group("tag")) for m in CHILD_RE_XMLDOC.finditer(node_xml)]
		return class_tag, children


def main():
		parser = argparse.ArgumentParser()
		parser.add_argument("--dll", required=True, help="Path to DocumentFormat.OpenXml.dll")
		parser.add_argument("--csv", required=True, help="Output CSV path")
		parser.add_argument("--vs-prog-id", default="VisualStudio.DTE.18.0", help="VS DTE ProgID")
		args = parser.parse_args()

		dll_path = os.path.abspath(args.dll)
		xml_path = os.path.splitext(dll_path)[0] + ".xml"

		if not os.path.exists(xml_path):
				print(f"ERROR: XML doc not found: {xml_path}")
				sys.exit(1)
		if HAS_CLR and not os.path.exists(dll_path):
				print(f"ERROR: DLL not found: {dll_path}")
				sys.exit(1)

		print(f"[1/5] Loading XML docs: {xml_path}")
		xml_root = load_xml_doc(xml_path)

		if HAS_CLR:
				print(f"[2/5] Loading public classes from: {dll_path}")
				setup_assembly_resolver(dll_path)
				try:
						class_names = get_public_classes(dll_path)
				except Exception as ex:
						print(f"WARNING: CLR reflection failed ({ex}). Falling back to XML doc type list.")
						class_names = get_public_classes_from_xml(xml_root)
		else:
				print("[2/5] pythonnet not available (module 'clr' missing). Using XML doc type list.")
				class_names = get_public_classes_from_xml(xml_root)

		total = len(class_names)
		print(f"Found {total} candidate public classes.")

		print(f"[3/5] Connecting to Visual Studio: {args.vs_prog_id}")
		dte = connect_vs_dte(args.vs_prog_id)
		if dte is None:
				print("VS not connected. Will use XML docs only.")
		else:
				print("VS connected. Will try decompiled text first, then XML docs fallback.")

		rows = []
		via_vs = 0
		via_xml = 0
		no_data = 0

		print("[4/5] Extracting mappings...")
		iterator = tqdm(class_names, desc="Classes", unit="class") if tqdm else class_names

		for i, class_name in enumerate(iterator, 1):
				class_tag = None
				children = []

				# Try VS decompiled text first
				text = fetch_decompiled_text_via_vs(dte, class_name) if dte is not None else None
				if text:
						class_tag, children = parse_class_tag_and_children_from_text(text)
						if children:
								via_vs += 1

				# Fallback to XML docs
				if not children:
						class_tag2, children2 = parse_from_xml_docs(xml_root, class_name)
						if class_tag is None:
								class_tag = class_tag2
						children = children2
						if children:
								via_xml += 1

				if not children:
						no_data += 1
						continue

				for child_type, child_tag in children:
						rows.append({
								"OpenXml class name": class_name,
								"xml tag for this class": class_tag or "",
								"OpenXml type of possible child type": child_type,
								"xml tag for this child type": child_tag,
						})

				if tqdm is None and i % 50 == 0:
						print(f"Processed {i}/{total} classes... rows={len(rows)}")

		print("[5/5] Writing CSV...")
		os.makedirs(os.path.dirname(os.path.abspath(args.csv)), exist_ok=True)
		with open(args.csv, "w", newline="", encoding="utf-8-sig") as f:
				writer = csv.DictWriter(
						f,
						fieldnames=[
								"OpenXml class name",
								"xml tag for this class",
								"OpenXml type of possible child type",
								"xml tag for this child type",
						],
				)
				writer.writeheader()
				writer.writerows(rows)

		print("Done.")
		print(f"Rows written: {len(rows)}")
		print(f"Extracted via VS decompiled text: {via_vs}")
		print(f"Extracted via XML docs fallback: {via_xml}")
		print(f"Classes with no child list found: {no_data}")
		print(f"CSV: {os.path.abspath(args.csv)}")


if __name__ == "__main__":
		main()