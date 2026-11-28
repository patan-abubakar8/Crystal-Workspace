# Run backend and frontend concurrently.
# Backend listens on http://127.0.0.1:5080 (from "Urls" in Backend/src/CrystalSpace.API/appsettings.json).
# The Vite dev server proxies /api to that address and serves the app on http://127.0.0.1:5173.
$root = Split-Path -Parent $MyInvocation.MyCommand.Path

$backend = Start-Process -FilePath "dotnet" `
    -ArgumentList "run", "--project", "src/CrystalSpace.API/CrystalSpace.API.csproj" `
    -WorkingDirectory "$root\Backend" -PassThru

$frontend = Start-Process -FilePath "npm.cmd" `
    -ArgumentList "run", "dev" `
    -WorkingDirectory "$root\Frontend\web\crystal" -PassThru

Write-Host "Backend  PID $($backend.Id)  -> http://127.0.0.1:5080"
Write-Host "Frontend PID $($frontend.Id) -> http://127.0.0.1:5173"
Write-Host "Press Ctrl+C to stop both."

$backendExitNoted = $false
try {
    while ($true) {
        $backend.Refresh()
        $frontend.Refresh()

        if ($backend.HasExited -and -not $backendExitNoted) {
            Write-Warning "Backend exited with code $($backend.ExitCode). If it could not bind http://127.0.0.1:5080, another instance already owns that port."
            $backendExitNoted = $true
        }

        if ($backend.HasExited -and $frontend.HasExited) { break }
        Start-Sleep -Milliseconds 500
    }
} finally {
    foreach ($p in @($backend, $frontend)) {
        if ($p -and -not $p.HasExited) { $p.Kill() }
    }
}
