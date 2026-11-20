$path = 'e:/OrgChat/backend/OrgChat.Infrastructure/Migrations/20261115174159_InitialPostgresSchema.cs'
$lines = Get-Content -LiteralPath $path
for ($i = 0; $i -lt 180; $i++) {
    Write-Host ("{0:D3}: {1}" -f ($i+1), $lines[$i])
}
