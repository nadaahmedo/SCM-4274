$ErrorActionPreference = "Stop"

$LogFile = ".\deployment.log"

Start-Transcript -Path $LogFile -Append

try {
    Write-Host "Step 1: Building ServiceA..."
    dotnet build .\ServiceA\ServiceA.csproj

    if ($LASTEXITCODE -ne 0) {
        throw "ServiceA build failed"
    }

    Write-Host "Step 2: Building ServiceB..."
    dotnet build .\ServiceB\ServiceB.csproj

    if ($LASTEXITCODE -ne 0) {
        throw "ServiceB build failed"
    }

    Write-Host "Step 3: Building Docker images..."
    docker compose build

    if ($LASTEXITCODE -ne 0) {
        throw "Docker build failed"
    }

    Write-Host "Step 4: Deploying to Kubernetes..."
    & .\k8s\deploy.ps1

    if ($LASTEXITCODE -ne 0) {
        throw "Kubernetes deployment failed"
    }

    Write-Host "Deployment completed successfully!"
}
catch {
    Write-Host "ERROR: $_"
    exit 1
}
finally {
    Stop-Transcript
}
