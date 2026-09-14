param(
  [string]$ProjectRoot = "D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml",
  [string]$DatabasePath = "D:\OneDrive\VS\Projects\DocxDocument\DocumentModel.InOpenXml\OpenXmlDatabase.accdb"
)

$ErrorActionPreference = 'Stop'

function Escape-Xml([string]$value) {
  if ($null -eq $value) { return '' }
  return [System.Security.SecurityElement]::Escape($value)
}

function Get-NamespaceFolder([string]$ns, [string]$root) {
  $relative = if ($ns -eq 'DocumentModel') { '' } else { $ns -replace '^DocumentModel\.', '' }
  if ([string]::IsNullOrWhiteSpace($relative)) { return $root }

  $candidate = Join-Path $root ($relative -replace '\.', '\\')
  if (Test-Path $candidate) {
    return $candidate
  }

  return $root
}

$connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=$DatabasePath;Persist Security Info=False;"
$conn = New-Object System.Data.OleDb.OleDbConnection($connStr)
$conn.Open()

try {
  $namespacesDt = New-Object System.Data.DataTable
  $cmd = $conn.CreateCommand()
  $cmd.CommandText = "SELECT Namespace FROM DocumentModelNamespaces ORDER BY Namespace"
  [void](New-Object System.Data.OleDb.OleDbDataAdapter($cmd)).Fill($namespacesDt)

  $classesDt = New-Object System.Data.DataTable
  $cmd = $conn.CreateCommand()
  $cmd.CommandText = "SELECT ID, ClassName, Namespace FROM DocumentModelClasses"
  [void](New-Object System.Data.OleDb.OleDbDataAdapter($cmd)).Fill($classesDt)

  $mapDt = New-Object System.Data.DataTable
  $cmd = $conn.CreateCommand()
  $cmd.CommandText = "SELECT ClassName, ChildClass FROM DocumentModelClassChildMapping"
  [void](New-Object System.Data.OleDb.OleDbDataAdapter($cmd)).Fill($mapDt)

  $idToClass = @{}
  $classToNs = @{}
  foreach ($row in $classesDt.Rows) {
    $idToClass[[int]$row.ID] = [string]$row.ClassName
    $classToNs[[string]$row.ClassName] = [string]$row.Namespace
  }

  foreach ($nsRow in $namespacesDt.Rows) {
    $ns = [string]$nsRow.Namespace

    $nsClasses = @(
      $classesDt.Rows |
      Where-Object { [string]$_.Namespace -eq $ns } |
      ForEach-Object { [string]$_.ClassName }
    )

    if ($nsClasses.Count -eq 0) { continue }

    $nsClassSet = @{}
    foreach ($c in $nsClasses) { $nsClassSet[$c] = $true }

    $links = New-Object System.Collections.Generic.HashSet[string]
    $nodes = New-Object System.Collections.Generic.HashSet[string]

    foreach ($c in $nsClasses) { [void]$nodes.Add($c) }

    foreach ($rel in $mapDt.Rows) {
      $parent = [string]$rel.ClassName
      if (-not $nsClassSet.ContainsKey($parent)) { continue }

      $childId = [int]$rel.ChildClass
      if (-not $idToClass.ContainsKey($childId)) { continue }

      $child = $idToClass[$childId]
      [void]$nodes.Add($child)
      [void]$links.Add("$parent`n$child")
    }

    $folder = Get-NamespaceFolder -ns $ns -root $ProjectRoot
    if (-not (Test-Path $folder)) { $folder = $ProjectRoot }

    $safeName = ($ns -replace '^DocumentModel\.', '')
    if ([string]::IsNullOrWhiteSpace($safeName)) { $safeName = 'DocumentModel' }
    $safeName = $safeName -replace '[^A-Za-z0-9\._-]', '_'

    $outPath = Join-Path $folder ("_" + $safeName + ".Containment.dgml")

    $nodeLines = @()
    foreach ($node in ($nodes | Sort-Object)) {
      $cat = if ($classToNs.ContainsKey($node) -and $classToNs[$node] -eq $ns) { 'InNamespace' } else { 'External' }
      $nodeLines += ('    <Node Id="{0}" Label="{0}" Category="{1}" />' -f (Escape-Xml $node), $cat)
    }

    $linkLines = @()
    foreach ($item in ($links | Sort-Object)) {
      $parts = $item -split "`n", 2
      $src = Escape-Xml $parts[0]
      $tgt = Escape-Xml $parts[1]
      $linkLines += ('    <Link Source="{0}" Target="{1}" Category="Contains" />' -f $src, $tgt)
    }

    $dgml = @"
<?xml version="1.0" encoding="utf-8"?>
<DirectedGraph xmlns="http://schemas.microsoft.com/vs/2009/dgml">
  <Nodes>
$($nodeLines -join "`r`n")
  </Nodes>
  <Links>
$($linkLines -join "`r`n")
  </Links>
  <Categories>
    <Category Id="Contains" Label="Contains" />
    <Category Id="InNamespace" Label="In Namespace" />
    <Category Id="External" Label="External Child" />
  </Categories>
  <Styles>
    <Style TargetType="Node" GroupLabel="In Namespace" ValueLabel="True">
      <Condition Expression="HasCategory('InNamespace')" />
      <Setter Property="Background" Value="#FFBFEFFF" />
    </Style>
    <Style TargetType="Node" GroupLabel="External Child" ValueLabel="True">
      <Condition Expression="HasCategory('External')" />
      <Setter Property="Background" Value="#FFF4F4F4" />
    </Style>
  </Styles>
</DirectedGraph>
"@

    [System.IO.File]::WriteAllText($outPath, $dgml, [System.Text.UTF8Encoding]::new($true))
    Write-Output "Generated: $outPath"
  }
}
finally {
  $conn.Close()
}
