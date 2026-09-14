param(
	[string]$ProjectRoot = "D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml"
)

$ErrorActionPreference = 'Stop'

$generatedRoot = Join-Path $ProjectRoot "Generated\ChildItems"
if (-not (Test-Path $generatedRoot)) {
	Write-Output "Generated folder not found: $generatedRoot"
	exit 0
}

function Add-InterfacesToDeclaration([string]$declaration, [string[]]$interfaces) {
	$whereMatch = [regex]::Match($declaration, '\swhere\s+[A-Za-z_]')
	if ($whereMatch.Success) {
		$core = $declaration.Substring(0, $whereMatch.Index)
		$wherePart = $declaration.Substring($whereMatch.Index)
	}
	else {
		$core = $declaration
		$wherePart = ''
	}

	foreach ($iface in $interfaces) {
		if ([string]::IsNullOrWhiteSpace($iface)) { continue }

		$ifaceType = $iface
		if ($ifaceType.StartsWith('DM.IChildItem<')) {
			$ifaceType = $ifaceType.Substring('DM.IChildItem<'.Length)
			$ifaceType = $ifaceType.Substring(0, $ifaceType.Length - 1)
		}

		$duplicate = $core.Contains($iface) -or [regex]::IsMatch($core, ('\bIChildItem\s*<\s*' + [regex]::Escape($ifaceType) + '\s*>'))
		if ($duplicate) { continue }

		if ($core.Contains(':')) {
			$core += ', ' + $iface
		}
		else {
			$core += ' : ' + $iface
		}
	}

	return $core + $wherePart
}

$sourceFiles = Get-ChildItem -Path $ProjectRoot -Recurse -Filter *.cs -File |
	Where-Object { $_.FullName -notmatch '\\bin\\|\\obj\\|\\Generated\\ChildItems\\' }

$classMap = @{}
foreach ($f in $sourceFiles) {
	$text = $null
	try { $text = Get-Content -Path $f.FullName -Raw -ErrorAction Stop } catch { continue }
	if ([string]::IsNullOrWhiteSpace($text)) { continue }

	$nsMatch = [regex]::Match($text, '(?m)^\s*namespace\s+([A-Za-z0-9_\.]+)\s*;')
	if (-not $nsMatch.Success) { continue }
	$ns = $nsMatch.Groups[1].Value

	$matches = [regex]::Matches($text, '(?ms)^\s*(?:public|internal|protected|private)\s+(?:abstract\s+|sealed\s+|static\s+|partial\s+)*class\s+([A-Za-z_][A-Za-z0-9_]*)(\s*<[^\{\r\n>]+>)?[^\{]*\{')
	foreach ($m in $matches) {
		$name = $m.Groups[1].Value
		$fq = "$ns.$name"
		if (-not $classMap.ContainsKey($fq)) {
			$classMap[$fq] = [PSCustomObject]@{ File = $f.FullName }
		}
	}
}

$updated = 0
$notFound = 0

$generatedFiles = Get-ChildItem -Path $generatedRoot -Recurse -Filter *.IChildItem.g.cs -File
foreach ($gf in $generatedFiles) {
	$gtext = Get-Content -Path $gf.FullName -Raw
	if ([string]::IsNullOrWhiteSpace($gtext)) { continue }

	$nsMatch = [regex]::Match($gtext, '(?m)^\s*namespace\s+([A-Za-z0-9_\.]+)\s*;')
	if (-not $nsMatch.Success) { continue }
	$ns = $nsMatch.Groups[1].Value

	$declMatch = [regex]::Match($gtext, '(?ms)^\s*(?:public|internal|protected|private)\s+partial\s+class\s+([A-Za-z_][A-Za-z0-9_]*)(?:\s*<[^>{}\r\n]*>)?\s*:\s*(.*?)\s*\{')
	if (-not $declMatch.Success) { continue }

	$name = $declMatch.Groups[1].Value
	$ifacePart = $declMatch.Groups[2].Value.Trim()
	if ([string]::IsNullOrWhiteSpace($ifacePart)) { continue }

	$interfaces = @($ifacePart -split '\s*,\s*' | Where-Object { $_ -ne '' })

	$fq = "$ns.$name"
	if (-not $classMap.ContainsKey($fq)) {
		$notFound++
		continue
	}

	$sourcePath = $classMap[$fq].File
	$stext = Get-Content -Path $sourcePath -Raw

	$pattern = '(?ms)(^\s*(?:public|internal|protected|private)\s+(?:abstract\s+|sealed\s+|static\s+|partial\s+)*class\s+' + [regex]::Escape($name) + '(?:\s*<[^\{\r\n>]+>)?[^\{]*)(\{)'
	$m2 = [regex]::Match($stext, $pattern)
	if (-not $m2.Success) {
		$notFound++
		continue
	}

	$decl = $m2.Groups[1].Value.TrimEnd()
	$newDecl = Add-InterfacesToDeclaration -declaration $decl -interfaces $interfaces
	if ($newDecl -eq $decl) { continue }

	$replacement = $newDecl + ' ' + $m2.Groups[2].Value
	$stext = $stext.Substring(0, $m2.Groups[1].Index) + $replacement + $stext.Substring($m2.Groups[2].Index + $m2.Groups[2].Length)

	[System.IO.File]::WriteAllText($sourcePath, $stext, [System.Text.UTF8Encoding]::new($true))
	$updated++
}

Write-Output "Updated source files: $updated"
Write-Output "Generated entries without source match: $notFound"
