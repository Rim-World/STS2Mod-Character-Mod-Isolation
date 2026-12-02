param(
    [Parameter(Mandatory = $true)][string]$Stdout,
    [Parameter(Mandatory = $true)][string]$GameLog,
    [Parameter(Mandatory = $true)][string]$ExitFile,
    [int]$TimeoutSeconds = 120
)

$gameDir = "C:\Game\Steam\steamapps\common\Slay the Spire 2"
$env:SteamAppId = "2868840"
$env:CMI_PROBE_F14F15 = "1"
$env:CMI_PERF = "1"

$args = @(
    "--headless",
    "--log-file=$GameLog"
)

$p = Start-Process -FilePath (Join-Path $gameDir "SlayTheSpire2.exe") `
    -WorkingDirectory $gameDir `
    -ArgumentList $args `
    -RedirectStandardOutput $Stdout `
    -RedirectStandardError ($Stdout + ".err") `
    -PassThru -NoNewWindow

$finished = $p.WaitForExit($TimeoutSeconds * 1000)
if (-not $finished) {
    & taskkill.exe /PID $p.Id /T /F | Out-Null
    $p.WaitForExit(15000) | Out-Null
}

$code = if ($p.HasExited) { $p.ExitCode } else { -1 }
$code | Set-Content -Encoding ascii $ExitFile
Write-Output "exit=$code timedOut=$(-not $finished) pid=$($p.Id)"
