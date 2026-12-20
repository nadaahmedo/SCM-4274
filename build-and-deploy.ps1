
$ErrorActionPreference = "Stop"

$ProjectPath = $PSScriptRoot
$LogFile = Join-Path $ProjectPath "deployment.log"

Start-Transcript -Path $LogFile -Append

function Run-Command {
    param(
        [string]$Command,
        [string[]]$Arguments
    )

    Write-Host "Running: $Command $Arguments"

    & $Command @Arguments

    if ($LASTEXITCODE -ne 0) {
        throw "$Command failed with exit code $LASTEXITCODE"
    }
}

try {
    Set-Location $ProjectPath

    Write-Host "Step 1: Building ServiceA..."
    Run-Command "dotnet" @("build", ".\ServiceA\ServiceA.csproj")

    Write-Host "Step 2: Building ServiceB..."
    Run-Command "dotnet" @("build", ".\ServiceB\ServiceB.csproj")

    Write-Host "Step 3: Running ServiceA Tests..."
    Run-Command "dotnet" @("test", ".\ServiceA.Tests\ServiceA.Tests.csproj")

    Write-Host "Step 4: Running ServiceB Tests..."
    Run-Command "dotnet" @("test", ".\SCM4274.Tests\SCM4274.Tests.csproj")

    Write-Host "Step 5: Building Docker images..."

    $DockerCompose = Get-Command docker-compose -ErrorAction SilentlyContinue

    if ($DockerCompose) {
        Run-Command "docker-compose" @("build")
    }
    else {
        Run-Command "docker" @("compose", "build")
    }

    Write-Host "Step 6: Deploying to Kubernetes..."
    & (Join-Path $ProjectPath "k8s\deploy.ps1")

    if ($LASTEXITCODE -ne 0) {
        throw "Kubernetes deployment failed with exit code $LASTEXITCODE"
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
