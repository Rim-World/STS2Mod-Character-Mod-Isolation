param([string]$Stdout,[string]$Stderr,[string]$GameLog,[int]$Seconds=180)
$ErrorActionPreference='Stop'
$gameDir='C:\Game\Steam\steamapps\common\Slay the Spire 2'
$env:SteamAppId='2868840'
$env:CMI_PROBE_F14F15='1'
$p=Start-Process -FilePath (Join-Path $gameDir 'SlayTheSpire2.exe') -ArgumentList @('--headless',"--log-file=$GameLog") -WorkingDirectory $gameDir -PassThru -RedirectStandardOutput $Stdout -RedirectStandardError $Stderr
Start-Sleep -Seconds $Seconds
$alive = -not $p.HasExited
if ($alive) { Stop-Process -Id $p.Id -Force; Start-Sleep -Seconds 2 }
"pid=$($p.Id) alive=$alive exit=$($p.ExitCode)"
