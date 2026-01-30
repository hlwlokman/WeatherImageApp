# Clean up Azure resources after grading
# WARNING: This will delete ALL resources and cannot be undone!

param(
    [string]$ResourceGroupName = "WeatherImageApp-RG"
)

Write-Host ""
Write-Host "=====================================" -ForegroundColor Red
Write-Host "  CLEANUP AZURE RESOURCES" -ForegroundColor Red
Write-Host "=====================================" -ForegroundColor Red
Write-Host ""
Write-Host "WARNING: This will delete:" -ForegroundColor Yellow
Write-Host "  - Resource Group: $ResourceGroupName" -ForegroundColor White
Write-Host "  - All Function Apps" -ForegroundColor White
Write-Host "  - All Storage Accounts" -ForegroundColor White
Write-Host "  - All generated images" -ForegroundColor White
Write-Host "  - Everything in the resource group" -ForegroundColor White
Write-Host ""
Write-Host "This action CANNOT be undone!" -ForegroundColor Red
Write-Host ""

$confirmation = Read-Host "Type 'DELETE' to confirm"

if ($confirmation -ne "DELETE") {
    Write-Host "Cancelled. No resources were deleted." -ForegroundColor Green
    exit 0
}

Write-Host ""
Write-Host "Deleting resource group..." -ForegroundColor Yellow
az group delete --name $ResourceGroupName --yes --no-wait

Write-Host ""
Write-Host "✓ Deletion started (this runs in the background)" -ForegroundColor Green
Write-Host ""
Write-Host "Resources will be fully deleted in 2-5 minutes." -ForegroundColor Gray
Write-Host ""