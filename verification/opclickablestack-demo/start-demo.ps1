# One launch-only RTS attempt after the demo Windows build succeeds.
# Preserves existing processes and application data; failures return to Gabriel.
$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$taskExe = Join-Path $taskRoot 'IVSoftware.OnePage.Maui.OPClickableStack.Demo/bin/Debug/net10.0-windows10.0.19041.0/win-x64/IVSoftware.OnePage.Maui.OPClickableStack.Demo.exe'
if (!(Test-Path -LiteralPath $taskExe)) { throw "Built demo executable is missing: $taskExe" }
if (@(Get-Process -Name 'IVSoftware.OnePage.Maui.OPClickableStack.Demo' -ErrorAction SilentlyContinue).Count -ne 0) {
    throw 'An existing demo app is running; no process was stopped and no duplicate was launched.'
}
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public static class ClickableStackStartupEvidence {
    [StructLayout(LayoutKind.Sequential)]
    public struct Rect { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr window);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr window);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr window, out Rect rect);
}
"@
$taskStart = [DateTime]::UtcNow
$taskProcess = Start-Process -FilePath $taskExe -WorkingDirectory (Split-Path $taskExe -Parent) -PassThru
$taskDeadline = $taskStart.AddSeconds(30)
do {
    Start-Sleep -Milliseconds 250
    $taskProcess.Refresh()
    if ($taskProcess.HasExited) { throw "Demo exited with code $($taskProcess.ExitCode); no automatic retry." }
    $taskHandle = $taskProcess.MainWindowHandle
    $taskReady = $taskHandle -ne [IntPtr]::Zero -and
        [ClickableStackStartupEvidence]::IsWindowVisible($taskHandle) -and $taskProcess.Responding -and
        $taskProcess.MainWindowTitle.Contains('OPClickableStack Demo')
} while (!$taskReady -and [DateTime]::UtcNow -lt $taskDeadline)
if (!$taskReady) { throw 'Demo startup was not verified within the bounded Windows startup check.' }
[void] $taskProcess.WaitForInputIdle(3000)
[void] [ClickableStackStartupEvidence]::SetForegroundWindow($taskHandle)
Start-Sleep -Milliseconds 750
$taskBounds = New-Object ClickableStackStartupEvidence+Rect
if (![ClickableStackStartupEvidence]::GetWindowRect($taskHandle, [ref] $taskBounds)) { throw 'Window screenshot bounds unavailable.' }
$taskScreenshot = Join-Path $PSScriptRoot 'startup.png'
$taskBitmap = New-Object System.Drawing.Bitmap(($taskBounds.Right - $taskBounds.Left), ($taskBounds.Bottom - $taskBounds.Top))
$taskGraphics = [System.Drawing.Graphics]::FromImage($taskBitmap)
try {
    $taskGraphics.CopyFromScreen($taskBounds.Left, $taskBounds.Top, 0, 0, $taskBitmap.Size)
    $taskBitmap.Save($taskScreenshot, [System.Drawing.Imaging.ImageFormat]::Png)
}
finally { $taskGraphics.Dispose(); $taskBitmap.Dispose() }
$taskEvidence = [ordered]@{
    machine = $env:COMPUTERNAME
    launchUtc = $taskStart.ToString('o')
    verifiedUtc = [DateTime]::UtcNow.ToString('o')
    executable = $taskExe
    processId = $taskProcess.Id
    title = $taskProcess.MainWindowTitle
    responding = $taskProcess.Responding
    rtsAttempt = 1
    deployment = 'Unnecessary: successfully built local Windows Debug output launched directly.'
    screenshot = $taskScreenshot
}
$taskEvidence | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'startup.json')
$taskEvidence | ConvertTo-Json
