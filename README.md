# Project.DMS — Document Management System

A modular .NET solution for managing outgoing and incoming documents, sharing, tracking books, permissions, encrypted file storage (Azure Blob), and real‑time notifications.

## Overview
Project.DMS provides a role‑based document workflow platform with secure file handling and a RESTful API. It supports document creation, sharing, publishing, transfer/accept flows, versioning, and tracking books, with encryption at rest for files stored in Azure Blob Storage.

## Features
- Document lifecycle: create, share, publish, transfer, accept incoming
- Tracking books: symbol numbers, arrive/publish dates, receivers
- Organization/Department/Role/Permission model
- File management: versioning and related documents
- File encryption at rest on Azure Blob (AES‑CBC, per‑file key)
- RESTful Web API with Swagger/OpenAPI
- Seed data for quick start
- Docker support

## Architecture
```
Project.DMS.sln
├─ Project.WebAPI/           # ASP.NET Core Web API (entry point)
├─ Project.Service/          # Domain services (business logic)
├─ Project.Data/             # EF Core entities, DbContext, migrations, seed
├─ Project.Model/            # DTOs / ViewModels
├─ Project.Business/         # Infrastructure repositories & Unit of Work
├─ Project.Realtime/         # Real‑time notifications
├─ Project.Common/           # Helpers, mapping profiles, validators
├─ README.md
├─ Dockerfile
└─ docker-compose.yml
```

## Tech Stack
- .NET (ASP.NET Core Web API, C#)
- Entity Framework Core (Code‑First Migrations)
- SQL Server (or compatible RDBMS)
- Azure Blob Storage
- Swagger (OpenAPI)
- Docker / Docker Compose

## Prerequisites
- .NET SDK 8.0 (or the project’s target SDK)
- SQL Server (local/dev) or compatible database
- Azure Storage account (or Azurite for local development)
- Docker Desktop (optional)

## Getting Started
### 1) Configure application settings
Do not commit real `appsettings*.json`. Use the provided template and environment variables.

Steps:
- Copy `Project.WebAPI/appsettings.Template.json` to `Project.WebAPI/appsettings.json` (and optionally `appsettings.Development.json`).
- Fill in your own connection string and Azure Blob settings.
- Prefer overriding secrets via environment variables in development/production.

Key sections:
- Database connection string (`ConnectionStrings:DefaultConnection`)
- Azure Blob Storage (`AzureBlob:ConnectionString`, `AzureBlob:Container`)

Example (Development `appsettings.json`):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ProjectDms;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "AzureBlob": {
    "ConnectionString": "UseDevelopmentStorage=true",
    "Container": "files"
  }
}
```

Environment variable overrides (examples):
```bash
setx ConnectionStrings__DefaultConnection "Server=localhost;Database=ProjectDms;Trusted_Connection=True;TrustServerCertificate=True;"
setx AzureBlob__ConnectionString "UseDevelopmentStorage=true"
setx AzureBlob__Container "files"
```

### 2) Prepare the database
Run EF Core migrations from the solution root or `Project.WebAPI` directory:
```bash
# from solution root
dotnet build

# apply migrations
dotnet ef database update --project Project.Data --startup-project Project.WebAPI
```
Seed data (organizations, departments, roles, permissions, users, tracking books, categories, email templates, etc.) is applied via `Project.Data/Data/SeedData.cs` during initialization.

### 3) Run the API (Development)
Using dotnet:
```bash
# from solution root
dotnet build
cd Project.WebAPI
dotnet run
```
Open Swagger at:
```
https://localhost:xxxx/swagger
http://localhost:xxxx/swagger
```

Using Docker:
```bash
# build image
docker build -t project.dms-api -f Dockerfile .

# run (ensure env vars or appsettings are provided)
docker run -p 5000:8080 --name project-dms project.dms-api
```
Or with Docker Compose:
```bash
docker-compose up -d --build
```

## Core Concepts
### Roles and permissions
- System roles per organization: `ORG_LEADER`, `DEPT_LEADER`, `DOC_HANDLER`, `DOC_OFFICER`, `ADMIN_ORG`, `PRESIDENT`
- Permissions are seeded and mapped to roles in `SeedData.cs`

### Documents
- Outgoing and incoming flows
- Transfer and accept flows for inter‑organization sharing
- Tracking Book numbers, symbol numbers, arrive/publish dates

### Files and versions
- Stored in Azure Blob
- Versioning supported
- Related documents supported

## Security: File encryption at rest
Confidential files are encrypted before uploading to Azure Blob Storage.

- Algorithm: AES (symmetric), CBC mode, PKCS7 padding
- Key size: 128‑bit per file
- IV: random per encryption; prepended to ciphertext
- Storage format: Base64( IV || Ciphertext ) persisted as file bytes
- Filename encryption: original filename encrypted with the per‑file key
- Key storage: Base64 string stored in DB (`FileUpload.EncryptedKey`)

Encryption flow (simplified):
1) Generate a per‑file AES key → `GenerateKey()`
2) Encrypt content → `EncryptToBase64(content, key)` (prepends IV)
3) Encrypt filename → `EncryptToBase64(utf8(fileName), key)`
4) Upload encrypted bytes to Blob → `SaveEncryptedFileToDiskAsync()`
5) Persist `IsEncryptedFile=true`, `EncryptedKey`, `EncryptedFileName`, `Path`

Decryption flow:
1) Download bytes → split IV and ciphertext
2) Decrypt with stored key → `DecryptFromBase64()`
3) Decrypt filename similarly

Access control:
- For confidential documents, file view/download is restricted to authorized receivers (users/departments/organizations defined by the Tracking Book).

## API Documentation
- Swagger UI is available at `/swagger` when the API is running.
- Controllers cover documents, sharing, tracking books, categories, and more.

## Seed Data
Defined in `Project.Data/Data/SeedData.cs`:
- Organizations (e.g., FPT, Greenwich, Polytechnic)
- Departments per organization
- Roles, permissions, role‑permission mappings
- Users per organization (includes `ADMIN_ORG`) with default password `Password123!`
- Tracking books
- Categories per department
- Email templates

## Environment Variables
- `ConnectionStrings__DefaultConnection`
- `AzureBlob__ConnectionString`
- `AzureBlob__Container`

## Troubleshooting
- EF tools missing: `dotnet tool install --global dotnet-ef`
- SSL issues in dev: use HTTP or trust dev certs `dotnet dev-certs https --trust`
- Azure Blob errors: verify `AzureBlob` settings and container existence
- Base64 decrypt errors: ensure `EncryptedFileName` and content are valid Base64 and match the stored key
- Confidential file denied: verify Tracking Book receivers and user membership

## Useful scripts
```bash
# apply migrations (from solution root)
dotnet ef database update --project Project.Data --startup-project Project.WebAPI

# run API
dotnet run --project Project.WebAPI
```

## License
Internal project. All rights reserved.
