# Installation Guide
## Step-by-Step Setup for Beginners

---

## 📥 Part 1: Install Required Software (30 minutes)

### Step 1: Install .NET 8.0 SDK

**What is it?** - Software to run C# code

1. Go to: https://dotnet.microsoft.com/download/dotnet/8.0
2. Click: **"Download .NET SDK x64"** (Windows)
3. Run the downloaded file
4. Click **"Install"**
5. Wait until finished
6. Click **"Close"**

**Test it worked:**
```powershell
dotnet --version
```
Should show: `8.0.xxx`

---

### Step 2: Install Azure CLI

**What is it?** - Tool to control Azure from command line

1. Go to: https://learn.microsoft.com/cli/azure/install-azure-cli-windows
2. Click: **"Download MSI installer"**
3. Run the downloaded file
4. Click **"Install"**
5. Wait until finished
6. **RESTART YOUR COMPUTER** (important!)

**Test it worked:**
```powershell
az --version
```
Should show: `azure-cli 2.xx.x`

---

### Step 3: Install Git

**What is it?** - Version control for your code

1. Go to: https://git-scm.com/download/win
2. Download starts automatically
3. Run the downloaded file
4. Click **"Next"** for all steps (use defaults)
5. Click **"Install"**
6. Click **"Finish"**

**Test it worked:**
```powershell
git --version
```
Should show: `git version 2.xx.x`

---

### Step 4: Install Visual Studio Code (Optional)

**What is it?** - Code editor (makes editing easier)

1. Go to: https://code.visualstudio.com
2. Click **"Download for Windows"**
3. Run the downloaded file
4. Check: **"Add to PATH"**
5. Click **"Install"**

---

## ☁️ Part 2: Create Azure Account (15 minutes)

### Step 5: Sign Up for Azure

1. Go to: https://azure.microsoft.com/free
2. Click **"Start free"**
3. Sign in with Microsoft account (or create new)
4. Fill in your information
5. Add credit card (you WON'T be charged)
6. Complete verification

**You get:**
- €200 free credit
- 12 months free services
- Always-free tier

---

## 📁 Part 3: Create Project Structure (20 minutes)

### Step 6: Create Main Folder

1. Open **File Explorer**
2. Go to: `C:\Users\YourName\Documents`
3. Right-click → **New** → **Folder**
4. Name it: `WeatherImageApp`

---

### Step 7: Create Sub-Folders

Inside `WeatherImageApp`, create these folders:

```
WeatherImageApp/
├── src/
│   ├── Functions/
│   ├── Models/
│   └── Services/
├── infrastructure/
├── scripts/
└── docs/
```

**How to create:**
1. Open `WeatherImageApp` folder
2. Right-click → **New** → **Folder**
3. Create: `src`, `infrastructure`, `scripts`, `docs`
4. Open `src` folder
5. Create: `Functions`, `Models`, `Services`

---

### Step 8: Create All Files

Now create files in each folder. I'll show you ALL files and where they go:

#### Files in `src/Functions/` folder:

**File:** `StartImageJob.cs`
- Copy the code from artifact "StartImageJob.cs"
- Save in: `src/Functions/StartImageJob.cs`

**File:** `FetchWeatherData.cs`
- Copy the code from artifact "FetchWeatherData.cs"
- Save in: `src/Functions/FetchWeatherData.cs`

**File:** `CreateWeatherImage.cs`
- Copy the code from artifact "CreateWeatherImage.cs"
- Save in: `src/Functions/CreateWeatherImage.cs`

**File:** `GetJobStatus.cs`
- Copy the code from artifact "GetJobStatus.cs"
- Save in: `src/Functions/GetJobStatus.cs`

**File:** `GetJobImages.cs`
- Copy the code from artifact "GetJobImages.cs"
- Save in: `src/Functions/GetJobImages.cs`

---

#### Files in `src/Models/` folder:

**File:** `JobMessage.cs`
- Copy the code from artifact "Models/JobMessage.cs"
- Save in: `src/Models/JobMessage.cs`

**File:** `ImageJobMessage.cs`
- Copy the code from artifact "Models/ImageJobMessage.cs"
- Save in: `src/Models/ImageJobMessage.cs`

**File:** `WeatherModels.cs`
- Copy the code from artifact "Models/WeatherModels.cs"
- Save in: `src/Models/WeatherModels.cs`

---

#### Files in `src/Services/` folder:

**File:** `IStorageService.cs`
- Copy the code from artifact "Services/IStorageService.cs"
- Save in: `src/Services/IStorageService.cs`

**File:** `StorageService.cs`
- Copy the code from artifact "Services/StorageService.cs"
- Save in: `src/Services/StorageService.cs`

**File:** `IWeatherService.cs`
- Copy the code from artifact "Services/IWeatherService.cs"
- Save in: `src/Services/IWeatherService.cs`

**File:** `WeatherService.cs`
- Copy the code from artifact "Services/WeatherService.cs"
- Save in: `src/Services/WeatherService.cs`

---

#### Files in `src/` folder (root):

**File:** `Program.cs`
- Copy the code from artifact "Program.cs"
- Save in: `src/Program.cs`

**File:** `WeatherImageApp.csproj`
- Copy the code from artifact "WeatherImageApp.csproj"
- Save in: `src/WeatherImageApp.csproj`

**File:** `host.json`
- Copy the code from artifact "host.json"
- Save in: `src/host.json`

**File:** `local.settings.json`
- Copy the code from artifact "local.settings.json"
- Save in: `src/local.settings.json`

---

#### Files in `infrastructure/` folder:

**File:** `main.bicep`
- Copy the code from artifact "main.bicep"
- Save in: `infrastructure/main.bicep`

**File:** `parameters.json`
- Copy the code from artifact "infrastructure/parameters.json"
- Save in: `infrastructure/parameters.json`

---

#### Files in `scripts/` folder:

**File:** `deploy.ps1`
- Copy the code from artifact "scripts/deploy.ps1"
- Save in: `scripts/deploy.ps1`

**File:** `cleanup.ps1`
- Copy the code from artifact "scripts/cleanup.ps1"
- Save in: `scripts/cleanup.ps1`

---

#### Files in `docs/` folder:

**File:** `api-requests.http`
- Copy the code from artifact "api-requests.http"
- Save in: `docs/api-requests.http`

**File:** `ARCHITECTURE.md`
- Copy the code from artifact "docs/ARCHITECTURE.md"
- Save in: `docs/ARCHITECTURE.md`

---

#### Files in root `WeatherImageApp/` folder:

**File:** `.gitignore`
- Copy the code from artifact ".gitignore"
- Save in: `WeatherImageApp/.gitignore`

**File:** `README.md`
- Copy the code from artifact "README.md"
- Save in: `WeatherImageApp/README.md`

---

## 🚀 Part 4: Deploy to Azure (15 minutes)

### Step 9: Open PowerShell as Administrator

1. Press **Windows key**
2. Type: `PowerShell`
3. Right-click **"Windows PowerShell"**
4. Click **"Run as administrator"**
5. Click **"Yes"** on the popup

---

### Step 10: Navigate to Project Folder

```powershell
cd C:\Users\YourName\Documents\WeatherImageApp
```
(Replace `YourName` with your actual Windows username)

---

### Step 11: Login to Azure

```powershell
az login
```

**What happens:**
1. Browser opens automatically
2. Sign in to your Azure account
3. Close browser when done
4. PowerShell shows your account info

---

### Step 12: Run Deployment Script

```powershell
.\scripts\deploy.ps1
```

**This will:**
1. Create Azure resources (3 min)
2. Build your code (1 min)
3. Deploy to Azure (2 min)
4. **Total: 5-7 minutes**

**Watch for:**
- ✓ Green = success
- Yellow = working
- Red = error (something wrong)

**At the end you get:**
```
YOUR API ENDPOINTS:

Base URL:
https://weatherimgxxxxx.azurewebsites.net

Start new job (POST):
https://weatherimgxxxxx.azurewebsites.net/api/StartImageJob

Check status (GET):
https://weatherimgxxxxx.azurewebsites.net/api/GetJobStatus?jobId=YOUR_JOB_ID

Get images (GET):
https://weatherimgxxxxx.azurewebsites.net/api/GetJobImages?jobId=YOUR_JOB_ID
```

**📋 COPY AND SAVE THESE URLS!**

---

## 🐙 Part 5: Create GitHub Repository (15 minutes)

### Step 13: Create GitHub Account

1. Go to: https://github.com
2. Click **"Sign up"**
3. Enter email, password, username
4. Complete verification
5. Verify your email

---

### Step 14: Create New Repository

1. Go to: https://github.com/new
2. **Repository name:** `WeatherImageApp`
3. **Visibility:** Public
4. **DO NOT** check "Initialize with README"
5. Click **"Create repository"**

---

### Step 15: Add Collaborator

**Method 1 - By Username:**
1. In your repository, click **"Settings"**
2. Click **"Collaborators"** (left menu)
3. Click **"Add people"**
4. Enter: `triplegh2025`
5. Click **"Add triplegh2025 to this repository"**

**Method 2 - By Email:**
1. In your repository, click **"Settings"**
2. Click **"Manage access"**
3. Click **"Invite a collaborator"**
4. Enter: `triplegithub2025@outlook.com`
5. Select role: **"Write"**
6. Click **"Send invitation"**

---

### Step 16: Push Code to GitHub

In PowerShell (in your project folder):

```powershell
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"

git init
git add .
git commit -m "Initial commit - Weather Image App"
git remote add origin https://github.com/YOUR_USERNAME/WeatherImageApp.git
git branch -M main
git push -u origin main
```

**Replace:**
- `Your Name` with your actual name
- `your.email@example.com` with your email
- `YOUR_USERNAME` with your GitHub username

**If asked for password:**
- Use GitHub Personal Access Token (not your password)
- Create token at: https://github.com/settings/tokens

---

## 🧪 Part 6: Test Your Application (10 minutes)

### Step 17: Test with curl

**Start a new job:**
```powershell
curl -X POST https://YOUR_FUNCTION_URL/api/StartImageJob
```

**You should get:**
```json
{
  "jobId": "abc-123-def-456",
  "message": "Job started successfully...",
  "statusUrl": "...",
  "imagesUrl": "..."
}
```

**COPY THE JOB ID!**

---

### Step 18: Wait 2-3 Minutes

The system is:
- Downloading weather data
- Creating 50 images
- Saving to cloud storage

---

### Step 19: Check Status

```powershell
curl "https://YOUR_FUNCTION_URL/api/GetJobStatus?jobId=YOUR_JOB_ID"
```

**You should see:**
```json
{
  "jobId": "abc-123-def-456",
  "status": "Processing",
  "completed": 25,
  "total": 50,
  "progress": "50%"
}
```

**Keep checking until `status` = `"Completed"`**

---

### Step 20: Get Image URLs

```powershell
curl "https://YOUR_FUNCTION_URL/api/GetJobImages?jobId=YOUR_JOB_ID"
```

**You should get:**
```json
{
  "jobId": "abc-123-def-456",
  "status": "Completed",
  "imageCount": 50,
  "images": [
    "https://...blob.core.windows.net/.../000.jpg",
    "https://...blob.core.windows.net/.../001.jpg",
    ...
  ]
}
```

**Copy any image URL and paste in browser!**
You should see: Picture with weather data overlay

---

## 📧 Part 7: Submit Assignment (5 minutes)

### Step 21: Send Submission Email

**To:** triplegithub2025@outlook.com  
**Subject:** Weather Image Assignment - [Your Name]

**Email body:**
```
Hi,

I have completed the Weather Image App assignment.

Repository URL: https://github.com/YOUR_USERNAME/WeatherImageApp
Live API URL: https://weatherimgxxxxx.azurewebsites.net

API Endpoints:
- Start Job: https://weatherimgxxxxx.azurewebsites.net/api/StartImageJob
- Check Status: https://weatherimgxxxxx.azurewebsites.net/api/GetJobStatus?jobId=TEST_ID
- Get Images: https://weatherimgxxxxx.azurewebsites.net/api/GetJobImages?jobId=TEST_ID

Test Job ID (for verification): YOUR_TEST_JOB_ID

Thank you,
[Your Name]
[Your Student Number]
```

**Replace:**
- `YOUR_USERNAME` - Your GitHub username
- `weatherimgxxxxx` - Your actual function app name
- `YOUR_TEST_JOB_ID` - A job ID you tested with
- `[Your Name]` - Your actual name
- `[Your Student Number]` - Your student number

---

## ✅ Final Checklist

Before submitting, verify:

- [ ] All 22 files created in correct folders
- [ ] Code deployed to Azure successfully
- [ ] API tested (start job returns job ID)
- [ ] Job completes (status shows "Completed")
- [ ] Images generate (50 URLs returned)
- [ ] Images viewable (open URL in browser)
- [ ] GitHub repository created
- [ ] Collaborator added (`triplegh2025`)
- [ ] Code pushed to GitHub
- [ ] Email sent with all required info

---

## 🆘 Troubleshooting

### Problem: "dotnet command not found"
**Solution:** Restart computer after installing .NET

### Problem: "az command not found"
**Solution:** Restart computer after installing Azure CLI

### Problem: Deploy script fails
**Solution:** 
1. Make sure you ran `az login`
2. Check all files are in correct folders
3. Run `.\scripts\deploy.ps1` again

### Problem: "500 Internal Server Error"
**Solution:**
1. Wait 5-10 minutes (Azure is still starting)
2. Check Azure Portal for errors
3. Redeploy: `.\scripts\deploy.ps1`

### Problem: Images don't appear
**Solution:**
1. Check status is "Completed"
2. Wait full 3 minutes
3. Try starting a new job

### Problem: Git push fails
**Solution:**
1. Create Personal Access Token on GitHub
2. Use token as password (not your GitHub password)
3. Token creation: https://github.com/settings/tokens

---

## 🎓 Understanding the Structure

**Why folders?**
- **src/Functions** - All HTTP and Queue triggered functions
- **src/Models** - Data structures (what data looks like)
- **src/Services** - Business logic (how things work)
- **infrastructure** - Azure resources definition
- **scripts** - Automation scripts
- **docs** - Documentation

**Why separate Services?**
- Clean code (easier to read)
- Testable (can test parts separately)
- Reusable (use same code in different places)
- Professional structure

---

## ⏱️ Total Time Estimate

- Install software: 30 minutes
- Create Azure account: 15 minutes
- Create project files: 20 minutes
- Deploy to Azure: 15 minutes
- Create GitHub repo: 15 minutes
- Test application: 10 minutes
- Submit: 5 minutes

**Total: ~2 hours**

---

## 📚 Next Steps After Submission

1. **Don't delete Azure resources** until after grading
2. **Keep your repository** for your portfolio
3. **Learn more:**
   - Read `docs/ARCHITECTURE.md` to understand how it works
   - Try modifying the code
   - Add more features

---

**Good luck! You can do this! 🎉**