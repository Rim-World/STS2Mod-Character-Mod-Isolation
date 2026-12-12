param([string]$Stdout,[string]$Stderr,[string]$GameLog,[int]$Seconds=200)
$ErrorActionPreference='Stop'
$gameDir='C:\Game\Steam\steamapps\common\Slay the Spire 2'
$env:SteamAppId='2868840'
$env:CMI_MP_ROLE='host'
$p=Start-Process -FilePath (Join-Path $gameDir 'SlayTheSpire2.exe') -ArgumentList @('--headless','--force-steam=off',"--log-file=$GameLog") -WorkingDirectory $gameDir -RedirectStandardOutput $Stdout -RedirectStandardError $Stderr -PassThru
Start-Sleep -Seconds $Seconds
if(!$p.HasExited){ $p.Kill(); $p.WaitForExit() }
exit $p.ExitCode
