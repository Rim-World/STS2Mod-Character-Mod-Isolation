[CmdletBinding(DefaultParameterSetName = 'Staged')]
param(
    [Parameter(ParameterSetName = 'Staged')]
    [switch]$Staged,

    [Parameter(ParameterSetName = 'Tracked')]
    [switch]$Tracked,

    [Parameter(ParameterSetName = 'SelfTest')]
    [switch]$SelfTest
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# Scan only 8.TEST. Source-code privacy is outside this gate.
$script:TestPrefix = '8.TEST/'
$script:ForbiddenExtensions = @('.save', '.stdout', '.stderr', '.err', '.log', '.out', '.pyc', '.exit')
$script:ForbiddenSegments = @(
    @{ Name = 'appdata-copy'; Pattern = '(^|/)appdata-[^/]+/' },
    @{ Name = 'python-cache'; Pattern = '(^|/)__pycache__/' },
    @{ Name = 'build-output'; Pattern = '(^|/)(bin|obj|deployed)/' }
)
$script:BinaryExtensions = @('.dll', '.exe', '.pck', '.png', '.res', '.pdb', '.jpg', '.jpeg', '.webp', '.zip', '.ico', '.gif')
$script:MaxTextBytes = 8MB

# Patterns deliberately avoid generic words such as "Token": game cards use that word.
$script:ContentRules = @(
    @{ Name = 'SteamID64'; Pattern = '(?<!\d)7656119\d{10}(?!\d)' },
    @{ Name = 'SteamAccountDirectory'; Pattern = '(?i)[\\/](?:steam|userdata)[\\/]+(?:steam[\\/]+)?\d{5,}(?=[\\/])' },
    @{ Name = 'UserProfilePath'; Pattern = '(?i)\b[A-Za-z]:[\\/]+Users[\\/]+(?!<|%|(?:username|user|steamid)\b|\*)[^\\/\s"''`<>|]+' },
    @{ Name = 'UnixHomePath'; Pattern = '(?i)(?<![A-Za-z0-9_])/(?:home|Users)/(?!<|%|(?:username|user|steamid)\b|\*)[^/\s"''`]+' },
    @{ Name = 'EmailAddress'; Pattern = '\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}\b' },
    @{ Name = 'PrivateKeyBlock'; Pattern = '-----BEGIN [A-Z0-9 ]*PRIVATE KEY-----' },
    @{ Name = 'GitHubToken'; Pattern = '\b(?:gh[pousr]_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,})\b' },
    @{ Name = 'OpenAIKey'; Pattern = '\bsk-[A-Za-z0-9_-]{20,}\b' },
    @{ Name = 'AWSKey'; Pattern = '\bAKIA[0-9A-Z]{16}\b' },
    @{ Name = 'SlackToken'; Pattern = '\bxox[abp]-[A-Za-z0-9-]{10,}\b' },
    @{ Name = 'CredentialAssignment'; Pattern = '(?i)\b(?:password|passwd|pwd|api[_-]?key|client[_-]?secret|access[_-]?token|refresh[_-]?token|auth[_-]?token)\b\s*[:=]\s*["''][^"''\s]{4,}["'']' }
)

function Get-PathRules {
    param([string]$RelativePath)

    $result = [System.Collections.Generic.List[string]]::new()
    $rel = $RelativePath -replace '\\', '/'
    $leaf = [System.IO.Path]::GetFileName($rel)
    $extension = [System.IO.Path]::GetExtension($leaf).ToLowerInvariant()

    if ($script:ForbiddenExtensions -contains $extension) {
        $result.Add("forbidden-extension:$extension")
    }
    foreach ($segment in $script:ForbiddenSegments) {
        if ([regex]::IsMatch($rel, $segment.Pattern)) {
            $result.Add("forbidden-path:$($segment.Name)")
        }
    }
    return $result.ToArray()
}

function Get-TextViolations {
    param(
        [string]$RelativePath,
        [AllowNull()][string]$Content
    )

    $violations = [System.Collections.Generic.List[object]]::new()
    if ([string]::IsNullOrEmpty($Content)) {
        return $violations.ToArray()
    }

    $seen = [System.Collections.Generic.HashSet[string]]::new()
    foreach ($rule in $script:ContentRules) {
        $regex = [regex]::new($rule.Pattern, [System.Text.RegularExpressions.RegexOptions]::CultureInvariant)
        foreach ($match in $regex.Matches($Content)) {
            $line = 1 + [regex]::Matches($Content.Substring(0, $match.Index), "`n").Count
            $key = "$($rule.Name):$line"
            if ($seen.Add($key)) {
                $violations.Add([pscustomobject]@{
                    File = $RelativePath
                    Line = $line
                    Rule = $rule.Name
                })
            }
        }
    }
    return $violations.ToArray()
}

function Get-TestFilesFromGit {
    param([bool]$IncludeStaged)

    $repoRoot = (& git -C $PSScriptRoot rev-parse --show-toplevel).Trim()
    if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($repoRoot)) {
        throw 'Cannot locate the Git repository root.'
    }

    if ($IncludeStaged) {
        $raw = & git -C $repoRoot diff --cached --name-only --diff-filter=ACMR -z -- 8.TEST
    }
    else {
        $raw = & git -C $repoRoot ls-files -z -- 8.TEST
    }
    if ($LASTEXITCODE -ne 0) {
        throw 'git failed while listing 8.TEST files.'
    }
    return @((($raw -join "`0") -split "`0") | Where-Object { $_ } | ForEach-Object {
        [pscustomobject]@{
            RelativePath = ($_ -replace '\\', '/')
            FullPath = Join-Path $repoRoot $_
        }
    })
}

if ($SelfTest) {
    $steamId = '7656' + '119' + '1234567890'
    $profilePath = 'C:' + '\' + 'Users' + '\' + 'alice' + '\' + 'notes.txt'
    $unixPath = '/home/' + 'alice/' + 'notes.txt'
    $email = 'alice' + '@' + 'example.com'
    $pwKey = 'pass' + 'word'
    $password = $pwKey + ' = ' + '"' + 'hunter2!' + '"'
    $token = 'ghp_' + ('A' * 24)

    $positive = @(
        @("steam=$steamId", 'SteamID64'),
        @($profilePath, 'UserProfilePath'),
        @($unixPath, 'UnixHomePath'),
        @($email, 'EmailAddress'),
        @($password, 'CredentialAssignment'),
        @($token, 'GitHubToken')
    )
    foreach ($case in $positive) {
        $hits = @(Get-TextViolations -RelativePath 'selftest.txt' -Content $case[0])
        if (-not ($hits | Where-Object { $_.Rule -eq $case[1] })) {
            throw "Privacy gate self-test failed: missing $($case[1])."
        }
    }
    if (@(Get-TextViolations -RelativePath 'selftest.txt' -Content 'Token reward; tokenizer; 8.TEST/0.5.2/readme.txt').Count -ne 0) {
        throw 'Privacy gate self-test failed: benign text was flagged.'
    }
    if (-not ((Get-PathRules -RelativePath '0.5.2/review/settings.save') -contains 'forbidden-extension:.save')) {
        throw 'Privacy gate self-test failed: .save was not rejected.'
    }
    if (-not ((Get-PathRules -RelativePath '0.5.0/20261212-0548-111-headless.exit') -contains 'forbidden-extension:.exit')) {
        throw 'Privacy gate self-test failed: .exit was not rejected.'
    }
    if (-not ((Get-PathRules -RelativePath '0.5.2/review/appdata-x/file.txt') -contains 'forbidden-path:appdata-copy')) {
        throw 'Privacy gate self-test failed: appdata copy was not rejected.'
    }
    if (@(Get-PathRules -RelativePath '0.5.2/source/Probe.cs').Count -ne 0) {
        throw 'Privacy gate self-test failed: ordinary source was rejected.'
    }
    Write-Output 'Privacy gate self-test: PASS'
    exit 0
}

$files = @(Get-TestFilesFromGit -IncludeStaged:(-not $Tracked))
$violations = [System.Collections.Generic.List[object]]::new()
foreach ($file in $files) {
    foreach ($rule in @(Get-PathRules -RelativePath $file.RelativePath)) {
        $violations.Add([pscustomobject]@{ File = $file.RelativePath; Line = 0; Rule = $rule })
    }

    $extension = [System.IO.Path]::GetExtension($file.RelativePath).ToLowerInvariant()
    if ($script:BinaryExtensions -contains $extension -or -not (Test-Path -LiteralPath $file.FullPath -PathType Leaf)) {
        continue
    }
    if ($script:ForbiddenExtensions -contains $extension) {
        continue
    }
    if ((Get-Item -LiteralPath $file.FullPath).Length -gt $script:MaxTextBytes) {
        $violations.Add([pscustomobject]@{ File = $file.RelativePath; Line = 0; Rule = 'text-file-too-large-to-scan' })
        continue
    }
    $content = Get-Content -LiteralPath $file.FullPath -Raw -Encoding UTF8
    foreach ($hit in @(Get-TextViolations -RelativePath $file.RelativePath -Content $content)) {
        $violations.Add($hit)
    }
}

$scope = if ($Tracked) { 'tracked' } else { 'staged' }
if ($violations.Count -eq 0) {
    Write-Output "Privacy gate: PASS ($($files.Count) $scope file(s) checked)."
    exit 0
}
foreach ($item in $violations) {
    if ($item.Line -gt 0) {
        Write-Output "$($item.File):$($item.Line): [$($item.Rule)]"
    }
    else {
        Write-Output "$($item.File): [$($item.Rule)]"
    }
}
Write-Output "Privacy gate: FAIL ($($violations.Count) finding(s) in $($files.Count) $scope file(s)). Remove the data and exclude the file from Git."
exit 1
