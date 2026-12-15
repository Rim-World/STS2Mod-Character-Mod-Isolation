param(
    [Parameter(Mandatory = $true)]
    [string]$AssemblyPath,

    [Parameter(Mandatory = $true)]
    [string]$ExpectedVersion
)

$ErrorActionPreference = 'Stop'

if (-not (Test-Path -LiteralPath $AssemblyPath -PathType Leaf)) {
    throw "找不到构建产物：$AssemblyPath"
}

$expected = [version]::new("$ExpectedVersion.0")
$assemblyVersion = [System.Reflection.AssemblyName]::GetAssemblyName($AssemblyPath).Version
$fileVersionText = [System.Diagnostics.FileVersionInfo]::GetVersionInfo($AssemblyPath).FileVersion
$fileVersion = [version]$fileVersionText

if ($assemblyVersion -ne $expected) {
    Write-Error "程序集版本不一致：期望 $expected，实际 $assemblyVersion。"
    exit 1
}
if ($fileVersion -ne $expected) {
    Write-Error "文件版本不一致：期望 $expected，实际 $fileVersion。"
    exit 1
}

Write-Host "程序集与文件版本一致：$expected"
exit 0
