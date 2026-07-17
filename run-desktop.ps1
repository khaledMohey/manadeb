# تشغيل WDMS Desktop — React + Electron + SQLite محلي
$root = $PSScriptRoot
Set-Location "$root\client"

if (-not (Test-Path "node_modules")) {
    Write-Host "تثبيت الحزم..."
    npm install
}

Write-Host "تشغيل تطبيق سطح المكتب (React)..."
npm run desktop:dev
