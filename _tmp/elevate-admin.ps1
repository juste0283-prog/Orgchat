$Output = New-Object System.Collections.Generic.List[string]
$ErrorList = New-Object System.Collections.Generic.List[string]

$psi = New-Object System.Diagnostics.ProcessStartInfo
$psi.FileName = 'powershell.exe'
$psi.Arguments = '-NoProfile -ExecutionPolicy Bypass -File "e:/OrgChat/_tmp/setup-postgres-admin.ps1"'
$psi.UseShellExecute = $false
$psi.RedirectStandardOutput = $true
$psi.RedirectStandardError = $true
$proc = [System.Diagnostics.Process]::Start($psi)
$Output.AddRange($proc.StandardOutput.ReadToEnd().Split([Environment]::NewLine, [StringSplitOptions]::RemoveEmptyEntries))
$proc.WaitForExit()
$ErrorList.AddRange($proc.StandardError.ReadToEnd().Split([Environment]::NewLine, [StringSplitOptions]::RemoveEmptyEntries))
$proc.Dispose()

$Output | Where-Object { $_ } | ForEach-Object { Write-Host $_ }
$ErrorList | Where-Object { $_ } | ForEach-Object { Write-Host "ERROR: $_" }
exit $proc.ExitCode
