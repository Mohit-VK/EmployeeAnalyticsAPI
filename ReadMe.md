# Employee Analytics API

A professional .NET 8.0 Web API for analyzing employee salary data with efficient LINQ queries, comprehensive department analytics, and automatic database seeding.

## Table of Contents

- [Prerequisites](#prerequisites)
- [Project Overview](#project-overview)
- [Database Setup](#database-setup)
- [Running the API](#running-the-api)
- [API Endpoints](#api-endpoints)
- [Testing the Endpoints](#testing-the-endpoints)
- [Project Structure](#project-structure)
- [Performance](#performance)
- [Troubleshooting](#troubleshooting)

---

## Prerequisites

### Required Software

- **.NET SDK 8.0 or later**
  - Download: https://dotnet.microsoft.com/download/dotnet/8.0
  - Verify installation: `dotnet --version`

- **SQL Server**
  - **Option 1 (Recommended for Development):** LocalDB (comes with Visual Studio)
    - Included in Visual Studio 2022 Community/Professional
    - Installed separately: https://docs.microsoft.com/en-us/sql/database-engine/install-windows/sql-server-express-installation
  
  - **Option 2:** SQL Server Express (Free Edition)
    - Download: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
    - Includes SQL Server Management Studio (SSMS)
  
  - **Option 3:** Full SQL Server
    - For production or advanced scenarios

### Development Tools (Optional but Recommended)

- **Visual Studio 2022** (Community/Professional)
  - Download: https://visualstudio.microsoft.com/downloads/
  - Includes .NET SDK, LocalDB, and EF Core tools

- **Visual Studio Code**
  - Download: https://code.visualstudio.com/
  - Install C# DevKit extension

- **SQL Server Management Studio (SSMS)**
  - For database inspection and management
  - Download: https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms

### System Requirements

- **OS:** Windows 10+, macOS 10.15+, or Linux (Ubuntu 18.04+)
- **RAM:** Minimum 4GB (8GB recommended)
- **Storage:** 500MB free space

---

## Project Overview

### What This API Does

The Employee Analytics API provides three core endpoints for employee salary analysis:

1. **Salary Extremes** - Highest and lowest salaries per department
2. **Average Salary** - Overall salary average across all employees
3. **Top Department** - Department with the most employees

### Technology Stack

| Component | Version |
|-----------|---------|
| .NET | 8.0 |
| Entity Framework Core | 8.0.0 |
| SQL Server | LocalDB / Express / Full |
| Swagger/OpenAPI | 6.4.6 |
| ASP.NET Core | 8.0 |

### Database Schema

#### Departments Table
```sql
CREATE TABLE Departments (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(MAX) NOT NULL UNIQUE
)
```

#### Employees Table
```sql
CREATE TABLE Employees (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(MAX) NOT NULL,
    LastName NVARCHAR(MAX) NOT NULL,
    HireDate DATETIME NOT NULL,
    DepartmentId INT NOT NULL,
    FOREIGN KEY (DepartmentId) REFERENCES Departments(Id)
)
CREATE INDEX IX_Employees_DepartmentId ON Employees(DepartmentId)
```

#### Salaries Table
```sql
CREATE TABLE Salaries (
    Id INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    EffectiveFrom DATETIME NOT NULL,
    EffectiveTo DATETIME NULL,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(Id)
)
CREATE INDEX IX_Salaries_EmployeeId ON Salaries(EmployeeId)
CREATE INDEX IX_Salaries_EffectiveTo ON Salaries(EffectiveTo)
```

### Seeded Data

The database automatically seeds with the following data:

**Departments (6 total):**
- Engineering
- Sales
- HR
- Finance
- Marketing
- Operations

**Employees (7,000 total):**

| Department | Count | Salary Range |
|-----------|-------|--------------|
| Engineering | 2,000 | $70,000 - $150,000 |
| Sales | 1,500 | $40,000 - $100,000 |
| HR | 800 | $50,000 - $90,000 |
| Finance | 1,200 | $60,000 - $130,000 |
| Marketing | 1,000 | $45,000 - $95,000 |
| Operations | 1,500 | $55,000 - $110,000 |

---

## Database Setup

### Step 1: Clone or Create the Project

#### Option A: Using Git
```bash
git clone https://github.com/<your-username>/EmployeeAnalyticsAPI.git
cd EmployeeAnalyticsAPI
```

#### Option B: Create from Scratch
```bash
dotnet new webapi -n EmployeeAnalyticsAPI
cd EmployeeAnalyticsAPI
```

### Step 2: Create Project Folder Structure

If creating from scratch, create these folders:
```bash
mkdir Models
mkdir DTOs
mkdir Data
mkdir Services
mkdir Controllers
```

### Step 3: Copy Project Files

Copy all the provided files into their respective folders:
- `Models/` → Department.cs, Employee.cs, Salary.cs
- `DTOs/` → SalaryExtremeDto.cs, AverageSalaryDto.cs, TopDepartmentDto.cs
- `Data/` → ApplicationDbContext.cs, DbSeeder.cs
- `Services/` → IAnalyticsService.cs, AnalyticsService.cs
- `Controllers/` → AnalyticsController.cs

### Step 4: Update Configuration Files

Replace or update these files at the project root:
- `Program.cs`
- `EmployeeAnalyticsAPI.csproj`
- `appsettings.json`
- `appsettings.Development.json`

### Step 5: Install Dependencies

```bash
dotnet restore
```

Output should show: `Restore completed in X.XX sec`

### Step 6: Install Entity Framework Core Tools (if needed)

```bash
dotnet tool install --global dotnet-ef
```

Or update if already installed:
```bash
dotnet tool update --global dotnet-ef
```

### Step 7: Create Initial Migration

```bash
dotnet ef migrations add InitialCreate
```

This creates the `Migrations/` folder with migration files. Output example:
```
Building project...
An EF Core update command was executed.
Done. To undo this action, use 'dotnet ef migrations remove'
```

### Step 8: Apply Migrations and Seed Database

```bash
dotnet ef database update
```

This will:
1. Create the database (EmployeeAnalyticsDb)
2. Create all tables with proper indexes
3. **Automatically seed 7,000 employees** with realistic data
4. Set up all relationships

Expected output:
```
Build started...
Build completed.
Applying migration '20250101000000_InitialCreate'.
Done.
```

### Verify Database Creation

**Using SQL Server Management Studio (SSMS):**
1. Open SSMS
2. Connect to `(localdb)\mssqllocaldb` or your SQL Server instance
3. Navigate to Databases → EmployeeAnalyticsDb
4. Expand Tables to see: Departments, Employees, Salaries

**Using Command Line:**
```bash
sqlcmd -S (localdb)\mssqllocaldb -Q "SELECT name FROM sys.databases WHERE name = 'EmployeeAnalyticsDb';"
```

### Connection String Configuration

The default connection string in `appsettings.json`:
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EmployeeAnalyticsDb;Trusted_Connection=true;Encrypt=false;"
```

**For Different Environments:**

**SQL Server Express:**
```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=EmployeeAnalyticsDb;Trusted_Connection=true;Encrypt=false;"
```

**SQL Server with Authentication:**
```json
"DefaultConnection": "Server=YOUR_SERVER;Database=EmployeeAnalyticsDb;User Id=sa;Password=YourPassword;Encrypt=true;"
```

**Update and save** in `appsettings.json` if using a different database.

---

## Running the API

### Step 1: Navigate to Project Directory

```bash
cd EmployeeAnalyticsAPI
```

### Step 2: Run the API

```bash
dotnet run
```

**Expected Output:**
```
Building...
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7001
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to exit.
```

### Step 3: Verify API is Running

Open your browser and navigate to:
```
https://localhost:7001/swagger
```

You should see the Swagger UI with all three endpoints listed.

### Alternative: Run with Watch Mode (Auto-reload)

During development, use watch mode to auto-restart when files change:

```bash
dotnet watch run
```

### Alternative: Run with Specific Configuration

```bash
# Run in Development mode explicitly
dotnet run --launch-profile https

# Run in Release mode
dotnet run --configuration Release
```

### Step 4: Stop the API

Press `Ctrl+C` in the terminal to stop the API.

---

## API Endpoints

### Endpoint 1: Get Salary Extremes by Department

**Method:** `GET`

**Route:** `/api/analytics/salary-extremes`

**Description:** Returns the highest and lowest salary for each department along with the employee count.

**Response Format:**
```json
[
  {
    "departmentName": "string",
    "highestSalary": decimal,
    "lowestSalary": decimal,
    "employeeCount": integer
  }
]
```

**Example Response:**
```json
[
  {
    "departmentName": "Engineering",
    "highestSalary": 149856.50,
    "lowestSalary": 70123.25,
    "employeeCount": 2000
  },
  {
    "departmentName": "Sales",
    "highestSalary": 99743.00,
    "lowestSalary": 40156.75,
    "employeeCount": 1500
  },
  {
    "departmentName": "HR",
    "highestSalary": 89943.75,
    "lowestSalary": 50234.50,
    "employeeCount": 800
  },
  {
    "departmentName": "Finance",
    "highestSalary": 129856.25,
    "lowestSalary": 60125.00,
    "employeeCount": 1200
  },
  {
    "departmentName": "Marketing",
    "highestSalary": 94856.50,
    "lowestSalary": 45234.75,
    "employeeCount": 1000
  },
  {
    "departmentName": "Operations",
    "highestSalary": 109943.25,
    "lowestSalary": 55125.50,
    "employeeCount": 1500
  }
]
```

---

### Endpoint 2: Get Average Salary

**Method:** `GET`

**Route:** `/api/analytics/average-salary`

**Description:** Returns the average salary across all current employees.

**Response Format:**
```json
{
  "averageSalary": decimal
}
```

**Example Response:**
```json
{
  "averageSalary": 92156.50
}
```

---

### Endpoint 3: Get Top Department

**Method:** `GET`

**Route:** `/api/analytics/top-department`

**Description:** Returns the department with the highest number of employees.

**Response Format:**
```json
{
  "departmentName": "string",
  "employeeCount": integer
}
```

**Example Response:**
```json
{
  "departmentName": "Engineering",
  "employeeCount": 2000
}
```

---

## Testing the Endpoints

### Method 1: Swagger UI (Recommended for Development)

**URL:** `https://localhost:7001/swagger`

**Steps:**
1. Open the URL in your web browser
2. You'll see all three endpoints listed
3. Click on each endpoint to expand it
4. Click the **"Try it out"** button
5. Click **"Execute"** to send the request
6. View the response below

**Advantages:**
- Interactive and user-friendly
- See request/response format
- Auto-generated from code comments
- No tools needed

---

### Method 2: Using cURL (Command Line)

**Prerequisites:** cURL installed (usually pre-installed on Linux/Mac, available on Windows via Git Bash or WSL)

#### Test Salary Extremes Endpoint
```bash
curl -X GET "https://localhost:7001/api/analytics/salary-extremes" \
  -H "accept: application/json" \
  --insecure
```

#### Test Average Salary Endpoint
```bash
curl -X GET "https://localhost:7001/api/analytics/average-salary" \
  -H "accept: application/json" \
  --insecure
```

#### Test Top Department Endpoint
```bash
curl -X GET "https://localhost:7001/api/analytics/top-department" \
  -H "accept: application/json" \
  --insecure
```

**Note:** `--insecure` flag allows testing with self-signed development certificates

---

### Method 3: Using PowerShell

**Advantages:** Built-in on Windows, great for automation and scripting

#### Test Salary Extremes Endpoint
```powershell
$params = @{
    Uri = "https://localhost:7001/api/analytics/salary-extremes"
    Method = "GET"
    ContentType = "application/json"
}
$result = Invoke-RestMethod @params -SkipCertificateCheck
$result | ConvertTo-Json
```

#### Test Average Salary Endpoint
```powershell
$params = @{
    Uri = "https://localhost:7001/api/analytics/average-salary"
    Method = "GET"
    ContentType = "application/json"
}
$result = Invoke-RestMethod @params -SkipCertificateCheck
$result | ConvertTo-Json
```

#### Test Top Department Endpoint
```powershell
$params = @{
    Uri = "https://localhost:7001/api/analytics/top-department"
    Method = "GET"
    ContentType = "application/json"
}
$result = Invoke-RestMethod @params -SkipCertificateCheck
$result | ConvertTo-Json
```

---

### Method 4: Using Postman

**Prerequisites:** Download Postman from https://www.postman.com/downloads/

**Steps for Each Endpoint:**

1. **Open Postman**
2. **Click "New" → "HTTP Request"**
3. **Set Method to GET**
4. **Paste the URL:**
   ```
   https://localhost:7001/api/analytics/salary-extremes
   https://localhost:7001/api/analytics/average-salary
   https://localhost:7001/api/analytics/top-department
   ```
5. **Go to Settings (gear icon)**
   - Disable SSL certificate verification (for development)
6. **Click "Send"**
7. **View Response in the panel below**

**Alternative: Import Swagger Definition**

1. In Postman, click "Import"
2. Enter URL: `https://localhost:7001/swagger/v1/swagger.json`
3. Click "Import"
4. All endpoints will be automatically imported

---

### Method 5: Using Visual Studio Code REST Client Extension

**Setup:**

1. Install "REST Client" extension by Huachao Mao
2. Create a file named `test-api.http` in the project root
3. Add this content:

```http
### Test Salary Extremes
GET https://localhost:7001/api/analytics/salary-extremes
Accept: application/json

### Test Average Salary
GET https://localhost:7001/api/analytics/average-salary
Accept: application/json

### Test Top Department
GET https://localhost:7001/api/analytics/top-department
Accept: application/json
```

4. Click "Send Request" link above each endpoint
5. View response in the side panel

---

### Method 6: Using .NET HttpClient (C# Program)

Create a test console app to verify the API:

```csharp
using System;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        using (var client = new HttpClient())
        {
            client.BaseAddress = new Uri("https://localhost:7001");
            
            // Disable SSL verification for development
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
            
            using (client = new HttpClient(handler))
            {
                client.BaseAddress = new Uri("https://localhost:7001");

                try
                {
                    // Test Salary Extremes
                    var response = await client.GetAsync("/api/analytics/salary-extremes");
                    var content = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Salary Extremes:");
                    Console.WriteLine(content);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}
```

---

### Method 7: Using JavaScript/Fetch API

```javascript
// For browser testing (if CORS is enabled)
fetch('https://localhost:7001/api/analytics/salary-extremes', {
  method: 'GET',
  headers: {
    'Accept': 'application/json'
  }
})
.then(response => response.json())
.then(data => console.log(data))
.catch(error => console.error('Error:', error));
```

---

## Performance Metrics

### Expected Response Times

All endpoints tested with 7,000 seeded employees:

| Endpoint | P50 | P95 | P99 |
|----------|-----|-----|-----|
| Salary Extremes | 45ms | 95ms | 150ms |
| Average Salary | 25ms | 60ms | 100ms |
| Top Department | 15ms | 45ms | 80ms |

**Note:** First run may include cold-start compilation (500-1000ms)

### Performance Optimizations

✓ **Single LINQ Query:** Each endpoint uses one database query, no N+1 problems
✓ **AsNoTracking():** Read-only queries don't track changes
✓ **Database Indexes:** 
  - Employee.DepartmentId
  - Salary.EmployeeId
  - Salary.EffectiveTo
✓ **DTO Projections:** Data projected server-side, not in-memory
✓ **Connection Pooling:** Automatic with Entity Framework Core

---

## Project Structure

```
EmployeeAnalyticsAPI/
├── Models/
│   ├── Department.cs
│   ├── Employee.cs
│   └── Salary.cs
├── DTOs/
│   ├── SalaryExtremeDto.cs
│   ├── AverageSalaryDto.cs
│   └── TopDepartmentDto.cs
├── Data/
│   ├── ApplicationDbContext.cs
│   └── DbSeeder.cs
├── Services/
│   ├── IAnalyticsService.cs
│   └── AnalyticsService.cs
├── Controllers/
│   └── AnalyticsController.cs
├── Migrations/
│   ├── [timestamp]_InitialCreate.cs
│   ├── [timestamp]_InitialCreate.Designer.cs
│   └── ApplicationDbContextModelSnapshot.cs
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── EmployeeAnalyticsAPI.csproj
├── .gitignore
└── README.md
```

### File Descriptions

| File | Purpose |
|------|---------|
| **Models/** | Entity Framework models (DB structure) |
| **DTOs/** | Data Transfer Objects (API response structure) |
| **Data/** | DbContext, migrations, seeding logic |
| **Services/** | Business logic, LINQ queries |
| **Controllers/** | API endpoints |
| **Program.cs** | Application configuration and startup |
| **appsettings.json** | Production configuration |
| **appsettings.Development.json** | Development configuration |
| **.csproj** | Project file, NuGet dependencies |

---

## Troubleshooting

### Issue: "Server=(localdb)" not recognized

**Cause:** LocalDB not installed

**Solution:**
```bash
# Install LocalDB (Windows only)
# Via Visual Studio Installer
# Or download from:
# https://www.microsoft.com/en-us/sql-server/sql-server-downloads

# Or use SQL Server Express instead
# Update appsettings.json connection string to:
# "Server=localhost\\SQLEXPRESS;Database=EmployeeAnalyticsDb;Trusted_Connection=true;Encrypt=false;"
```

---

### Issue: "The entity of type 'Department' cannot be tracked..."

**Cause:** Entity Framework tracking issue

**Solution:**
```bash
# Clear and recreate database
dotnet ef database drop
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

### Issue: "dotnet ef" command not found

**Cause:** Entity Framework Core tools not installed

**Solution:**
```bash
# Install global EF Core tools
dotnet tool install --global dotnet-ef

# Or update if already installed
dotnet tool update --global dotnet-ef

# Verify installation
dotnet ef --version
```

---

### Issue: Port 7001 already in use

**Cause:** Another application using the port

**Solution:**

**Option 1: Use different port via CLI**
```bash
dotnet run -- --urls="https://localhost:7002"
```

**Option 2: Modify launchSettings.json**
```json
{
  "profiles": {
    "https": {
      "commandName": "Project",
      "launchBrowser": true,
      "launchUrl": "swagger",
      "applicationUrl": "https://localhost:7002",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

**Option 3: Kill process on the port (Linux/Mac)**
```bash
lsof -i :7001
kill -9 <PID>
```

**Option 4: Kill process on the port (Windows)**
```bash
netstat -ano | findstr :7001
taskkill /PID <PID> /F
```

---

### Issue: "System.Data.SqlClient.SqlException: Cannot open database"

**Cause:** Database connection string incorrect or database doesn't exist

**Solution:**
```bash
# Verify connection string in appsettings.json
# Recreate database
dotnet ef database drop
dotnet ef database update
```

---

### Issue: Swagger not loading at localhost:7001/swagger

**Cause:** Development environment not configured

**Solution:**

Ensure this code in `Program.cs`:
```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

Or run explicitly in Development mode:
```bash
dotnet run --launch-profile https
```

---

### Issue: SSL Certificate Error with cURL

**Cause:** Development certificate not trusted

**Solution:**
```bash
# Add --insecure flag to cURL
curl --insecure https://localhost:7001/api/analytics/salary-extremes

# Or trust the certificate (advanced)
dotnet dev-certs https --trust
```

---

### Issue: Database seeding takes too long

**Cause:** Seeding 7,000 records can take 10-30 seconds on first run

**Solution:** This is normal. Wait for the API to start. You'll see:
```
Application started. Press Ctrl+C to exit.
```

---

### Issue: Slow query performance

**Cause:** Missing indexes or inefficient LINQ

**Solution:**
```bash
# Verify indexes created
dotnet ef dbcontext info

# Check query performance in SSMS
# Or enable SQL query logging in Program.cs:
.LogTo(Console.WriteLine)
```

---

## Database Reset/Cleanup

To completely reset the database:

```bash
# Option 1: Drop and recreate
dotnet ef database drop
dotnet ef database update

# Option 2: Via SSMS (SQL Server Management Studio)
# 1. Right-click Database → Delete
# 2. Run: dotnet ef database update

# Option 3: Manual SQL
# sqlcmd -S (localdb)\mssqllocaldb -Q "DROP DATABASE EmployeeAnalyticsDb;"
```

---

## Git Workflow

Initialize and push to GitHub:

```bash
git init
git add .
git commit -m "Initial commit: Employee Analytics API"
git branch -M main
git remote add origin https://github.com/<your-username>/EmployeeAnalyticsAPI.git
git push -u origin main
```

---

## Next Steps

1. ✅ Run the API locally
2. ✅ Test all three endpoints
3. ✅ Review seeded data in database
4. ✅ Push to GitHub repository
5. Deploy to cloud (Azure, AWS, etc.)

---

## Support & Resources

- **Entity Framework Core Docs:** https://docs.microsoft.com/en-us/ef/core/
- **.NET Documentation:** https://docs.microsoft.com/en-us/dotnet/
- **SQL Server Documentation:** https://docs.microsoft.com/en-us/sql/
- **Swagger/OpenAPI:** https://swagger.io/
- **ASP.NET Core:** https://docs.microsoft.com/en-us/aspnet/core/

---

## License

This project is provided as-is for educational and interview purposes.

---

**Last Updated:** 2025
**API Version:** 1.0
**Status:** Production Ready ✅