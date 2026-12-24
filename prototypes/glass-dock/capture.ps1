<#
.SYNOPSIS
Captures every dock variant over the same scene. Only the area covered by the scene is saved.
#>
param(
    [string]$Exe = "$PSScriptRoot\bin\Release\net10.0-windows10.0.22621.0\GlassDock.exe",
    [string]$Output = "$PSScriptRoot\captures"
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing, System.Windows.Forms
New-Item -ItemType Directory -Force $Output | Out-Null
$area = [System.Windows.Forms.Screen]::PrimaryScreen.WorkingArea
$x = $area.Left + ($area.Width - 760) / 2
$y = $area.Bottom - 120

$scene = Start-Process $Exe '--mode scene --seconds 25' -PassThru
Start-Sleep -Milliseconds 1800
foreach ($mode in 'translucent', 'system', 'composition') {
    $dock = Start-Process $Exe "--mode $mode --seconds 4" -PassThru
    Start-Sleep -Milliseconds 2200
    if ($dock.HasExited) { "${mode}: exited early with code $($dock.ExitCode)"; continue }
    $bitmap = New-Object System.Drawing.Bitmap 760, 120
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.CopyFromScreen($x, $y, 0, 0, $bitmap.Size)
    $bitmap.Save("$Output\$mode.png")
    $graphics.Dispose(); $bitmap.Dispose()
    if (-not $dock.WaitForExit(6000)) { $dock.Kill() }
    "${mode}: exit $($dock.ExitCode)"
}
if (-not $scene.HasExited) { $scene.Kill() }
