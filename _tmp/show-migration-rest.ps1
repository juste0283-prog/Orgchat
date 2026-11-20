$path = 'e:/OrgChat/backend/OrgChat.Infrastructure/Migrations/20261115165655_InitialPostgresSchema.cs'
$lines = Get-Content -LiteralPath $path
for ($i = 1299; $i -lt $lines.Count; $i++) {
    Write-Host ("{0:D3}: {1}" -f ($i+1), $lines[$i])
}
