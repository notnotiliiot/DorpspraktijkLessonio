# ✅ Table Names Fixed: Plural → Singular

## Changes Made

### Entity Configuration Updates

All entity configurations have been updated to use singular table names:

| Old Table Name (Plural) | New Table Name (Singular) |
|-------------------------|---------------------------|
| `Clients` | `Client` |
| `Trainers` | `Trainer` |
| `Lessons` | `Lesson` |
| `LessonRegistrations` | `LessonRegistration` |
| `MembershipCards` | `MembershipCard` |
| `CreditTransactions` | `CreditTransaction` |

### Updated Files

✅ `Infrastructure/Persistence/Configurations/ClientConfiguration.cs`  
✅ `Infrastructure/Persistence/Configurations/TrainerConfiguration.cs`  
✅ `Infrastructure/Persistence/Configurations/LessonConfiguration.cs`  
✅ `Infrastructure/Persistence/Configurations/LessonRegistrationConfiguration.cs`  
✅ `Infrastructure/Persistence/Configurations/MembershipCardConfiguration.cs`  
✅ `Infrastructure/Persistence/Configurations/CreditTransactionConfiguration.cs`

### Migration Created

✅ **Migration**: `20260204124706_RenameTablesToSingular`

This migration will:
1. Rename all tables from plural to singular
2. Update all foreign key constraints
3. Rename all indexes to match new table names
4. Preserve all existing data

## How to Apply

The migration will be **automatically applied** when you run the application, thanks to the auto-migration code in `Program.cs`.

### Option 1: Run the Application (Recommended)
```bash
cd WebUI
dotnet run
```

The migration will be applied automatically on startup.

### Option 2: Manual Migration (Alternative)
```bash
cd Infrastructure
dotnet ef database update --startup-project ..\WebUI\WebUI.csproj --context LessonioDbContext
```

## What Happens During Migration

1. ✅ All foreign keys are temporarily dropped
2. ✅ Primary keys are dropped
3. ✅ Tables are renamed to singular form
4. ✅ Indexes are renamed to match new table names
5. ✅ Primary keys are recreated
6. ✅ Foreign keys are recreated with updated references
7. ✅ **All your data is preserved**

## Verification

After running the application, check your database:

```sql
-- You should see these tables (singular):
SELECT name FROM sys.tables ORDER BY name;

-- Expected result:
-- Client
-- CreditTransaction
-- Lesson
-- LessonRegistration
-- MembershipCard
-- Trainer
-- __EFMigrationsHistory
```

## Why This Matters

### Before (Plural - EF Convention):
```csharp
public DbSet<Client> Clients { get; set; }  // Table: Clients
```

### After (Singular - Your Preference):
```csharp
public DbSet<Client> Clients { get; set; }  // Table: Client
```

This follows common naming conventions where:
- **Entity classes** are singular (Client, Lesson)
- **DbSet properties** can be plural (Clients, Lessons) for readability
- **Table names** are now singular (Client, Lesson) as per your preference

## Next Steps

✅ **Status**: Ready to run!

Just start the application and the migration will be applied automatically:
```bash
cd WebUI
dotnet run
```

---

**Note**: This is a **safe operation** - all your existing data will be preserved during the table rename operations.
