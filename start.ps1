$ErrorActionPreference = "Continue"
$env:PGPASSWORD = "alexalex"
$psql = "C:\Program Files\PostgreSQL\17\bin\psql.exe"

Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "  LangLearn Platform" -ForegroundColor Cyan
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "[1] Checking PostgreSQL..." -ForegroundColor Yellow
& "C:\Program Files\PostgreSQL\17\bin\pg_isready.exe" -h localhost -p 5432 2>$null
if ($LASTEXITCODE -eq 0) {
    Write-Host "  PostgreSQL is running on port 5432" -ForegroundColor Green
} else {
    Write-Host "  WARNING: PostgreSQL not found" -ForegroundColor Red
}

Write-Host ""
Write-Host "[2] Creating database if needed..." -ForegroundColor Yellow
$dbCheck = & $psql -h localhost -U postgres -tAc "SELECT 1 FROM pg_database WHERE datname='langlearn'" 2>$null
if ($dbCheck -ne "1") {
    & $psql -h localhost -U postgres -c "CREATE DATABASE langlearn;" 2>$null
    Write-Host "  Database langlearn created" -ForegroundColor Green
} else {
    Write-Host "  Database langlearn already exists" -ForegroundColor Green
}

Write-Host ""
Write-Host "[3] Applying migrations..." -ForegroundColor Yellow
Set-Location "$PSScriptRoot\LangLearn.Api"
$env:PATH += ";$env:USERPROFILE\.dotnet\tools"
dotnet ef database update 2>$null
Write-Host "  Migrations applied" -ForegroundColor Green

Write-Host ""
Write-Host "==========================================" -ForegroundColor Cyan
Write-Host "  Backend  - http://localhost:5045" -ForegroundColor White
Write-Host "  Swagger  - http://localhost:5045/swagger" -ForegroundColor White
Write-Host "  Frontend - http://localhost:4200" -ForegroundColor White
Write-Host "==========================================" -ForegroundColor Cyan

Write-Host ""
Write-Host "Starting frontend in new window..." -ForegroundColor Yellow
Start-Process cmd -ArgumentList "/k", "title LangLearn Frontend && cd /d $PSScriptRoot\LangLearn && npx ng serve"

Write-Host ""
Write-Host "Starting backend in this window..." -ForegroundColor Yellow
Write-Host ""
dotnet run
