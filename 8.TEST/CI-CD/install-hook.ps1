$ErrorActionPreference = 'Stop'

$repoRoot = (& git -C $PSScriptRoot rev-parse --show-toplevel).Trim()
if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($repoRoot)) {
    throw 'Cannot locate the Git repository root.'
}

& git -C $repoRoot config core.hooksPath '8.TEST/CI-CD'
if ($LASTEXITCODE -ne 0) {
    throw 'Cannot set core.hooksPath for this repository.'
}
Write-Output 'Git hooks path set to 8.TEST/CI-CD for this clone.'
