param([string]$OutDir,[int]$Seconds=330)
$ErrorActionPreference='Stop'
$gameDir='C:\Game\Steam\steamapps\common\Slay the Spire 2'
$env:SteamAppId='2868840'
$env:CMI_MP_ROLE='host'
$hostLog=Join-Path $OutDir 'mp-pair-host.stdout'
$hostErr=Join-Path $OutDir 'mp-pair-host.stderr'
$clientLog=Join-Path $OutDir 'mp-pair-client.stdout'
$clientErr=Join-Path $OutDir 'mp-pair-client.stderr'
$hostGameLog=Join-Path $OutDir 'mp-pair-host.game.log'
$clientGameLog=Join-Path $OutDir 'mp-pair-client.game.log'
$common=@('--headless','--force-steam=off')
$h=Start-Process -FilePath (Join-Path $gameDir 'SlayTheSpire2.exe') -ArgumentList ($common + @("--log-file=$hostGameLog")) -WorkingDirectory $gameDir -RedirectStandardOutput $hostLog -RedirectStandardError $hostErr -PassThru
Start-Sleep -Seconds 30
$clientAppData=Join-Path $OutDir 'mp-client-appdata'
$env:APPDATA=$clientAppData
$env:CMI_MP_ROLE='client'
$c=Start-Process -FilePath (Join-Path $gameDir 'SlayTheSpire2.exe') -ArgumentList ($common + @('--clientId=1000',"--log-file=$clientGameLog")) -WorkingDirectory $gameDir -RedirectStandardOutput $clientLog -RedirectStandardError $clientErr -PassThru
Start-Sleep -Seconds 150
$sample1=[pscustomobject]@{HostMB=[math]::Round($h.WorkingSet64/1MB,0); ClientMB=[math]::Round($c.WorkingSet64/1MB,0); FreeMB=[math]::Round((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1KB,0)}
Write-Output ("sample150=" + ($sample1 | ConvertTo-Json -Compress))
Start-Sleep -Seconds 150
$sample2=[pscustomobject]@{HostMB=[math]::Round($h.WorkingSet64/1MB,0); ClientMB=[math]::Round($c.WorkingSet64/1MB,0); FreeMB=[math]::Round((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1KB,0)}
Write-Output ("sample300=" + ($sample2 | ConvertTo-Json -Compress))
if(!$h.HasExited){$h.Kill();$h.WaitForExit()}
if(!$c.HasExited){$c.Kill();$c.WaitForExit()}
Write-Output "killed"
