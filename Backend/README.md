# SIH Backend (ASP.NET Core 8 + EF Core + SOAP)

This backend will use ASP.NET Core 8, EF Core (Npgsql) with snake_case conventions, and SoapCore to expose SOAP services for CRUD and queries.

## Prerequisites
- .NET 8 SDK
- PostgreSQL (Neon recommended)

## Configure
1. Create a Neon PostgreSQL database and obtain the connection string.
2. In `SIH.Api/appsettings.Development.json`, set `ConnectionStrings.SIH`.

Example connection string:
```
Host=<host>;Port=5432;Database=<db>;Username=<user>;Password=<password>;SSL Mode=Require;Trust Server Certificate=true
```

## Migrations
From `Backend/src/SIH.Api`:
```
dotnet tool restore
dotnet restore
# add initial migration
dotnet ef migrations add InitialCreate --project ../SIH.Infrastructure --startup-project .
# apply
dotnet ef database update --project ../SIH.Infrastructure --startup-project .
```

## Run
From `Backend/src/SIH.Api`:
```
dotnet run
```

SOAP WSDL will be available at `/soap/{ServiceName}.svc?wsdl`.

## Projects
- `SIH.Domain`: Entity models
- `SIH.Infrastructure`: EF Core DbContext and persistence
- `SIH.Contracts`: SOAP contracts (service interfaces, DTOs)
- `SIH.Api`: Host application (SOAP endpoints, DI, configuration)