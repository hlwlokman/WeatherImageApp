# Weather Image App - Deployment Script

param(
    [string]$ResourceGroupName = "WeatherImageApp-RG",
    [string]$Location = "Spain Central"
)

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "  WEATHER IMAGE APP DEPLOYMENT" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Step 1: Check Azure login
Write-Host "[1/7] Checking Azure login..." -ForegroundColor Yellow
$account = az account show 2>$null
if (-not $account) {
    Write-Host "      Not logged in. Opening login..." -ForegroundColor Yellow
    az login
    if ($LASTEXITCODE -ne 0) {
        Write-Host "ERROR: Failed to login to Azure" -ForegroundColor Red
        exit 1
    }
}
Write-Host "      Logged in successfully" -ForegroundColor Green
Write-Host ""

# Step 2: Create Resource Group
Write-Host "[2/7] Creating resource group..." -ForegroundColor Yellow
Write-Host "      Name: $ResourceGroupName" -ForegroundColor Gray
Write-Host "      Location: $Location" -ForegroundColor Gray
az group create --name $ResourceGroupName --location $Location --output none
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to create resource group" -ForegroundColor Red
    exit 1
}
Write-Host "      Resource group created" -ForegroundColor Green
Write-Host ""

# Step 3: Deploy Azure resources
Write-Host "[3/7] Deploying Azure infrastructure..." -ForegroundColor Yellow
Write-Host "      This takes 2-3 minutes..." -ForegroundColor Gray
$deployment = az deployment group create `
    --resource-group $ResourceGroupName `
    --template-file ./infrastructure/main.bicep `
    --query "properties.outputs" `
    -o json | ConvertFrom-Json

if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to deploy infrastructure" -ForegroundColor Red
    exit 1
}

$functionAppName = $deployment.functionAppName.value
$storageAccountName = $deployment.storageAccountName.value
$functionAppUrl = $deployment.functionAppUrl.value

Write-Host "      Infrastructure deployed" -ForegroundColor Green
Write-Host "      Function App: $functionAppName" -ForegroundColor Cyan
Write-Host "      Storage: $storageAccountName" -ForegroundColor Cyan
Write-Host ""

# Step 4: Build the project
Write-Host "[4/7] Building .NET project..." -ForegroundColor Yellow
Set-Location ./src
dotnet build --configuration Release --output ../build
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to build project" -ForegroundColor Red
    Set-Location ..
    exit 1
}
Set-Location ..
Write-Host "      Project built successfully" -ForegroundColor Green
Write-Host ""

# Step 5: Publish the project
Write-Host "[5/7] Publishing project..." -ForegroundColor Yellow
Set-Location ./src
dotnet publish --configuration Release --output ../publish
if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to publish project" -ForegroundColor Red
    Set-Location ..
    exit 1
}
Set-Location ..
Write-Host "      Project published" -ForegroundColor Green
Write-Host ""

# Step 6: Create deployment package
Write-Host "[6/7] Creating deployment package..." -ForegroundColor Yellow
$publishFolder = "./publish"
$zipFile = "./deploy.zip"

if (Test-Path $zipFile) {
    Remove-Item $zipFile
}

Compress-Archive -Path "$publishFolder/*" -DestinationPath $zipFile
Write-Host "      Package created" -ForegroundColor Green
Write-Host ""

# Step 7: Deploy to Azure
Write-Host "[7/7] Deploying to Azure Function App..." -ForegroundColor Yellow
Write-Host "      This takes 1-2 minutes..." -ForegroundColor Gray
az functionapp deployment source config-zip `
    --resource-group $ResourceGroupName `
    --name $functionAppName `
    --src $zipFile `
    --output none

if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Failed to deploy function app" -ForegroundColor Red
    exit 1
}
Write-Host "      Deployed successfully" -ForegroundColor Green
Write-Host ""

# Clean up temporary files
Write-Host "Cleaning up temporary files..." -ForegroundColor Gray
Remove-Item $zipFile -ErrorAction SilentlyContinue
Remove-Item -Recurse -Force ./publish -ErrorAction SilentlyContinue
Remove-Item -Recurse -Force ./build -ErrorAction SilentlyContinue

# Display success message and URLs
Write-Host ""
Write-Host "=====================================" -ForegroundColor Green
Write-Host "  DEPLOYMENT SUCCESSFUL!" -ForegroundColor Green
Write-Host "=====================================" -ForegroundColor Green
Write-Host ""
Write-Host "YOUR API ENDPOINTS:" -ForegroundColor Cyan
Write-Host ""
Write-Host "  Base URL:" -ForegroundColor Yellow
Write-Host "  $functionAppUrl" -ForegroundColor White
Write-Host ""
Write-Host "  Start new job (POST):" -ForegroundColor Yellow
Write-Host "  $functionAppUrl/api/StartImageJob" -ForegroundColor White
Write-Host ""
Write-Host "  Check status (GET):" -ForegroundColor Yellow
Write-Host "  $functionAppUrl/api/GetJobStatus?jobId=YOUR_JOB_ID" -ForegroundColor White
Write-Host ""
Write-Host "  Get images (GET):" -ForegroundColor Yellow
Write-Host "  $functionAppUrl/api/GetJobImages?jobId=YOUR_JOB_ID" -ForegroundColor White
Write-Host ""
Write-Host "IMPORTANT:" -ForegroundColor Red
Write-Host "  - Save these URLs!" -ForegroundColor White
Write-Host "  - Wait 2-3 minutes after starting a job" -ForegroundColor White
Write-Host "  - Test with: curl -X POST $functionAppUrl/api/StartImageJob" -ForegroundColor White
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "  1. Test the API (see above)" -ForegroundColor White
Write-Host "  2. Push code to GitHub" -ForegroundColor White
Write-Host "  3. Add collaborator: triplegh2025" -ForegroundColor White
Write-Host "  4. Send email to triplegithub2025@outlook.com" -ForegroundColor White
Write-Host ""