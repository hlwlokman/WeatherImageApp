# Architecture Documentation

## System Overview

This application generates weather images using a **serverless fan-out pattern** in Azure.

```
User Request → Start Job → Queue → Fetch Weather → Fan-Out → Create 50 Images → Blob Storage
```

## Components

### 1. Azure Functions (Serverless Compute)
- **StartImageJob** - HTTP endpoint (receives user requests)
- **FetchWeatherData** - Queue trigger (fetches weather data)
- **CreateWeatherImage** - Queue trigger (creates individual images)
- **GetJobStatus** - HTTP endpoint (checks progress)
- **GetJobImages** - HTTP endpoint (returns image URLs)

### 2. Azure Queue Storage (Message Queues)
- **start-job-queue** - Triggers weather data fetch
- **image-job-queue** - Triggers individual image creation (fan-out)

### 3. Azure Blob Storage (File Storage)
- **weather-images** container - Stores all generated images
- Public read access for easy viewing

### 4. Azure Table Storage (NoSQL Database)
- **JobStatus** table - Stores job progress (status, completed, total)
- **JobImages** table - Stores references to created images

## Data Flow

### Step 1: Start Job
```
POST /api/StartImageJob
  ↓
Generate Job ID (GUID)
  ↓
Send message to start-job-queue
  ↓
Return Job ID immediately (fast response)
```

### Step 2: Fetch Weather Data (Background)
```
start-job-queue message
  ↓
FetchWeatherData function triggers
  ↓
Call Buienradar API
  ↓
Get 50 weather stations
  ↓
For each station:
  - Send message to image-job-queue
```

### Step 3: Create Images (Fan-Out Pattern)
```
50 messages in image-job-queue
  ↓
50 CreateWeatherImage functions run in parallel
  ↓
Each function:
  1. Download random image (Unsplash)
  2. Add weather text overlay
  3. Upload to Blob Storage
  4. Update job progress in Table Storage
```

### Step 4: Check Status
```
GET /api/GetJobStatus?jobId=xxx
  ↓
Query JobStatus table
  ↓
Return: { status, completed, total }
```

### Step 5: Get Images
```
GET /api/GetJobImages?jobId=xxx
  ↓
Query JobImages table
  ↓
Build list of blob URLs
  ↓
Return: { images: [...] }
```

## Design Patterns

### 1. Fan-Out Pattern
One weather fetch job creates 50 image jobs that run in parallel.

**Benefits:**
- Fast processing (parallel execution)
- Scalable (Azure auto-scales)
- Fault-tolerant (failed images don't block others)

### 2. Queue-Based Processing
Background work happens in queues, not in HTTP handlers.

**Benefits:**
- Fast API responses (< 1 second)
- Reliable processing (messages retry on failure)
- Decoupled components (easier to maintain)

### 3. Dependency Injection
Services are injected via interfaces (IStorageService, IWeatherService).

**Benefits:**
- Testable code (can mock services)
- Clean separation of concerns
- Easy to swap implementations

## Code Structure

```
src/
├── Functions/          ← Azure Functions (HTTP & Queue triggers)
├── Models/             ← Data models (DTOs, entities)
├── Services/           ← Business logic (weather, storage)
│   ├── Interfaces/     ← Service contracts
│   └── Implementations/← Service implementations
├── Program.cs          ← Dependency injection setup
└── *.csproj            ← NuGet packages & settings
```

## Azure Resources

```
Resource Group: WeatherImageApp-RG
│
├── Function App         (runs code)
├── App Service Plan     (Y1 = consumption/free tier)
├── Storage Account      (stores everything)
│   ├── Queues
│   │   ├── start-job-queue
│   │   └── image-job-queue
│   ├── Tables
│   │   ├── JobStatus
│   │   └── JobImages
│   └── Blobs
│       └── weather-images/
│           └── {jobId}/
│               ├── 000.jpg
│               ├── 001.jpg
│               └── ...
└── Application Insights (monitoring/logs)
```

## Scalability

### Automatic Scaling
- Azure Functions auto-scale based on queue length
- If 50 messages arrive, Azure creates 50 function instances
- No manual configuration needed

### Cost-Effective
- Consumption plan (Y1) = pay only for execution time
- First 1 million executions free per month
- This project costs < $1 per month

## Error Handling

### Retries
- Queue messages retry 5 times on failure
- After 5 failures, message goes to poison queue
- Application Insights logs all errors

### Graceful Degradation
- If one image fails, others continue
- Status shows partial completion
- Failed jobs marked as "Failed" in status

## Security

### Public Access
- Blob storage: Public read (requirement for assignment)
- HTTP endpoints: Anonymous access (no auth required)

### Potential Improvements (not required)
- SAS tokens for blob access
- API keys for HTTP endpoints
- Azure AD authentication

## Performance

### Expected Times
- Start job: < 1 second
- Fetch weather: ~2-5 seconds
- Create 50 images: ~2-3 minutes total
- Check status: < 1 second
- Get images: < 1 second

### Bottlenecks
- Unsplash API rate limits (100 requests/hour)
- Image processing (CPU intensive)
- Network latency (downloading images)

## Monitoring

### Application Insights
- All logs automatically sent to App Insights
- Query logs in Azure Portal
- Track errors, performance, dependencies

### Manual Checks
```powershell
# View function logs
az functionapp log tail --name YOUR_FUNCTION_NAME --resource-group WeatherImageApp-RG

# Check queue length
az storage queue show --name start-job-queue --account-name YOUR_STORAGE

# List blobs
az storage blob list --container-name weather-images --account-name YOUR_STORAGE
```

## Testing Strategy

### Manual Testing
1. Start job → Get job ID
2. Check status every 30 seconds
3. Wait for "Completed"
4. Get images → Verify 50 URLs
5. Open random image → See weather overlay

### Automated Testing (not implemented)
- Unit tests for services
- Integration tests for functions
- Load testing with many concurrent jobs

## Future Enhancements

### Could Add:
- SAS tokens for secure blob access
- Authentication on API endpoints
- GitHub Actions for CI/CD
- Custom domain name
- Caching layer (Redis)
- Image thumbnails
- Email notifications when job completes
- Job expiration (delete old jobs/images)