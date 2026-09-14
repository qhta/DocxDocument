param(
	[string]$ProjectRoot = "D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml",
	[string]$DatabasePath = "D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml\OpenXmlDatabase.accdb"
)

$ErrorActionPreference = 'Stop'

function Convert-ParentTypeRef([string]$parentFq, [string]$currentNamespace) {
	if ([string]::IsNullOrWhiteSpace($parentFq)) { return $null }

	$genericSuffix = ''
	$baseName = $parentFq
	$lt = $parentFq.IndexOf('<')
	if ($lt -ge 0) {
		$baseName = $parentFq.Substring(0, $lt)
		$genericSuffix = '<>'
	}

	$lastDot = $baseName.LastIndexOf('.')
	if ($lastDot -lt 0) { return $baseName + $genericSuffix }

	$parentNs = $baseName.Substring(0, $lastDot)
	$shortName = $baseName.Substring($lastDot + 1)

	if ($parentNs -eq $currentNamespace) {
		return $shortName + $genericSuffix
	}

	$map = @(
		@{ Prefix = 'DocumentModel.Wordprocessing.Drawings.'; Alias = 'DMWD.' },
		@{ Prefix = 'DocumentModel.Wordprocessing.Vml.'; Alias = 'DMWV.' },
		@{ Prefix = 'DocumentModel.Wordprocessing.'; Alias = 'DMW.' },
		@{ Prefix = 'DocumentModel.Drawings.Office.'; Alias = 'DMDO.' },
		@{ Prefix = 'DocumentModel.Drawings.'; Alias = 'DMD.' },
		@{ Prefix = 'DocumentModel.DocumentProperties.'; Alias = 'DMDPR.' },
		@{ Prefix = 'DocumentModel.CustomXml.'; Alias = 'DMCX.' },
		@{ Prefix = 'DocumentModel.Math.'; Alias = 'DMM.' },
		@{ Prefix = 'DocumentModel.Properties.'; Alias = 'DMPr.' },
		@{ Prefix = 'DocumentModel.Themes.'; Alias = 'DMT.' },
		@{ Prefix = 'DocumentModel.Vml.'; Alias = 'DMV.' },
		@{ Prefix = 'DocumentModel.'; Alias = 'DM.' }
	)

	foreach ($item in $map) {
		if ($baseName.StartsWith($item.Prefix)) {
			return $item.Alias + $baseName.Substring($item.Prefix.Length) + $genericSuffix
		}
	}

	return $baseName + $genericSuffix
}

$conn = New-Object System.Data.OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=$DatabasePath;Persist Security Info=False;")
$conn.Open()

try {
	$cmd = $conn.CreateCommand()
	$cmd.CommandText = @"
SELECT m.ClassName AS ParentClass, c.ClassName AS ChildClass
FROM DocumentModelClassChildMapping AS m
INNER JOIN DocumentModelClasses AS c ON m.ChildClass = c.ID
ORDER BY c.ClassName, m.ClassName
"@

	$dt = New-Object System.Data.DataTable
	[void](New-Object System.Data.OleDb.OleDbDataAdapter($cmd)).Fill($dt)

	$parentsByChild = @{}
	foreach ($row in $dt.Rows) {
		$child = [string]$row.ChildClass
		$parent = [string]$row.ParentClass
		if ([string]::IsNullOrWhiteSpace($child) -or [string]::IsNullOrWhiteSpace($parent)) { continue }

		if (-not $parentsByChild.ContainsKey($child)) {
			$parentsByChild[$child] = New-Object System.Collections.Generic.HashSet[string]
		}
		[void]$parentsByChild[$child].Add($parent)
	}

	$files = Get-ChildItem -Path $ProjectRoot -Recurse -Filter *.cs -File |
		Where-Object { $_.FullName -notmatch '\\bin\\|\\obj\\|\\Generated\\' }

	$updatedFiles = 0
	$updatedClasses = 0

	foreach ($file in $files) {
		$text = $null
		try { $text = Get-Content -Path $file.FullName -Raw -ErrorAction Stop } catch { continue }
		if ([string]::IsNullOrWhiteSpace($text)) { continue }

		$nsMatch = [regex]::Match($text, '(?m)^\s*namespace\s+([A-Za-z0-9_\.]+)\s*;')
		if (-not $nsMatch.Success) { continue }
		$currentNs = $nsMatch.Groups[1].Value

		$changedInFile = $false

		$pattern = '(?ms)^(?<attrs>(?:\s*\[[^\r\n]+\]\s*\r?\n)*)?(?<indent>\s*)(?<decl>(?:public|internal|protected|private)\s+(?:abstract\s+|sealed\s+|static\s+|partial\s+)*class\s+(?:\r?\n\s*)?(?<name>[A-Za-z_][A-Za-z0-9_]*))'

		$newText = [regex]::Replace($text, $pattern, {
			param($m)

			$name = $m.Groups['name'].Value
			$childFq = "$currentNs.$name"
			if (-not $parentsByChild.ContainsKey($childFq)) {
				return $m.Value
			}

			$indent = $m.Groups['indent'].Value
			$attrs = $m.Groups['attrs'].Value
			$decl = $m.Groups['decl'].Value

			$toAdd = New-Object System.Collections.Generic.List[string]
			foreach ($parent in ($parentsByChild[$childFq] | Sort-Object)) {
				$typeRef = Convert-ParentTypeRef -parentFq $parent -currentNamespace $currentNs
				if ([string]::IsNullOrWhiteSpace($typeRef)) { continue }

				$attrText = "[ChildOf(typeof($typeRef))]"
				if ($attrs -match [regex]::Escape($attrText)) { continue }

				[void]$toAdd.Add($indent + $attrText)
			}

			if ($toAdd.Count -eq 0) {
				return $m.Value
			}

			$script:updatedClasses++
			$script:changedInFile = $true
			return ($attrs + ($toAdd -join "`r`n") + "`r`n" + $indent + $decl)
		})

		if ($newText -ne $text) {
			[System.IO.File]::WriteAllText($file.FullName, $newText, [System.Text.UTF8Encoding]::new($true))
			$updatedFiles++
		}
	}

	Write-Output "Updated files: $updatedFiles"
	Write-Output "Updated classes: $updatedClasses"
}
finally {
	$conn.Close()
}
