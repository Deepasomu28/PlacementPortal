param (
    [string]$AppName,          # IIS Site Name (e.g., ClaimsPortal)
    [string]$PhysicalPath,     # C:\inetpub\wwwroot\ClaimsPortal
    [string]$ArtifactPath      # Path to downloaded artifact source
)

$ErrorActionPreference = "Stop"

function Log {
    param ([string]$Message)
    Write-Host "$(Get-Date -Format 'HH:mm:ss') - $Message"
}

Log "Starting deployment for Site: $AppName"
Log "Target Info - Path: $PhysicalPath"
Log "Source Info - Artifact: $ArtifactPath"

# Ensure IIS Module is loaded
if (-not (Get-Module -ListAvailable -Name WebAdministration)) {
    Write-Error "IIS WebAdministration module not found. Is IIS installed?"
}
Import-Module WebAdministration

$BackupPath = "${PhysicalPath}_backup"

try {
    # --------------------------------------------------------------------------
    # 1. STOP IIS
    # --------------------------------------------------------------------------
    Log "Stopping IIS AppPool and Website..."
    
    # --------------------------------------------------------------------------
    # 1. STOP IIS (Using App_Offline.htm)
    # --------------------------------------------------------------------------
    Log "Stopping App via App_Offline.htm..."
    $OfflinePath = Join-Path $PhysicalPath "app_offline.htm"
    "<h3>Deployment in progress...</h3>" | Out-File $OfflinePath -Encoding utf8 -Force

    # Wait for IIS module to pick up the file and release locks
    Start-Sleep -Seconds 15

    # Also try to stop the pool to be double-sure
    function Safe-StopPool ($name) {
        try {
            $state = Get-WebAppPoolState -Name $name -ErrorAction SilentlyContinue
            if ($state.Value -ne "Stopped") {
                Stop-WebAppPool -Name $name -ErrorAction Stop
                Log "AppPool '$name' stopped."
            }
        } catch { Log "Warning: Could not stop AppPool '$name'. Check permissions." }
    }
    
    # We attempt to stop, but don't fail if we can't (App_Offline usually does the trick)
    # Note: Only stop the AppPool, not the whole site, to minimize impact
    if (Test-Path "IIS:\AppPools\$AppName") { Safe-StopPool $AppName }
    
    # Wait for locks to release
    Start-Sleep -Seconds 15

    # --------------------------------------------------------------------------
    # 2. PRESERVE CONFIGURATION (Critical Step)
    # --------------------------------------------------------------------------
    $WebConfigPath = Join-Path $PhysicalPath "web.config"
    $TempConfigPath = Join-Path $env:TEMP "web_config_backup_$AppName.xml"
    $ConfigPreserved = $false

    if (Test-Path $WebConfigPath) {
        Log "Preserving existing web.config..."
        Copy-Item -Path $WebConfigPath -Destination $TempConfigPath -Force
        $ConfigPreserved = $true
    }

    # --------------------------------------------------------------------------
    # 3. BACKUP (Full Folder)
    # --------------------------------------------------------------------------
    if (Test-Path $PhysicalPath) {
        Log "Creating rollback backup at $BackupPath..."
        if (Test-Path $BackupPath) { 
            Remove-Item $BackupPath -Recurse -Force 
        }
        Copy-Item -Path $PhysicalPath -Destination $BackupPath -Recurse
    } else {
        Log "Target path does not exist. Creating it..."
        New-Item -ItemType Directory -Force -Path $PhysicalPath | Out-Null
    }

    # --------------------------------------------------------------------------
    # 4. DEPLOY
    # --------------------------------------------------------------------------
    Log "Cleaning target directory..."
    
    # Retry Logic for Locked Files
    $maxRetries = 5
    $retryCount = 0
    $deleted = $false

    while (-not $deleted -and $retryCount -lt $maxRetries) {
        try {
            Get-ChildItem -Path $PhysicalPath | Remove-Item -Recurse -Force -ErrorAction Stop
            $deleted = $true
        }
        catch {
            $retryCount++
            Log "File locked. Waiting 5s... (Attempt $retryCount/$maxRetries)"
            Start-Sleep -Seconds 5
        }
    }
    
    if (-not $deleted) {
        Throw "Could not clean target directory after $maxRetries attempts. Files are still locked."
    }

    Log "Resolving Source Path..."
    # Logic to fix nested folder issue (e.g., Artifact/Portal/ClaimAgingPortal/...)
    $SourcePath = "$ArtifactPath"
    if (-not (Test-Path "$SourcePath\web.config")) {
        # Check if it's one level deeper
        $subDirs = Get-ChildItem -Path $SourcePath -Directory
        foreach ($dir in $subDirs) {
            if (Test-Path "$($dir.FullName)\web.config") {
                $SourcePath = $dir.FullName
                Log "Detected nested content. Adjusting source to: $SourcePath"
                break
            }
        }
    }

    Log "Copying new files from: $SourcePath"
    Copy-Item -Path "$SourcePath\*" -Destination $PhysicalPath -Recurse

    # --------------------------------------------------------------------------
    # 5. RESTORE CONFIGURATION
    # --------------------------------------------------------------------------
    if ($ConfigPreserved) {
        Log "Restoring original web.config..."
        Copy-Item -Path $TempConfigPath -Destination $WebConfigPath -Force
    }
    
    # --------------------------------------------------------------------------
    # 6. START IIS
    # --------------------------------------------------------------------------
    Log "Removing App_Offline.htm..."
    if (Test-Path $OfflinePath) { Remove-Item $OfflinePath -Force }

    Log "Starting IIS AppPool and Website..."
    Start-WebAppPool -Name $AppName
    Start-WebSite -Name $AppName

    Log "Deployment Completed Successfully."
}
catch {
    Write-Host "##vso[task.logissue type=error]Deployment Failed! Error: $_"
    Log "Initiating Rollback..."
    
    # --------------------------------------------------------------------------
    # ROLLBACK
    # --------------------------------------------------------------------------
    try {
        if (Test-Path $BackupPath) {
            # Clean failed deployment
            Get-ChildItem -Path $PhysicalPath | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue
            
            # Restore backup
            Copy-Item -Path "$BackupPath\*" -Destination $PhysicalPath -Recurse
            
            # Attempt to start service again
            Start-WebAppPool -Name $AppName
            Start-WebSite -Name $AppName
            Log "Rollback executed successfully. Previous version restored."
        } else {
            Log "No backup found to rollback to."
        }
    }
    catch {
        Log "CRITICAL: Rollback failed. Manual intervention required."
    }
    
    # Re-throw original error to fail the pipeline
    throw $_
}
