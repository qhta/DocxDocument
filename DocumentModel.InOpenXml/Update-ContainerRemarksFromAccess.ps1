param(
	[string]$ProjectRoot = "D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml",
	[string]$DatabasePath = "D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml\OpenXmlDatabase.accdb"
)

$ErrorActionPreference = 'Stop'

function Build-RemarksLines([string]$indent, [string[]]$children) {
	$lines = New-Object System.Collections.Generic.List[string]
	$lines.Add($indent + '/// <remarks>')
	$lines.Add($indent + '/// Possible child DocumentModel classes:')
	$lines.Add($indent + '/// <list type="bullet">')
	foreach ($child in $children) {
		$lines.Add($indent + "/// <item><description>$child</description></item>")
	}
	$lines.Add($indent + '/// </list>')
	$lines.Add($indent + '/// </remarks>')
	return $lines.ToArray()
}

function Replace-OrInsertRemarks([string[]]$lines, [int]$classLineIndex, [string[]]$remarksLines) {
	$scan = $classLineIndex - 1
	while ($scan -ge 0) {
		$t = $lines[$scan].Trim()
		if ($t -eq '' -or $t.StartsWith('[') -or $t.StartsWith('#')) {
			$scan--
			continue
		}
		break
	}

	if ($scan -lt 0) { return ,$lines }

	$commentEnd = $scan
	while ($scan -ge 0 -and $lines[$scan].TrimStart().StartsWith('///')) {
		$scan--
	}
	$commentStart = $scan + 1

	if ($commentStart -gt $commentEnd) { return ,$lines }

	$block = @($lines[$commentStart..$commentEnd])

	$remarksStart = -1
	$remarksEnd = -1
	for ($i = 0; $i -lt $block.Count; $i++) {
		if ($block[$i] -match '^\s*///\s*<remarks>\s*$') { $remarksStart = $i; break }
	}
	if ($remarksStart -ge 0) {
		for ($i = $remarksStart + 1; $i -lt $block.Count; $i++) {
			if ($block[$i] -match '^\s*///\s*</remarks>\s*$') { $remarksEnd = $i; break }
		}
	}

	$newBlock = New-Object System.Collections.Generic.List[string]
	if ($remarksStart -ge 0 -and $remarksEnd -ge $remarksStart) {
		for ($i = 0; $i -lt $remarksStart; $i++) { $newBlock.Add($block[$i]) }
		foreach ($r in $remarksLines) { $newBlock.Add($r) }
		for ($i = $remarksEnd + 1; $i -lt $block.Count; $i++) { $newBlock.Add($block[$i]) }
	}
	else {
		$summaryEnd = -1
		for ($i = 0; $i -lt $block.Count; $i++) {
			if ($block[$i] -match '^\s*///\s*</summary>\s*$') { $summaryEnd = $i; break }
		}

		if ($summaryEnd -ge 0) {
			for ($i = 0; $i -le $summaryEnd; $i++) { $newBlock.Add($block[$i]) }
			foreach ($r in $remarksLines) { $newBlock.Add($r) }
			for ($i = $summaryEnd + 1; $i -lt $block.Count; $i++) { $newBlock.Add($block[$i]) }
		}
		else {
			foreach ($b in $block) { $newBlock.Add($b) }
			foreach ($r in $remarksLines) { $newBlock.Add($r) }
		}
	}

	$before = @()
	if ($commentStart -gt 0) { $before = $lines[0..($commentStart - 1)] }
	$after = @()
	if ($commentEnd + 1 -le $lines.Count - 1) { $after = $lines[($commentEnd + 1)..($lines.Count - 1)] }

	return @($before + $newBlock.ToArray() + $after)
}

$connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=$DatabasePath;Persist Security Info=False;"
$conn = New-Object System.Data.OleDb.OleDbConnection($connStr)
$conn.Open()

try {
	$cmd = $conn.CreateCommand()
	$cmd.CommandText = @"
SELECT m.ClassName AS ParentClass, c.ClassName AS ChildClass
FROM DocumentModelClassChildMapping AS m
INNER JOIN DocumentModelClasses AS c ON m.ChildClass = c.ID
ORDER BY m.ClassName, c.ClassName
"@

	$dt = New-Object System.Data.DataTable
	[void](New-Object System.Data.OleDb.OleDbDataAdapter($cmd)).Fill($dt)

	$childrenByParent = @{}
	foreach ($row in $dt.Rows) {
		$parent = [string]$row.ParentClass
		$child = [string]$row.ChildClass
		if (-not $childrenByParent.ContainsKey($parent)) {
			$childrenByParent[$parent] = New-Object System.Collections.Generic.HashSet[string]
		}
		[void]$childrenByParent[$parent].Add($child)
	}

	$csFiles = Get-ChildItem -Path $ProjectRoot -Recurse -Filter *.cs -File |
		Where-Object { $_.FullName -notmatch '\\bin\\|\\obj\\' }

	$classToFile = @{}
	foreach ($f in $csFiles) {
		$raw = $null
		try { $raw = Get-Content -Path $f.FullName -Raw -ErrorAction Stop } catch { continue }
		if ([string]::IsNullOrWhiteSpace($raw)) { continue }

		$nsMatch = [regex]::Match($raw, '(?m)^\s*namespace\s+([A-Za-z0-9_\.]+)\s*;')
		if (-not $nsMatch.Success) { continue }
		$ns = $nsMatch.Groups[1].Value

		$classMatches = [regex]::Matches($raw, '(?m)^\s*(?:public|internal)\s+(?:sealed\s+|abstract\s+|partial\s+)*class\s+([A-Za-z_][A-Za-z0-9_]*)')
		foreach ($cm in $classMatches) {
			$name = $cm.Groups[1].Value
			$fq = "$ns.$name"
			if (-not $classToFile.ContainsKey($fq)) {
				$classToFile[$fq] = $f.FullName
			}
		}
	}

	$updated = 0
	$missing = 0

	foreach ($parent in $childrenByParent.Keys) {
		if (-not $classToFile.ContainsKey($parent)) {
			$missing++
			continue
		}

		$file = $classToFile[$parent]
		$lines = Get-Content -Path $file

		$shortName = $parent.Substring($parent.LastIndexOf('.') + 1)
		$classLineIndex = -1
		for ($i = 0; $i -lt $lines.Count; $i++) {
			if ($lines[$i] -match ('\bclass\s+' + [regex]::Escape($shortName) + '\b')) {
				$classLineIndex = $i
				break
			}
		}
		if ($classLineIndex -lt 0) {
			$missing++
			continue
		}

		$indent = ''
		$scan = $classLineIndex - 1
		while ($scan -ge 0) {
			if ($lines[$scan] -match '^(\s*)///') { $indent = $Matches[1]; break }
			$scan--
		}

		$children = @($childrenByParent[$parent] | Sort-Object)
		$remarksLines = Build-RemarksLines -indent $indent -children $children

		$newLines = Replace-OrInsertRemarks -lines $lines -classLineIndex $classLineIndex -remarksLines $remarksLines

		if (([string]::Join("`n", $newLines)) -ne ([string]::Join("`n", $lines))) {
			[System.IO.File]::WriteAllLines($file, $newLines, [System.Text.UTF8Encoding]::new($true))
			$updated++
		}
	}

	Write-Output "Updated files: $updated"
	Write-Output "Parents without source match: $missing"
}
finally {
	$conn.Close()
}
