# Weather Image Generator

Azure Functions application that generates weather images with current data from Dutch weather stations.

##  Project Overview

This serverless application fetches real-time weather data from 50 weather stations in the Netherlands, downloads nature images, overlays the weather information on each image, and stores them in Azure Blob Storage.

##  Architecture

**Pattern:** Serverless Fan-Out with Queue-Based Processing

```
User Request → HTTP Trigger → Queue → Weather Fetch → Fan-Out (50 parallel) → Image Creation → Blob Storage
```

**Key Components:**
- **Azure Functions** - Serverless compute
- **Queue Storage** - Background job processing (2 queues)
- **Blob Storage** - Image storage with public access
- **Table Storage** - Job status tracking
- **Buienradar API** - Dutch weather data source
- **Unsplash API** - Random nature images

## 📁 Project Structure

```
WeatherImageApp/
│
├── src/                                ← Source code
│   ├── Functions/                      ← Azure Functions
│   │   ├── StartImageJob.cs           ← HTTP: Start new job
│   │   ├── FetchWeatherData.cs        ← Queue: Fetch weather data
│   │   ├── CreateWeatherImage.cs      ← Queue: Create images (fan-out)
│   │   ├── GetJobStatus.cs            ← HTTP: Check job progress
│   │   └── GetJobImages.cs            ← HTTP: Get image URLs
│   │
│   ├── Models/                         ← Data models
│   │   ├── JobMessage.cs              ← Start queue message
│   │   ├── ImageJobMessage.cs         ← Image queue message
│   │   └── WeatherModels.cs           ← Weather data structures
│   │
│   ├── Services/                       ← Business logic
│   │   ├── IStorageService.cs         ← Storage interface
│   │   ├── StorageService.cs          ← Azure Storage operations
│   │   ├── IWeatherService.cs         ← Weather interface
│   │   └── WeatherService.cs          ← Buienradar API integration
│   │
│   ├── Program.cs                      ← Application startup
│   ├── WeatherImageApp.csproj          ← Project dependencies
│   ├── host.json                       ← Function host configuration
│   └── local.settings.json             ← Local development settings
│
├── infrastructure/                     ← Azure infrastructure
│   ├── main.bicep                      ← Infrastructure as Code
│   └── parameters.json                 ← Deployment parameters
│
├── scripts/                            ← Automation scripts
│   ├── deploy.ps1                      ← Full deployment script
│   └── cleanup.ps1                     ← Resource cleanup script
│
├── docs/                               ← Documentation
│   ├── api-requests.http               ← API testing examples
│   └── ARCHITECTURE.md                 ← Technical documentation
│
├── .gitignore                          ← Git ignore rules
└── README.md                           ← This file
```

## 🚀 Deployment

### Prerequisites

- .NET 8.0 SDK
- Azure CLI
- Azure subscription (Azure for Students)
- Git

### Quick Deploy

```powershell
# Login to Azure
az login

# Deploy everything
.\scripts\deploy.ps1 (location in the code is spain central)
```

**Deployment creates:**
- 1 Function App (5 functions)
- 1 Storage Account
- 2 Queues (start-job-queue, image-job-queue)
- 2 Tables (JobStatus, JobImages)
- 1 Blob Container (weather-images, public access)
- 1 Application Insights instance

**Deployment time:** ~5-7 minutes

## 📡 API Endpoints

### Base URL
```
https://wimgappnnuhzpvx23ebo.azurewebsites.net
```

### 1. Start Image Job
```http
POST /api/StartImageJob
```

**Response:**
```json
{
  "jobId": "550e8400-e29b-41d4-a716-446655440000",
  "message": "Job started successfully. Images will be ready in 2-3 minutes.",
  "statusUrl": "/api/GetJobStatus?jobId=550e8400-e29b-41d4-a716-446655440000",
  "imagesUrl": "/api/GetJobImages?jobId=550e8400-e29b-41d4-a716-446655440000"
}
```

### 2. Check Job Status
```http
GET /api/GetJobStatus?jobId={jobId}
```

**Response:**
```json
{
  "jobId": "550e8400-e29b-41d4-a716-446655440000",
  "status": "Processing",
  "completed": 25,
  "total": 50,
  "progress": "50%",
  "updatedAt": "2026-01-26T10:30:00Z"
}
```

**Status values:** `Processing`, `Completed`, `Failed`

### 3. Get Generated Images
```http
GET /api/GetJobImages?jobId={jobId}
```

**Response:**
```json
{
  "jobId": "550e8400-e29b-41d4-a716-446655440000",
  "status": "Completed",
  "imageCount": 50,
  "images": [
    "https://wimgappnnuhzpvx23ebost.blob.core.windows.net/weather-images/550e8400.../000.jpg",
    "https://wimgappnnuhzpvx23ebost.blob.core.windows.net/weather-images/550e8400.../001.jpg",
    ...
  ]
}
```

## 🧪 Testing

### PowerShell Test Script

```powershell
# Start job
$response = Invoke-RestMethod -Method Post -Uri "https://wimgappnnuhzpvx23ebo.azurewebsites.net/api/StartImageJob"
$jobId = $response.jobId
Write-Host "Job ID: $jobId"

# Wait for processing
Start-Sleep -Seconds 180

# Check status
Invoke-RestMethod -Method Get -Uri "https://wimgappnnuhzpvx23ebo.azurewebsites.net/api/GetJobStatus?jobId=$jobId"

# Get images
$images = Invoke-RestMethod -Method Get -Uri "https://wimgappnnuhzpvx23ebo.azurewebsites.net/api/GetJobImages?jobId=$jobId"
Start-Process $images.images[0]
```

### Expected Behavior

1. **Start job** - Returns immediately (< 1 second)
2. **Processing** - Takes 2-3 minutes to create 50 images
3. **Status updates** - Progress tracked in real-time
4. **Images available** - All 50 images publicly accessible

## 🔧 Technologies Used

### Azure Services
- **Azure Functions** (Consumption Plan Y1)
- **Azure Storage Account** (Standard LRS)
- **Queue Storage** (2 queues for background processing)
- **Blob Storage** (Public blob access)
- **Table Storage** (Job tracking)
- **Application Insights** (Monitoring)

### NuGet Packages
- `Microsoft.Azure.Functions.Worker` - Functions runtime
- `Azure.Storage.Queues` - Queue operations
- `Azure.Storage.Blobs` - Blob operations
- `Azure.Data.Tables` - Table operations
- `SixLabors.ImageSharp` - Image processing
- `Microsoft.ApplicationInsights` - Telemetry

### External APIs
- **Buienradar API** - Real-time Dutch weather data
- **Unsplash Source** - Random nature images

## 📋 Assignment Requirements

### Must Have ✅

- [x] HTTP endpoint to start image creation process
- [x] Returns unique job ID immediately
- [x] Queue triggers for background processing
- [x] Blob storage for generated images
- [x] Public blob access (no authentication required)
- [x] Buienradar API integration (50 weather stations)
- [x] Public image API integration (Unsplash)
- [x] HTTP endpoint to fetch generated images
- [x] HTTP file for API documentation (api-requests.http)
- [x] Bicep template with queues
- [x] deploy.ps1 script using dotnet CLI and Azure CLI
- [x] Multiple queues (start-job-queue, image-job-queue)
- [x] Deployed to Azure and working

### Could Have ✅

- [x] Status endpoint for fetching progress
- [x] Job status saved in Table Storage
- [ ] SAS tokens (using public access instead)
- [ ] GitHub Actions for automatic deployment
- [ ] API authentication

### Monitoring & Observability
- Application Insights integration
- Detailed logging at each step
- Real-time progress tracking

## 🔒 Security Considerations

### Current Implementation
- **Anonymous access** on HTTP endpoints (as per requirements)
- **Public blob access** (as per requirements)
- **HTTPS enforced** on all endpoints
- **TLS 1.2 minimum** on storage account


## 📊 Performance

### Expected Metrics
- **API Response Time:** < 1 second
- **Job Processing:** 2-3 minutes for 50 images
- **Concurrent Jobs:** Unlimited (auto-scales)
- **Image Size:** ~100-300 KB per image
- **Storage Cost:** < $1/month for typical usage

### Limitations
- Unsplash rate limit: 50 requests/hour (demo tier)
- Azure Functions cold start: 2-5 seconds
- Maximum queue message size: 64 KB



## 📝 Submission

**Live API:** https://wimgappnnuhzpvx23ebo.azurewebsites.net

**Deployment Region:** Spain Central
