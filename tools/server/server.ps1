# Local FUTR dev server: dotnet watch on http://localhost:5000
# Usage: server.ps1 start|stop|restart|status
# Called by run, stop, restart, status in this folder.
#
# The server is started through WMI (Win32_Process.Create), so it is not a child
# of the calling shell. It keeps running when the terminal, VS Code or a Claude
# session ends, until tools/server/stop.

param([Parameter(Mandatory = $true)][ValidateSet('start', 'stop', 'restart', 'status')][string]$Action)

$ErrorActionPreference = 'Stop'
$Port = 5000
$Url = "http://localhost:$Port/"
$Repo = (Resolve-Path "$PSScriptRoot\..\..").Path
$AppDir = Join-Path $Repo 'src\futr'
$LogDir = Join-Path $Repo '.run'
$Log = Join-Path $LogDir 'futr.log'

function Get-ServerProcesses {
    # dotnet watch, the futr app it starts, and anything else listening on the port
    $procs = @(Get-CimInstance Win32_Process | Where-Object {
            ($_.Name -eq 'futr.exe') -or
            ($_.CommandLine -match 'dotnet-watch|watch run --launch-profile http') -or
            ($_.CommandLine -match 'futr\.dll')
        })
    $portPids = @(Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue |
        Select-Object -ExpandProperty OwningProcess -Unique)
    foreach ($p in $portPids) {
        if ($p -and -not ($procs | Where-Object ProcessId -eq $p)) {
            $procs += Get-CimInstance Win32_Process -Filter "ProcessId=$p"
        }
    }
    # never the shell running this script
    $procs | Where-Object { $_ -and $_.ProcessId -ne $PID -and $_.CommandLine -notmatch 'server\.ps1' }
}

function Test-Up {
    try { (Invoke-WebRequest $Url -UseBasicParsing -TimeoutSec 3).StatusCode -eq 200 } catch { $false }
}

function Stop-Server {
    $procs = @(Get-ServerProcesses)
    if ($procs.Count -eq 0) { Write-Host "Server not running, port $Port is free."; return }
    foreach ($p in $procs) {
        if (-not (Get-Process -Id $p.ProcessId -ErrorAction SilentlyContinue)) { continue }  # already gone with its parent's tree
        Write-Host ("Stopping {0} ({1})" -f $p.Name, $p.ProcessId)
        & cmd.exe /c "taskkill /PID $($p.ProcessId) /T /F >nul 2>&1"
    }
    for ($i = 0; $i -lt 20; $i++) {
        if (@(Get-ServerProcesses).Count -eq 0) { Write-Host "Stopped, port $Port and binaries are free."; return }
        Start-Sleep -Milliseconds 500
    }
    Write-Host "WARNING: still running:"; Get-ServerProcesses | Format-Table ProcessId, Name, CommandLine -AutoSize
    exit 1
}

function Start-Server {
    if (@(Get-ServerProcesses).Count -gt 0) {
        if (Test-Up) { Write-Host "Already running: $Url  (log: $Log)"; return }
        Write-Host "Server processes exist but $Url does not answer yet (starting or broken). Use tools/server/restart if needed."
        return
    }
    New-Item -ItemType Directory -Force $LogDir | Out-Null
    $dotnet = (Get-Command dotnet).Source
    $cmd = "cmd.exe /c set `"DOTNET_WATCH_RESTART_ON_RUDE_EDIT=1`" && set `"DOTNET_WATCH_SUPPRESS_LAUNCH_BROWSER=1`" && `"$dotnet`" watch run --launch-profile http --non-interactive > `"$Log`" 2>&1"
    $startup = New-CimInstance -ClassName Win32_ProcessStartup -ClientOnly -Property @{ ShowWindow = [uint16]0 }
    $r = Invoke-CimMethod -ClassName Win32_Process -MethodName Create -Arguments @{
        CommandLine = $cmd; CurrentDirectory = $AppDir; ProcessStartupInformation = $startup
    }
    if ($r.ReturnValue -ne 0) { Write-Host "Start failed (WMI code $($r.ReturnValue))"; exit 1 }
    Write-Host "Starting dotnet watch (pid $($r.ProcessId)), log: $Log"
    for ($i = 0; $i -lt 120; $i++) {
        if (Test-Up) { Write-Host "Running: $Url"; return }
        Start-Sleep -Seconds 1
    }
    Write-Host "Not answering after 120 s, see log: $Log"
    exit 1
}

switch ($Action) {
    'start' { Start-Server }
    'stop' { Stop-Server }
    'restart' { Stop-Server; Start-Server }
    'status' {
        $procs = @(Get-ServerProcesses)
        if ($procs.Count -eq 0) { Write-Host "Not running."; exit 1 }
        $procs | Format-Table ProcessId, Name -AutoSize
        if (Test-Up) { Write-Host "Running: $Url" } else { Write-Host "Processes exist, but $Url does not answer." }
    }
}
