param(
    [Parameter(Mandatory = $true)][string]$Stdout,
    [Parameter(Mandatory = $true)][string]$GameLog,
    [Parameter(Mandatory = $true)][string]$ExitFile,
    [int]$TimeoutSeconds = 150
)

$gameDir = "C:\Game\Steam\steamapps\common\Slay the Spire 2"
$env:SteamAppId = "2868840"
$Stdout = [IO.Path]::GetFullPath($Stdout)
$GameLog = [IO.Path]::GetFullPath($GameLog)
$ExitFile = [IO.Path]::GetFullPath($ExitFile)

$args = @(
    "--headless",
    "--log-file=$GameLog"
)

$p = Start-Process -FilePath (Join-Path $gameDir "SlayTheSpire2.exe") `
    -WorkingDirectory $gameDir `
    -ArgumentList $args `
    -RedirectStandardOutput $Stdout `
    -RedirectStandardError ($Stdout + ".stderr") `
    -PassThru -NoNewWindow

$ready = $false
$deadline = (Get-Date).AddSeconds($TimeoutSeconds)
while ((Get-Date) -lt $deadline) {
    if ($p.HasExited) { break }
    if (Test-Path $GameLog) {
        if (Select-String -Path $GameLog -Pattern '\[init\] main menu ready' -Quiet -ErrorAction SilentlyContinue) {
            $ready = $true
            break
        }
    }
    Start-Sleep -Milliseconds 1000
}

if (-not $p.HasExited) {
    & taskkill.exe /PID $p.Id /T /F | Out-Null
    $p.WaitForExit(15000) | Out-Null
}

$code = if ($p.HasExited -and $null -ne $p.ExitCode) { $p.ExitCode } else { -1 }
$code | Set-Content -Encoding ascii $ExitFile
Write-Output "exit=$code ready=$ready pid=$($p.Id)"
