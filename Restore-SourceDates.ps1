$ErrorActionPreference = 'Stop'
foreach ($entry in Import-Csv -LiteralPath "$PSScriptRoot/SourceDates.csv") {
    $file = Get-Item -LiteralPath (Join-Path $PSScriptRoot $entry.ProjectFile)
    if (!$file.FullName.StartsWith("$PSScriptRoot\", [StringComparison]::OrdinalIgnoreCase)) { throw 'Unexpected file path' }
    $file.CreationTimeUtc = [DateTimeOffset]::Parse($entry.CreatedUtc).UtcDateTime
    $file.LastWriteTimeUtc = [DateTimeOffset]::Parse($entry.ModifiedUtc).UtcDateTime
}
