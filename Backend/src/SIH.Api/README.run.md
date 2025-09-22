# Run Backend

From `Backend/src/SIH.Api`:

```
dotnet tool install --global dotnet-ef --version 8.*
dotnet restore

# Set connection string in appsettings.Development.json
# Then create and apply EF migrations if desired
# dotnet ef migrations add InitialCreate --project ../SIH.Infrastructure --startup-project .
# dotnet ef database update --project ../SIH.Infrastructure --startup-project .

dotnet run
```