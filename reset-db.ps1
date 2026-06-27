$ErrorActionPreference = "Stop"
$env:PGPASSWORD = "alexalex"
$psql = "C:\Program Files\PostgreSQL\17\bin\psql.exe"

Write-Host "Dropping database..." -ForegroundColor Yellow
& $psql -h localhost -U postgres -c "DROP DATABASE IF EXISTS langlearn;" 2>$null

Write-Host "Creating database..." -ForegroundColor Yellow
& $psql -h localhost -U postgres -c "CREATE DATABASE langlearn;" 2>$null

Write-Host "Starting API (migrations + seed will apply on startup)..." -ForegroundColor Yellow
Set-Location "$PSScriptRoot\LangLearn.Api"
dotnet run --urls "http://localhost:5045"
