@echo off
set PGPASSWORD=postgres
"C:\Program Files\PostgreSQL\16\bin\createdb.exe" -h localhost -p 5432 -U postgres -w orgchat
if errorlevel 1 (
    echo Failed to create orgchat database
    exit /b 1
)
echo orgchat database created
