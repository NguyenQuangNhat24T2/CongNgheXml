# NutriViet_XML setup

Before running the application, configure the SQL Server connection for the
current laptop. The application reads the `DefaultConnection` value from
`ConnectionStrings`.

## Option 1: local configuration

Copy the connection string into `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=localhost\\SQLEXPRESS;Initial Catalog=NutriBite_XML;Integrated Security=True;TrustServerCertificate=True;"
  }
}
```

Replace the server, database, and authentication values when the laptop uses
a different SQL Server instance.

## Option 2: user secrets

This keeps the connection string out of the repository:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "your-connection-string"
```

The user-secrets value overrides the value in `appsettings.json`.

## Database setup

Create or attach the `NutriBite_XML` database, then apply the Entity Framework
Core migrations:

```powershell
dotnet ef database update
```

Run the application with:

```powershell
dotnet run
```
