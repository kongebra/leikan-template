#Requires -Version 7
# Nullstiller det lokale miljøet for TrønderLeikan: postgres-container, Aspire-nettverk, datavolum og Zitadel-bootstrap.
# Rører ikke andre prosjekters containere. Stopp AppHost før du kjører dette.

$ErrorActionPreference = "SilentlyContinue"
Set-Location $PSScriptRoot

# AppHost startes ofte med dotnet run, og da heter prosessen dotnet. Derfor søker vi i kommandolinjen
$appHost = Get-CimInstance Win32_Process -ErrorAction SilentlyContinue | Where-Object { $_.CommandLine -match 'TronderLeikan\.AppHost' }
if (-not $IsWindows) { $appHost = Get-Process | Where-Object { $_.CommandLine -match 'TronderLeikan\.AppHost' } }
if ($appHost) {
    Write-Host "AppHost kjører fortsatt. Stopp den (Ctrl+C) og kjør scriptet igjen."
    exit 1
}

# Samme runtime som Aspire: ASPIRE_CONTAINER_RUNTIME hvis satt, ellers docker før podman
function RuntimeResponds($name) {
    if (-not (Get-Command $name -ErrorAction SilentlyContinue)) { return $false }
    & $name info *> $null
    return $LASTEXITCODE -eq 0
}
$runtime = if ($env:ASPIRE_CONTAINER_RUNTIME) { $env:ASPIRE_CONTAINER_RUNTIME } elseif (RuntimeResponds docker) { "docker" } else { "podman" }
if (-not (RuntimeResponds $runtime)) {
    Write-Host "$runtime svarer ikke, så ingenting er fjernet. Start $runtime og kjør scriptet igjen."
    exit 1
}
Write-Host "Bruker $runtime"

# Postgres-containeren identifiseres på volumet den monterer, ikke på navn
foreach ($c in & $runtime ps -aq --filter "label=com.microsoft.developer.usvc-dev.mountsLabel=type=volume,src=leikan-postgres-data") {
    Write-Host "Fjerner container $((& $runtime inspect $c --format '{{.Name}}').TrimStart('/'))"
    & $runtime rm -f $c | Out-Null
}

# Zitadel-containere er ikke persistente, men kan stå igjen etter en krasj
foreach ($c in & $runtime ps -aq --filter "name=^zitadel-(api|login|proxy)-") {
    Write-Host "Fjerner container $((& $runtime inspect $c --format '{{.Name}}').TrimStart('/'))"
    & $runtime rm -f $c | Out-Null
}

foreach ($n in (& $runtime network ls --format '{{.Name}}' | Where-Object { $_ -match '^aspire-persistent-network-.*-TronderLeikan$' })) {
    Write-Host "Fjerner nettverk $n"
    & $runtime network rm $n | Out-Null
}

& $runtime volume inspect leikan-postgres-data *> $null
if ($LASTEXITCODE -eq 0) {
    Write-Host "Fjerner volum leikan-postgres-data"
    & $runtime volume rm leikan-postgres-data | Out-Null
}

if (Test-Path "src/TronderLeikan.AppHost/zitadel-bootstrap") {
    Write-Host "Fjerner src/TronderLeikan.AppHost/zitadel-bootstrap/"
    Remove-Item -Recurse -Force "src/TronderLeikan.AppHost/zitadel-bootstrap"
}

Write-Host ""
Write-Host "Ferdig. Start på nytt med: dotnet run --project src/TronderLeikan.AppHost"
exit 0
