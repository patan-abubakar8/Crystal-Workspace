# Run backend and frontend concurrently
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$backend = Start-Process -FilePath "dotnet" -ArgumentList "run --project src/CrystalWorkspace.API/CrystalWorkspace.API.csproj" -WorkingDirectory "$root\Backend" -PassThru
$frontend = Start-Process -FilePath "npm.cmd" -ArgumentList "run dev" -WorkingDirectory "$root\Frontend\web\crystal" -PassThru
Write-Host "Backend PID: $($backend.Id); Frontend PID: $($frontend.Id)"
Write-Host "Press Ctrl+C to stop both."
try { Wait-Process -Id $backend.Id, $frontend.Id } finally { $backend.Kill(); $frontend.Kill() }
