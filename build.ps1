Write-Host "Building Database Compare Tool (.NET 10.0)..." -ForegroundColor Cyan
dotnet restore
dotnet build --verbosity minimal

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Build successful!" -ForegroundColor Green
    Write-Host "`nTo run: cd src\DatabaseCompare.UI && dotnet run" -ForegroundColor Yellow
} else {
    Write-Host "❌ Build failed!" -ForegroundColor Red
}