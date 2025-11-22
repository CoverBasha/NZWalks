# NZ Walks REST API

A small REST API built with **ASP.NET Core** to practice authentication/authorization and EF Core modeling. It provides CRUD operations for walks and regions, JWT authentication, role-based access, and file uploads.

---

## Functionality
✅ CRUD operations  
✅ Image upload + file storage  
✅ JWT authentication + Identity users/roles  
✅ Login endpoint returning tokens  
✅ Role-based authorization  
✅ DTOs + AutoMapper  
✅ Validation  

---

## Architecture
✅ Middleware pipeline (auth, logging, exceptions)  
✅ Separate controllers for Regions, Walks, Images, and Auth  
✅ Repository-based data access  
✅ EF Core + SQL Server  
✅ Dependency Injection  

---

## Databases
✅ NZWalksDB – main application data  
✅ IdentityDB – Identity users and roles  

---

## Practiced / Learning Outcomes
✅ API structure  
✅ Authentication/authorization  
✅ EF Core modeling + migrations  
✅ Clean separation of concerns  

---

## Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) 8.0 or later  
- SQL Server (local or remote)  

### Setup
1. Clone the repository:  
```bash
git clone https://github.com/yourusername/NZWalks-REST-API.git
cd NZWalks-REST-API
```

2. Configure appsettings.json with your database connection strings for both NZWalksDB and IdentityDB.
Example:
```json
{
  "ConnectionStrings": {
    "NZWalksConnectionString": "Server=YOUR_SERVER;Database=NZWalksDB;Trusted_Connection=True;",
    "IdentityConnectionString": "Server=YOUR_SERVER;Database=IdentityDB;Trusted_Connection=True;"
  }
}
```
3. Apply migrations and create databases:
```
dotnet ef database update --context NZWalksDbContext
dotnet ef database update --context IdentityDbContext
```
4. Configure `launchSettings.json` for port numbers

5.  Run the application
```
dotnet run
```
