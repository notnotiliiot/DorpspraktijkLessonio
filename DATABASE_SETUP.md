# Entity Framework Migrations Setup

## Overview
This project is configured to use **SQL Server LocalDB** with Entity Framework Core migrations. The database is automatically created and migrated when the application starts.

## Configuration

### Connection String
The connection string is configured in `WebUI/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LessonioDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
  }
}
```

### Database Information
- **Server**: SQL Server LocalDB (mssqllocaldb)
- **Database Name**: LessonioDb
- **Authentication**: Windows Authentication (Trusted_Connection)

## Automatic Migrations on Startup

The application is configured to automatically apply pending migrations when it starts. This is handled in `Program.cs`:

```csharp
// Apply migrations and seed data on startup
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = services.GetRequiredService<LessonioDbContext>();
    await context.Database.MigrateAsync();
    
    // Seed initial data
    await SeedDataAsync(context, logger);
}
```

### Initial Seed Data
On first run, the application seeds the database with:
- A sample trainer (John Doe - trainer@lessonio.com)
- A sample client (Jane Smith - client@lessonio.com)

## Manual Migration Commands

If you need to manage migrations manually, use these commands from the solution root:

### Create a New Migration
```bash
cd Infrastructure
dotnet ef migrations add MigrationName --startup-project ..\WebUI\WebUI.csproj --context LessonioDbContext
```

### Apply Migrations
```bash
cd Infrastructure
dotnet ef database update --startup-project ..\WebUI\WebUI.csproj --context LessonioDbContext
```

### Remove Last Migration (if not applied)
```bash
cd Infrastructure
dotnet ef migrations remove --startup-project ..\WebUI\WebUI.csproj --context LessonioDbContext
```

### List All Migrations
```bash
cd Infrastructure
dotnet ef migrations list --startup-project ..\WebUI\WebUI.csproj --context LessonioDbContext
```

### Generate SQL Script
```bash
cd Infrastructure
dotnet ef migrations script --startup-project ..\WebUI\WebUI.csproj --context LessonioDbContext --output migration.sql
```

## Database Schema

The current schema includes the following tables:

### Core Tables
- **Clients** - Customer information
- **Trainers** - Trainer information
- **Lessons** - Lesson schedules and details
- **MembershipCards** - Credit cards for clients
- **LessonRegistrations** - Lesson bookings and attendance
- **CreditTransactions** - Credit transaction history

### Relationships
- `Clients` → `MembershipCards` (One-to-Many)
- `Clients` → `LessonRegistrations` (One-to-Many)
- `Clients` → `CreditTransactions` (One-to-Many)
- `Trainers` → `Lessons` (One-to-Many)
- `Lessons` → `LessonRegistrations` (One-to-Many, Cascade Delete)
- `MembershipCards` → `LessonRegistrations` (One-to-Many)
- `LessonRegistrations` → `CreditTransactions` (One-to-Many, Optional)

## Troubleshooting

### LocalDB Not Installed
If you encounter "LocalDB is not installed", download and install it from:
- SQL Server Express: https://www.microsoft.com/sql-server/sql-server-downloads
- Or install via Visual Studio Installer → Individual Components → SQL Server Express LocalDB

### Connection Issues
1. Verify LocalDB is running:
   ```bash
   sqllocaldb info
   ```

2. Start LocalDB instance:
   ```bash
   sqllocaldb start mssqllocaldb
   ```

3. Check database exists:
   ```bash
   sqllocaldb info mssqllocaldb
   ```

### Migration Errors
If you encounter migration errors:

1. **Check if migrations are pending:**
   ```bash
   cd Infrastructure
   dotnet ef migrations list --startup-project ..\WebUI\WebUI.csproj
   ```

2. **Drop database and recreate (CAUTION - deletes all data):**
   ```bash
   cd Infrastructure
   dotnet ef database drop --startup-project ..\WebUI\WebUI.csproj --context LessonioDbContext
   dotnet ef database update --startup-project ..\WebUI\WebUI.csproj --context LessonioDbContext
   ```

3. **Reset to specific migration:**
   ```bash
   cd Infrastructure
   dotnet ef database update MigrationName --startup-project ..\WebUI\WebUI.csproj --context LessonioDbContext
   ```

## Production Considerations

For production deployment:

1. **Disable automatic migrations** - Remove or comment out the `MigrateAsync()` call in `Program.cs`

2. **Use SQL Scripts** - Generate and review SQL scripts before applying:
   ```bash
   dotnet ef migrations script --startup-project ..\WebUI\WebUI.csproj --output production-migration.sql
   ```

3. **Update Connection String** - Use a proper production SQL Server in `appsettings.Production.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=your-server;Database=LessonioDb;User Id=your-user;Password=your-password;TrustServerCertificate=true"
     }
   }
   ```

4. **Use Azure SQL Database** or other managed database services for production workloads

## Next Steps

✅ **Phase 1.2 Complete** - Database is configured and ready!

Continue to **Phase 1.3** in the Implementation Plan to add Core Services (CreditTransactionService, LessonRegistrationService)
 
## Entity Framework Migration Commands (Package Manager Console)

If you prefer to use the Visual Studio **Package Manager Console** (PMC) instead of the CLI, use the following commands. Make sure to set the **Default Project** in PMC to `Infrastructure` and run the commands from the solution root.

### Create a New Migration
```powershell
Add-Migration MigrationName -StartupProject WebUI -Context LessonioDbContext
```

### Apply Migrations
```powershell
Update-Database -StartupProject WebUI -Context LessonioDbContext
```

### Remove Last Migration (if not applied)
```powershell
Remove-Migration -StartupProject WebUI -Context LessonioDbContext
```

### List All Migrations
```powershell
Get-Migration -StartupProject WebUI -Context LessonioDbContext
```

### Generate SQL Script
```powershell
Script-Migration -StartupProject WebUI -Context LessonioDbContext -Output migration.sql
```
