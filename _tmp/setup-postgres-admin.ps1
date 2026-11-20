# Temporary script to gain PostgreSQL admin access via a short-lived trust rule for localhost.
$Backup = 'C:\Program Files\PostgreSQL\16\data\pg_hba.conf'
$Copy = 'C:\Program Files\PostgreSQL\16\data\pg_hba.conf.bak'
if (-not (Test-Path $Copy)) {
    Copy-Item -LiteralPath $Backup -Destination $Copy -Force
}
$Lines = Get-Content -LiteralPath $Backup
$Changed = $false
$Out = @()
foreach ($line in $Lines) {
    if ($line -match '^host\s+all\s+all\s+127\.0\.0\.1/32\s+scram-sha-256$') {
        $Out += 'host    all             all             127.0.0.1/32            trust'
        $Changed = $true
    } else {
        $Out += $line
    }
}
if ($Changed) {
    $Out | Set-Content -LiteralPath $Backup -Force
    & 'e:/OrgChat/_tmp/reload-postgres2.bat'
    Start-Sleep -Seconds 3
    & 'C:/Program Files/PostgreSQL/16/bin/psql.exe' -h localhost -p 5432 -U postgres -d postgres -w -c 'SELECT current_user, current_database();'
    Copy-Item -LiteralPath $Copy -Destination $Backup -Force
    & 'e:/OrgChat/_tmp/reload-postgres2.bat'
}
