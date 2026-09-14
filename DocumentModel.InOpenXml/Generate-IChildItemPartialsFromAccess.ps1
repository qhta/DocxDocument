param(
	[string]$ProjectRoot = "D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml",
	[string]$DatabasePath = "D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml\OpenXmlDatabase.accdb"
)

$ErrorActionPreference = 'Stop'

function Convert-ToAliasTypeName([string]$fullName) {
	if ([string]::IsNullOrWhiteSpace($fullName)) { return $fullName }

	$prefixMap = @(
		@{ Prefix = 'DocumentModel.CustomUI.'; Alias = 'DMCUI.' },
		@{ Prefix = 'DocumentModel.Wordprocessing.Drawings.'; Alias = 'DMWD.' },
		@{ Prefix = 'DocumentModel.Wordprocessing.Vml.'; Alias = 'DMWV.' },
		@{ Prefix = 'DocumentModel.Drawings.Office.'; Alias = 'DMDO.' },
		@{ Prefix = 'DocumentModel.DocumentProperties.'; Alias = 'DMDPR.' },
		@{ Prefix = 'DocumentModel.CustomXml.'; Alias = 'DMCX.' },
		@{ Prefix = 'DocumentModel.Drawings.'; Alias = 'DMD.' },
		@{ Prefix = 'DocumentModel.Wordprocessing.'; Alias = 'DMW.' },
		@{ Prefix = 'DocumentModel.Math.'; Alias = 'DMM.' },
		@{ Prefix = 'DocumentModel.Properties.'; Alias = 'DMPr.' },
		@{ Prefix = 'DocumentModel.Themes.'; Alias = 'DMT.' },
		@{ Prefix = 'DocumentModel.Vml.'; Alias = 'DMV.' },
		@{ Prefix = 'DocumentModel.'; Alias = 'DM.' }
	)

	foreach ($item in $prefixMap) {
		if ($fullName.StartsWith($item.Prefix)) {
			return $item.Alias + $fullName.Substring($item.Prefix.Length)
		}
	}

	return $fullName
}

$outRoot = Join-Path $ProjectRoot "Generated\ChildItems"
if (Test-Path $outRoot) {
	Remove-Item -Path $outRoot -Recurse -Force
}
New-Item -ItemType Directory -Path $outRoot | Out-Null

$connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=$DatabasePath;Persist Security Info=False;"
$conn = New-Object System.Data.OleDb.OleDbConnection($connStr)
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
		$parent = [string]$row.ParentClass
		$child = [string]$row.ChildClass

		if ([string]::IsNullOrWhiteSpace($parent) -or [string]::IsNullOrWhiteSpace($child)) { continue }
		if ($parent.Contains('<') -or $parent.Contains('>')) { continue }

		if (-not $parentsByChild.ContainsKey($child)) {
			$parentsByChild[$child] = New-Object System.Collections.Generic.HashSet[string]
		}
		[void]$parentsByChild[$child].Add($parent)
	}

	$csFiles = Get-ChildItem -Path $ProjectRoot -Recurse -Filter *.cs -File |
		Where-Object { $_.FullName -notmatch '\\bin\\|\\obj\\|\\Generated\\ChildItems\\' }

	$classInfoByFq = @{}

	foreach ($f in $csFiles) {
		$text = $null
		try { $text = Get-Content -Path $f.FullName -Raw -ErrorAction Stop } catch { continue }
		if ([string]::IsNullOrWhiteSpace($text)) { continue }

		$nsMatch = [regex]::Match($text, '(?m)^\s*namespace\s+([A-Za-z0-9_\.]+)\s*;')
		if (-not $nsMatch.Success) { continue }
		$ns = $nsMatch.Groups[1].Value

		$declMatches = [regex]::Matches($text, '(?ms)^\s*(?<mods>(?:public|internal|protected|private|abstract|sealed|static|partial|\s)+)class\s+(?<name>[A-Za-z_][A-Za-z0-9_]*)(?<tp>\s*<[^>{}\r\n]*>)?[^\{]*\{')
		foreach ($m in $declMatches) {
			$modsRaw = $m.Groups['mods'].Value
			if ($modsRaw -notmatch '\bpartial\b') { continue }

			$name = $m.Groups['name'].Value
			$tp = $m.Groups['tp'].Value
			$fq = "$ns.$name"

			$access = 'internal'
			if ($modsRaw -match '\bpublic\b') { $access = 'public' }
			elseif ($modsRaw -match '\binternal\b') { $access = 'internal' }
			elseif ($modsRaw -match '\bprotected\b') { $access = 'protected' }
			elseif ($modsRaw -match '\bprivate\b') { $access = 'private' }

			$kindMods = @()
			if ($modsRaw -match '\babstract\b') { $kindMods += 'abstract' }
			if ($modsRaw -match '\bsealed\b') { $kindMods += 'sealed' }
			if ($modsRaw -match '\bstatic\b') { $kindMods += 'static' }

			if (-not $classInfoByFq.ContainsKey($fq)) {
				$classInfoByFq[$fq] = [PSCustomObject]@{
					Namespace = $ns
					Access = $access
					KindModifiers = $kindMods
					Name = $name
					TypeParams = $tp
					SourceText = $text
				}
			}
		}
	}

	$generated = 0
	$missing = 0

	foreach ($childFq in $parentsByChild.Keys) {
		if (-not $classInfoByFq.ContainsKey($childFq)) {
			$missing++
			continue
		}

		$info = $classInfoByFq[$childFq]
		$interfaces = New-Object System.Collections.Generic.List[string]

		foreach ($parentFq in ($parentsByChild[$childFq] | Sort-Object)) {
			$parentShort = $parentFq.Substring($parentFq.LastIndexOf('.') + 1)
			$hasShort = [regex]::IsMatch($info.SourceText, ('IChildItem\s*<\s*' + [regex]::Escape($parentShort) + '\s*>'))
			$hasFq = [regex]::IsMatch($info.SourceText, ('IChildItem\s*<\s*(?:global::)?' + [regex]::Escape($parentFq) + '\s*>'))
			if (-not $hasShort -and -not $hasFq) {
				$parentAliasName = Convert-ToAliasTypeName $parentFq
				[void]$interfaces.Add("DM.IChildItem<$parentAliasName>")
			}
		}

		if ($interfaces.Count -eq 0) { continue }

		$nsPath = Join-Path $outRoot ($info.Namespace -replace '^DocumentModel\.?', '' -replace '\.', '\\')
		if (-not (Test-Path $nsPath)) {
			New-Item -ItemType Directory -Path $nsPath -Force | Out-Null
		}

		$modPrefix = @($info.Access) + $info.KindModifiers + @('partial class')
		$header = ($modPrefix -join ' ') + ' ' + $info.Name + $info.TypeParams + ' : ' + ([string]::Join(', ', $interfaces))

		$content = @"
#nullable enable

namespace $($info.Namespace);

$header
{
}
"@

		$outFile = Join-Path $nsPath ($info.Name + '.IChildItem.g.cs')
		[System.IO.File]::WriteAllText($outFile, $content, [System.Text.UTF8Encoding]::new($true))
		$generated++
	}

	Write-Output "Generated partial files: $generated"
	Write-Output "Child classes not found as partial classes: $missing"
}
finally {
	$conn.Close()
}
