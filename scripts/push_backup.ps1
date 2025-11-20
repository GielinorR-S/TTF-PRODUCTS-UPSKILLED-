param(
    [string]$RemoteName = "backup",
    [string]$RemoteUrl = "https://github.com/GielinorR-S/TTF-PRODUCTS-UPSKILLED-.git"
)

Write-Host "Working directory: $(Get-Location)"

try {
    if (-not (Test-Path ".git")) {
        Write-Host "No git repository found. Initializing..."
        git init
        git add -A
        git commit -m "Initial commit - backup" 2>$null
    } else {
        Write-Host "Git repository detected."
    }

    $existing = git remote | Where-Object { $_ -eq $RemoteName }
    if (-not $existing) {
        Write-Host "Adding remote '$RemoteName' -> $RemoteUrl"
        git remote add $RemoteName $RemoteUrl
    } else {
        Write-Host "Remote '$RemoteName' already exists."
    }

    $branch = "backup-{0:yyyyMMdd-HHmmss}" -f (Get-Date)
    Write-Host "Creating and switching to branch $branch"
    git checkout -b $branch

    Write-Host "Staging and committing current changes..."
    git add -A
    # commit may fail if there are no changes; ignore error
    git commit -m "Backup $(Get-Date -Format s)" 2>$null

    Write-Host "Pushing branch to $RemoteName. You will be prompted for credentials if required."
    git push $RemoteName $branch --set-upstream

    Write-Host "Pushing all branches and tags to $RemoteName..."
    git push $RemoteName --all
    git push $RemoteName --tags

    Write-Host "Backup push complete."
}
catch {
    Write-Host "Error during backup push: $_" -ForegroundColor Red
    exit 1
}
