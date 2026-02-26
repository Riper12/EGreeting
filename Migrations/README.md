# Migrations

Run the following commands to generate migrations:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

These migrations will be auto-generated based on the ApplicationDbContext and ApplicationUser models.
The DbInitializer will automatically seed demo data on first run.
