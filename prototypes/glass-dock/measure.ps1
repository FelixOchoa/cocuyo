<#
.SYNOPSIS
Measures CPU, GPU and memory for every dock variant, over a still and a moving scene.
.NOTES
Blur is drawn by the Desktop Window Manager (dwm), so dwm is measured as well. Compare it with
the "none" rows, which show the scene without a dock. CPU is a share of the whole processor.
Runs are sequential because parallel runs would affect each other.
#>
param(
    [string]$Exe = "$PSScriptRoot\bin\Release\net10.0-windows10.0.22621.0\GlassDock.exe",
    [int]$Seconds = 6
)
$ErrorActionPreference = 'Stop'
$cores = [Environment]::ProcessorCount
$dwmId = (Get-Process dwm | Select-Object -First 1).Id

function Get-Sample([int]$Id) {
    $process = Get-CimInstance Win32_PerfRawData_PerfProc_Process -Filter "IDProcess=$Id"
    $engines = Get-CimInstance Win32_PerfRawData_GPUPerformanceCounters_GPUEngine -Filter "Name LIKE 'pid[_]$Id[_]%engtype[_]3D'"
    [pscustomobject]@{
        Cpu = [double]$process.PercentProcessorTime
        CpuAt = [double]$process.Timestamp_Sys100NS
        Memory = $process.WorkingSetPrivate / 1MB
        Gpu = [double]($engines | Measure-Object UtilizationPercentage -Sum).Sum
        GpuAt = [double]($engines | Select-Object -First 1).Timestamp_Sys100NS
    }
}
function Get-Share($a, $b, $value, $at, $divisor) {
    $elapsed = $b.$at - $a.$at
    if ($elapsed -le 0) { return 0 }
    [math]::Round(100 * ($b.$value - $a.$value) / $elapsed / $divisor, 2)
}

foreach ($scene in 'scene', 'moving-scene') {
    foreach ($mode in 'none', 'translucent', 'system', 'composition') {
        $sceneProcess = Start-Process $Exe "--mode $scene --seconds $($Seconds + 12)" -PassThru
        Start-Sleep -Milliseconds 700
        $dock = if ($mode -ne 'none') { Start-Process $Exe "--mode $mode --seconds $($Seconds + 10)" -PassThru }
        try {
            Start-Sleep -Milliseconds 2300
            $dockA = if ($dock) { Get-Sample $dock.Id }
            $dwmA = Get-Sample $dwmId
            Start-Sleep -Seconds $Seconds
            $dockB = if ($dock) { Get-Sample $dock.Id }
            $dwmB = Get-Sample $dwmId
            [pscustomobject]@{
                Scene = $scene; Dock = $mode
                AppCpu = $(if ($dock) { Get-Share $dockA $dockB Cpu CpuAt $cores })
                AppGpu = $(if ($dock) { Get-Share $dockA $dockB Gpu GpuAt 1 })
                AppMemoryMB = $(if ($dock) { [math]::Round($dockB.Memory, 1) })
                DwmCpu = Get-Share $dwmA $dwmB Cpu CpuAt $cores
                DwmGpu = Get-Share $dwmA $dwmB Gpu GpuAt 1
            }
        }
        finally {
            foreach ($started in $dock, $sceneProcess) { if ($started -and -not $started.HasExited) { $started.Kill() } }
        }
    }
}
