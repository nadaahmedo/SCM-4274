
$ErrorActionPreference = "Stop"

$K8sPath = $PSScriptRoot

function Apply-KubectlFile {
    param([string]$FileName)

    $FilePath = Join-Path $K8sPath $FileName

    if (-not (Test-Path $FilePath)) {
        throw "File not found: $FilePath"
    }

    Write-Host "Applying $FileName..."

    & kubectl apply -f $FilePath

    if ($LASTEXITCODE -ne 0) {
        throw "Failed to apply $FileName"
    }
}

Write-Host "Creating namespace..."
Apply-KubectlFile "namespace.yaml"

Write-Host "Creating JWT Secret..."

$SecretScript = Join-Path $K8sPath "create-secret.ps1"
& $SecretScript

if ($LASTEXITCODE -ne 0) {
    throw "JWT Secret creation failed"
}

Write-Host "Deploying ServiceB..."
Apply-KubectlFile "serviceb-deployment.yaml"
Apply-KubectlFile "serviceb-service.yaml"

Write-Host "Deploying ServiceA..."
Apply-KubectlFile "servicea-deployment.yaml"
Apply-KubectlFile "servicea-service.yaml"

Write-Host "Deployment completed successfully!"
