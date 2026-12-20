
$ErrorActionPreference = "Stop"

$HasSecret = -not [string]::IsNullOrWhiteSpace($env:JWT_SECRET)
$HasIssuer = -not [string]::IsNullOrWhiteSpace($env:JWT_ISSUER)
$HasAudience = -not [string]::IsNullOrWhiteSpace($env:JWT_AUDIENCE)

if ($HasSecret -and $HasIssuer -and $HasAudience) {

    Write-Host "Updating existing JWT Secret..."

    kubectl create secret generic jwt-secrets `
        --namespace scm-4274 `
        --from-literal=JWT_SECRET="$env:JWT_SECRET" `
        --from-literal=JWT_ISSUER="$env:JWT_ISSUER" `
        --from-literal=JWT_AUDIENCE="$env:JWT_AUDIENCE" `
        --dry-run=client -o yaml | kubectl apply -f -

    if ($LASTEXITCODE -ne 0) {
        throw "Failed to update JWT Secret"
    }

}
elseif (-not $HasSecret -and -not $HasIssuer -and -not $HasAudience) {

    Write-Host "Using existing JWT Secret..."

    kubectl get secret jwt-secrets -n scm-4274

    if ($LASTEXITCODE -ne 0) {
        throw "Existing JWT Secret was not found"
    }

}
else {
    throw "JWT environment variables are incomplete"
}
