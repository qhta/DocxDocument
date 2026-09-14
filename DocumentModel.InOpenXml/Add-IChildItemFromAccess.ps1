param(
  [string]$ProjectRoot = "D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml",
  [string]$DatabasePath = "D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml\OpenXmlDatabase.accdb"
)

$ErrorActionPreference = 'Stop'

function Add-InterfacesToDeclaration([string]$declWithBrace, [string[]]$interfaces) {
  if ([string]::IsNullOrWhiteSpace($declWithBrace) -or $interfaces.Count -eq 0) {
    return $declWithBrace
  }

  $bracePos = $declWithBrace.LastIndexOf('{')
  if ($bracePos -lt 0) { return $declWithBrace }

  $header = $declWithBrace.Substring(0, $bracePos).TrimEnd()
  $tail = $declWithBrace.Substring($bracePos)

  foreach ($iface in $interfaces) {
    if ($header -match ('\bIChildItem\s*<\s*' + [regex]::Escape($iface.Substring('IChildItem<'.Length, $iface.Length - 'IChildItem<'.Length - 1)) + '\s*>')) {
      continue
    }

    $whereMatch = [regex]::Match($header, '\swhere\s+[A-Za-z_]')
    if ($whereMatch.Success) {
      $basePart = $header.Substring(0, $whereMatch.Index).TrimEnd()
      $wherePart = $header.Substring($whereMatch.Index)
      if ($basePart.Contains(':')) {
        $basePart += ', ' + $iface
      }
      else {
        $basePart += ' : ' + $iface
      }
      $header = $basePart + $wherePart
    }
    else {
      if ($header.Contains(':')) {
        $header += ', ' + $iface
      }
      else {
        $header += ' : ' + $iface
      }
    }
  }

  return $header + ' ' + $tail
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
    Where-Object { $_.FullName -notmatch '\\bin\\|\\obj\\' }

  $classMap = @{}
  $fileTexts = @{}

  foreach ($f in $csFiles) {
    $text = $null
    try { $text = Get-Content -Path $f.FullName -Raw -ErrorAction Stop } catch { continue }
    if ([string]::IsNullOrWhiteSpace($text)) { continue }

    $nsMatch = [regex]::Match($text, '(?m)^\s*namespace\s+([A-Za-z0-9_\.]+)\s*;')
    if (-not $nsMatch.Success) { continue }
    $ns = $nsMatch.Groups[1].Value

    $fileTexts[$f.FullName] = $text

    $declMatches = [regex]::Matches($text, '(?ms)^\s*(?:public|internal)\s+(?:abstract\s+|sealed\s+|static\s+|partial\s+)*class\s+([A-Za-z_][A-Za-z0-9_]*)(?:<[^\{>\r\n]*>)?[^\{]*\{')
    foreach ($m in $declMatches) {
      $short = $m.Groups[1].Value
      $fq = "$ns.$short"
      if (-not $classMap.ContainsKey($fq)) {
        $classMap[$fq] = [PSCustomObject]@{
          File = $f.FullName
          Start = $m.Index
          Length = $m.Length
          Decl = $m.Value
        }
      }
    }
  }

  $changesByFile = @{}
  $missing = 0

  foreach ($childFq in $parentsByChild.Keys) {
    if (-not $classMap.ContainsKey($childFq)) {
      $missing++
      continue
    }

    $entry = $classMap[$childFq]
    $ifaces = @($parentsByChild[$childFq] | Sort-Object | ForEach-Object { "IChildItem<global::$_>" })
    $newDecl = Add-InterfacesToDeclaration -declWithBrace $entry.Decl -interfaces $ifaces

    if ($newDecl -ne $entry.Decl) {
      if (-not $changesByFile.ContainsKey($entry.File)) {
        $changesByFile[$entry.File] = New-Object System.Collections.Generic.List[object]
      }
      [void]$changesByFile[$entry.File].Add([PSCustomObject]@{ Start = $entry.Start; Length = $entry.Length; NewDecl = $newDecl })
    }
  }

  $updatedFiles = 0
  foreach ($file in $changesByFile.Keys) {
    $text = $fileTexts[$file]
    $changes = @($changesByFile[$file] | Sort-Object Start -Descending)
    foreach ($c in $changes) {
      $text = $text.Substring(0, $c.Start) + $c.NewDecl + $text.Substring($c.Start + $c.Length)
    }
    [System.IO.File]::WriteAllText($file, $text, [System.Text.UTF8Encoding]::new($true))
    $updatedFiles++
  }

  Write-Output "Updated files: $updatedFiles"
  Write-Output "Child classes not found in source: $missing"
}
finally {
  $conn.Close()
}
