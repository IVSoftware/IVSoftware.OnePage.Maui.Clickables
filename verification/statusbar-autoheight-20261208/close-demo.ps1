# Gracefully close only the known demo instance before rebuilding its Windows files.
[CmdletBinding()]
param([Parameter(Mandatory)][int]$ExpectedProcessId)
$ErrorActionPreference = 'Stop'
$expectedExecutable = 'D:\Codex\IVSoftware\OnePage (Prisma)\IVSoftware.OnePage.Maui.Clickables\IVSoftware.OnePage.Maui.OPClickableStack.Demo\bin\Debug\net10.0-windows10.0.19041.0\win-x64\IVSoftware.OnePage.Maui.OPClickableStack.Demo.exe'
$demo = Get-Process -Id $ExpectedProcessId -ErrorAction SilentlyContinue
if ($null -eq $demo) { 'Known demo instance is already closed.'; exit 0 }
if ($demo.Path -ine $expectedExecutable) { throw 'Process identity changed; no window was closed.' }
if (-not $demo.CloseMainWindow()) { throw 'Demo did not accept a graceful close; no process was killed.' }
if (-not $demo.WaitForExit(5000)) { throw 'Demo has not closed; no process was killed.' }
'Closed only the known demo window; application data was preserved.'
