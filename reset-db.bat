@echo off
set PGPASSWORD=alexalex
set PSQL="C:\Program Files\PostgreSQL\17\bin\psql.exe"

echo Dropping database...
%PSQL% -h localhost -U postgres -c "DROP DATABASE IF EXISTS langlearn;" >nul 2>&1

echo Creating database...
%PSQL% -h localhost -U postgres -c "CREATE DATABASE langlearn;" >nul 2>&1

echo Starting API (migrations + seed apply on startup)...
cd /d "%~dp0LangLearn.Api"
dotnet run --urls http://localhost:5045
