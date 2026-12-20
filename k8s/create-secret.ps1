if (-not $env:JWT_SECRET) {
    Write-Host "JWT_SECRET is missing"
    exit 1
}

if (-not $env:JWT_ISSUER) {
    Write-Host "JWT_ISSUER is missing"
    exit 1
}

if (-not $env:JWT_AUDIENCE) {
    Write-Host "JWT_AUDIENCE is missing"
    exit 1
}

kubectl create secret generic jwt-secrets `
    --namespace scm-4274 `
    --from-literal=JWT_SECRET="$env:JWT_SECRET" `
    --from-literal=JWT_ISSUER="$env:JWT_ISSUER" `
    --from-literal=JWT_AUDIENCE="$env:JWT_AUDIENCE" `
    --dry-run=client -o yaml | kubectl apply -f -