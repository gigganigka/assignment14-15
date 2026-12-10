param([string]$Owner = "gigganigka", [string]$Repository = "assignment14-15", [switch]$Public)
$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
if (-not (Get-Command git -ErrorAction SilentlyContinue)) { throw "Install Git for Windows first." }
if (-not (Get-Command gh -ErrorAction SilentlyContinue)) { throw "Install GitHub CLI from cli.github.com, then rerun this script." }
gh auth status 2>$null
if ($LASTEXITCODE -ne 0) { gh auth login; if ($LASTEXITCODE -ne 0) { throw "GitHub login was not completed." } }
gh repo view "$Owner/$Repository" --json name 2>$null | Out-Null
if ($LASTEXITCODE -eq 0) { throw "This repository already exists. Choose a new -Repository name; no existing repository was changed." }
if (-not (Test-Path .git)) {
    git init -b main
    if (Test-Path History/assignment14-15.bundle) {
        git fetch History/assignment14-15.bundle main
        if ($LASTEXITCODE -ne 0) { throw "Could not read the included history." }
        git update-ref refs/heads/main FETCH_HEAD
        git reset --mixed HEAD
    } else {
        throw "History bundle is missing. Extract the whole ZIP first."
    }
}
$unsafe = git ls-files -- '*.keystore' '*.jks' 'signing.local.json'
if ($unsafe) { throw "Signing material is tracked. Remove it before publishing." }
git status --short
if ($Public) { gh repo create "$Owner/$Repository" --public --source . --remote origin --push }
else { gh repo create "$Owner/$Repository" --private --source . --remote origin --push }
if ($LASTEXITCODE -ne 0) { throw "GitHub creation/push did not finish. Check the output; do not blindly rerun after a partial create." }
Write-Host "Created $Owner/$Repository. Private repositories require access for your instructor."
