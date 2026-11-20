$MotsDePasse = @('postgres', 'password', 'admin', 'changeme', 'root', 'secret', 'P@ssw0rd', 'P@ssword', 'rupest', 'pgsql123', 'postgres123', 'postgres1234', 'admin123', 'postgresadmin', 'local', 'localpostgres', 'password123')

foreach ($pwd in $MotsDePasse) {
    $env:PGPASSWORD = $pwd
    $res = & 'C:/Program Files/PostgreSQL/16/bin/psql.exe' -h localhost -p 5432 -U postgres -d postgres -w -c 'SELECT 1' 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "SUCCESS with password: $pwd"
        exit 0
    }
}
Write-Host "FAILED to connect with any tested password."
exit 1
