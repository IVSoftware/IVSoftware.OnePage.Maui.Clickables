# Verifies and captures the existing app; never launches or stops a process.
$ErrorActionPreference = 'Stop'
$taskProcess = Get-Process -Name 'IVSoftware.OnePage.Maui.OPButton.Demo'
if (@($taskProcess).Count -ne 1) { throw 'Expected one OPButton demo process.' }
$taskProcess.Refresh()
if (!$taskProcess.Responding -or $taskProcess.MainWindowHandle -eq [IntPtr]::Zero) {
    throw 'OPButton demo has no responding window.'
}
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public static class ButtonWindowCapture {
    [StructLayout(LayoutKind.Sequential)]
    public struct Rect { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr window, out Rect rect);
    [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr window, IntPtr dc, uint flags);
}
"@
$taskBounds = New-Object ButtonWindowCapture+Rect
if (![ButtonWindowCapture]::GetWindowRect($taskProcess.MainWindowHandle, [ref] $taskBounds)) {
    throw 'Window bounds unavailable.'
}
$taskBitmap = New-Object System.Drawing.Bitmap(($taskBounds.Right - $taskBounds.Left), ($taskBounds.Bottom - $taskBounds.Top))
$taskGraphics = [System.Drawing.Graphics]::FromImage($taskBitmap)
$taskDc = $taskGraphics.GetHdc()
try {
    if (![ButtonWindowCapture]::PrintWindow($taskProcess.MainWindowHandle, $taskDc, 2)) {
        throw 'Direct window capture failed.'
    }
}
finally { $taskGraphics.ReleaseHdc($taskDc) }
try { $taskBitmap.Save((Join-Path $PSScriptRoot 'startup.png'), [System.Drawing.Imaging.ImageFormat]::Png) }
finally { $taskGraphics.Dispose(); $taskBitmap.Dispose() }
$taskEvidencePath = Join-Path $PSScriptRoot 'startup.json'
$taskEvidence = Get-Content -LiteralPath $taskEvidencePath -Raw | ConvertFrom-Json
$taskEvidence.verifiedUtc = [DateTime]::UtcNow.ToString('o')
$taskEvidence.responding = $taskProcess.Responding
$taskEvidence | Add-Member -NotePropertyName screenshotMethod -NotePropertyValue 'PrintWindow PW_RENDERFULLCONTENT (existing app window)' -Force
$taskEvidence | ConvertTo-Json | Set-Content -LiteralPath $taskEvidencePath
$taskEvidence | ConvertTo-Json
