param(
	[string]$ProjectRoot = "D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml"
)

$ErrorActionPreference = 'Stop'

$aliasToNs = @{
	DMCUI = "DocumentModel.CustomUI"
	DMCX  = "DocumentModel.CustomXml"
	DMD   = "DocumentModel.Drawings"
	DMDO  = "DocumentModel.Drawings.Office"
	DMM   = "DocumentModel.Math"
	DMDPR = "DocumentModel.DocumentProperties"
	DMPr  = "DocumentModel.Properties"
	DMT   = "DocumentModel.Themes"
	DMV   = "DocumentModel.Vml"
	DMW   = "DocumentModel.Wordprocessing"
	DMWD  = "DocumentModel.Wordprocessing.Drawings"
	DMWV  = "DocumentModel.Wordprocessing.Vml"
	DM    = "DocumentModel"
}

$files = Get-ChildItem -Path $ProjectRoot -Recurse -Filter *.cs -File |
	Where-Object { $_.FullName -notmatch '\\bin\\|\\obj\\|\\Generated\\ChildItems\\' }

$updated = 0

foreach ($file in $files) {
	$text = Get-Content -Path $file.FullName -Raw
	if ([string]::IsNullOrWhiteSpace($text)) { continue }

	$nsMatch = [regex]::Match($text, '(?m)^\s*namespace\s+([A-Za-z0-9_\.]+)\s*;')
	if (-not $nsMatch.Success) { continue }

	$namespaceName = $nsMatch.Groups[1].Value
	$alias = $null
	foreach ($k in $aliasToNs.Keys) {
		if ($aliasToNs[$k] -eq $namespaceName) {
			$alias = $k
			break
		}
	}

	if ([string]::IsNullOrWhiteSpace($alias)) { continue }

	$original = $text
	$pattern = 'DM\.IChildItem<' + [regex]::Escape($alias) + '\.([A-Za-z_][A-Za-z0-9_]*)>'
	$text = [regex]::Replace($text, $pattern, 'DM.IChildItem<$1>')

	if ($text -ne $original) {
		[System.IO.File]::WriteAllText($file.FullName, $text, [System.Text.UTF8Encoding]::new($true))
		$updated++
	}
}

Write-Output "Updated files: $updated"
