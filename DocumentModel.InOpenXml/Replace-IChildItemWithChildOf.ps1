param(
	[string]$ProjectRoot = "D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml"
)

$ErrorActionPreference = 'Stop'

function Normalize-ClassDeclaration([string]$decl) {
	$result = $decl
	do {
		$prev = $result
		$result = [regex]::Replace($result, ',\s*,', ', ')
	} while ($result -ne $prev)

	$result = [regex]::Replace($result, ':\s*,', ': ')
	$result = [regex]::Replace($result, ',\s*$', '')
	$result = [regex]::Replace($result, ':\s*$', '')
	$result = [regex]::Replace($result, '\s{2,}', ' ')
	return $result.TrimEnd()
}

$files = Get-ChildItem -Path $ProjectRoot -Recurse -Filter *.cs -File |
	Where-Object { $_.FullName -notmatch '\\bin\\|\\obj\\' }

$updatedFiles = 0
$updatedDeclarations = 0

foreach ($file in $files) {
	$text = $null
	try {
		$text = Get-Content -Path $file.FullName -Raw -ErrorAction Stop
	}
	catch {
		continue
	}

	if ([string]::IsNullOrWhiteSpace($text) -or $text -notmatch 'IChildItem\s*<') {
		continue
	}

	$pattern = '(?ms)^(?<indent>\s*)(?<decl>(?:public|internal|protected|private)\s+(?:abstract\s+|sealed\s+|static\s+|partial\s+)*class\s+[^{\r\n]*(?:\r?\n\s*[^{\r\n]*)*)\s*\{'

	$changedInFile = $false
	$newText = [regex]::Replace($text, $pattern, {
		param($m)

		$indent = $m.Groups['indent'].Value
		$decl = $m.Groups['decl'].Value

		$iChildMatches = [regex]::Matches($decl, 'IChildItem\s*<\s*([^>]+)\s*>')
		if ($iChildMatches.Count -eq 0) {
			return $m.Value
		}

		$types = New-Object System.Collections.Generic.List[string]
		foreach ($mc in $iChildMatches) {
			$t = $mc.Groups[1].Value.Trim()
			if (-not [string]::IsNullOrWhiteSpace($t) -and -not $types.Contains($t)) {
				[void]$types.Add($t)
			}
		}

		if ($types.Count -eq 0) {
			return $m.Value
		}

		$declWithout = [regex]::Replace($decl, '(?<=:|,)\s*IChildItem\s*<\s*[^>]+\s*>\s*(?=,|$)', '')
		$declWithout = Normalize-ClassDeclaration $declWithout

		$attrs = New-Object System.Collections.Generic.List[string]
		foreach ($t in $types) {
			$attrs.Add($indent + '[ChildOf(typeof(' + $t + '))]')
		}

		$script:updatedDeclarations++
		$script:changedInFile = $true

		return (($attrs -join "`r`n") + "`r`n" + $declWithout + ' {')
	})

	if ($newText -ne $text) {
		[System.IO.File]::WriteAllText($file.FullName, $newText, [System.Text.UTF8Encoding]::new($true))
		$updatedFiles++
	}
}

Write-Output "Updated files: $updatedFiles"
Write-Output "Updated class declarations: $updatedDeclarations"
