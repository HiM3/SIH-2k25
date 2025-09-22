## ASP.NET Core 8 Backend Structure Plan

Solution: `SIH.sln`

- src/
  - SIH.Domain/
    - Entities/
    - Enums/
    - ValueObjects/
  - SIH.Contracts/
    - Dtos/
    - Soap/Interfaces/
    - Soap/Models/
  - SIH.Infrastructure/
    - Persistence/
      - SIHDbContext.cs
      - Configurations/
      - Migrations/
    - Repositories/
    - Services/
    - DependencyInjection.cs
  - SIH.Api/
    - Program.cs
    - appsettings.json
    - appsettings.Development.json
    - Soap/
      - Endpoints/
      - Services/
    - Controllers/
    - Mapping/
    - Filters/
    - Middlewares/

- tests/
  - SIH.UnitTests/
  - SIH.IntegrationTests/

- database/
  - ddl.sql
  - seed.sql

Packages:
- Microsoft.EntityFrameworkCore, Npgsql.EntityFrameworkCore.PostgreSQL
- SoapCore
- AutoMapper, AutoMapper.Extensions.Microsoft.DependencyInjection

Conventions:
- snake_case naming, identity keys, created_at/updated_at
- WSDL at `/soap/{Service}.svc?wsdl`