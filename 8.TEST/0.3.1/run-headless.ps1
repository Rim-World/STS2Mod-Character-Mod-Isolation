param(
    [Parameter(Mandatory = $true)][string]$Stdout,
    [Parameter(Mandatory = $true)][string]$GameLog,
    [Parameter(Mandatory = $true)][string]$ExitFile,
    [int]$TimeoutSeconds = 150,
    [string]$Target = "REGENT",
    [switch]$P4
)

$gameDir = "C:\Game\Steam\steamapps\common\Slay the Spire 2"
$env:SteamAppId = "2868840"
$env:CMI_PROBE_TARGET = $Target
if ($P4) {
    $env:CMI_PROBE_P4 = "1"
} else {
    Remove-Item Env:\CMI_PROBE_P4 -ErrorAction SilentlyContinue
}

$args = @(
    "--headless",
    "--autoslay",
    "--seed=1",
    "--mode=standard",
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
