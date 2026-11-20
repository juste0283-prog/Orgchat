$path = 'e:/OrgChat/backend/OrgChat.Infrastructure/Migrations/20261115165655_InitialPostgresSchema.cs'
$lines = Get-Content -LiteralPath $path
for ($i = 0; $i -lt $lines.Count; $i++) {
    if ($lines[$i] -match 'InsertData|AddData|Insert') {
        $start = $i - 3
        if ($start -lt 0) { $start = 0 }
        for ($j = $start; $j -le $i; $j++) {
            Write-Host ("{0:D3}: {1}" -f ($j+1), $lines[$j])
        }
        Write-Host '---'
    }
}
