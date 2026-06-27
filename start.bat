@echo off
title LangLearn Platform
set PGPASSWORD=alexalex
set PSQL="C:\Program Files\PostgreSQL\17\bin\psql.exe"

echo ==========================================
echo   LangLearn Platform
echo ==========================================
echo.

echo [1] Checking PostgreSQL...
"C:\Program Files\PostgreSQL\17\bin\pg_isready.exe" -h localhost -p 5432 >nul 2>&1
if %errorlevel% equ 0 (
    echo   PostgreSQL is running on port 5432
) else (
    echo   WARNING: PostgreSQL not found on port 5432
)

echo.
echo [2] Creating database if needed...
%PSQL% -h localhost -U postgres -tc "SELECT 1 FROM pg_database WHERE datname='langlearn'" 2>nul | findstr "1" >nul
if %errorlevel% neq 0 (
    %PSQL% -h localhost -U postgres -c "CREATE DATABASE langlearn;" 2>nul
    echo   Database langlearn created
) else (
    echo   Database langlearn already exists
)

echo.
echo [3] Applying migrations...
cd /d "%~dp0LangLearn.Api"
set PATH=%PATH%;%USERPROFILE%\.dotnet\tools
dotnet ef database update 2>nul
echo   Migrations applied

echo.
echo ==========================================
echo   Backend  - http://localhost:5045
echo   Swagger  - http://localhost:5045/swagger
echo   Frontend - http://localhost:4200
echo ==========================================
echo.
echo Starting frontend in new window...

start "LangLearn Frontend" cmd /k "title LangLearn Frontend && cd /d "%~dp0LangLearn" && npx ng serve"

echo.
echo Starting backend in this window...
echo.
dotnet run
