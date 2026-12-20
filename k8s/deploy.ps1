$ErrorActionPreference = "Stop"

Write-Host "Creating namespace..."

kubectl apply -f namespace.yaml

if ($LASTEXITCODE -ne 0) {
    throw "Namespace deployment failed"
}

Write-Host "Creating JWT Secret..."

& .\create-secret.ps1

if ($LASTEXITCODE -ne 0) {
    throw "JWT Secret creation failed"
}

Write-Host "Deploying ServiceB..."

kubectl apply -f serviceb-deployment.yaml
kubectl apply -f serviceb-service.yaml

if ($LASTEXITCODE -ne 0) {
    throw "ServiceB deployment failed"
}

Write-Host "Deploying ServiceA..."

kubectl apply -f servicea-deployment.yaml
kubectl apply -f servicea-service.yaml

if ($LASTEXITCODE -ne 0) {
    throw "ServiceA deployment failed"
}

Write-Host "Deployment completed successfully!"