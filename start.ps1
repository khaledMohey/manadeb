# تشغيل WDMS — API + React
$root = $PSScriptRoot
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root'; dotnet run --project src\WDMS.Api\WDMS.Api.csproj"
Start-Sleep -Seconds 4
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$root\client'; npm run dev"
Write-Host "API: http://localhost:5000/swagger"
Write-Host "App: http://localhost:5173"
