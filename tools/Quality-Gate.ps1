<#
.SYNOPSIS
  Risk-based pass/fail gate for a test run.
.DESCRIPTION
  Reads a TRX file, labels every failed test Major or Minor using config/quality-gate.json
  (regex on the test name), and fails the build when failures exceed the limits.
.EXAMPLE
  .\tools\Quality-Gate.ps1 -TrxPath TestResults\results.trx -MaxMajor 0 -MaxMinor 5
#>
param(
  [Parameter(Mandatory)][string]$TrxPath,
  [string]$ConfigPath = "$PSScriptRoot\..\config\quality-gate.json",
  [int]$MaxMajor = 0,
  [int]$MaxMinor = 5
)
$cfg = Get-Content $ConfigPath -Raw | ConvertFrom-Json
[xml]$trx = Get-Content $TrxPath -Raw
$failed = @($trx.TestRun.Results.UnitTestResult | Where-Object { $_.outcome -eq 'Failed' })

function Get-Severity([string]$name) {
  foreach ($p in $cfg.minorPatterns) { if ($name -match $p) { return 'Minor' } }
  foreach ($p in $cfg.majorPatterns) { if ($name -match $p) { return 'Major' } }
  return $cfg.defaultSeverity
}

$major = 0; $minor = 0
foreach ($f in $failed) {
  $sev = Get-Severity $f.testName
  if ($sev -eq 'Major') { $major++ } else { $minor++ }
  Write-Host ("[{0}] {1}" -f $sev, $f.testName)
}
Write-Host "Failed: Major=$major (max $MaxMajor), Minor=$minor (max $MaxMinor)"
if ($major -gt $MaxMajor -or $minor -gt $MaxMinor) { Write-Host "QUALITY GATE: FAILED"; exit 1 }
Write-Host "QUALITY GATE: PASSED"
