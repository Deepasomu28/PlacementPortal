param (
    [string]$SourceBranch = "origin/master"
)

Write-Host "Fetching latest history..."
git fetch origin master

Write-Host "Calculating diff..."
# Get list of changed files between HEAD and the previous commit
# In a PR context, this might need adjustment, but for master triggers this works for the last merge.
$changedFiles = git diff --name-only HEAD HEAD~1

Write-Host "Changed files detected:"
$changedFiles

# Define Dependency Paths
# Adjust these matches if your core libraries have different folder names
$isCoreChange = $changedFiles | Where-Object { $_ -like "PharmaConnect/Core/*" -or $_ -like "PharmaConnect/Application/*" -or $_ -like "PharmaConnect/Infrastructure/*" }
$isApiChange = $changedFiles | Where-Object { $_ -like "PharmaConnect/API/*" }
$isPortalChange = $changedFiles | Where-Object { $_ -like "PharmaConnect/PharmaConnect/*" }

# Determine Deployment Flags
$deployApi = $false
$deployPortal = $false

if ($isCoreChange) {
    Write-Host "Core/Shared change detected. Deploying ALL."
    $deployApi = $true
    $deployPortal = $true
}
else {
    if ($isApiChange) {
        Write-Host "API specific change detected."
        $deployApi = $true
    }
    if ($isPortalChange) {
        Write-Host "Portal specific change detected."
        $deployPortal = $true
    }
}

# Set DevOps Variables
if ($deployApi) {
    Write-Host "##vso[task.setvariable variable=DeployApi;isoutput=true]true"
}
if ($deployPortal) {
    Write-Host "##vso[task.setvariable variable=DeployPortal;isoutput=true]true"
}

if (-not $deployApi -and -not $deployPortal) {
    Write-Host "No relevant code changes detected. Nothing to deploy."
}
