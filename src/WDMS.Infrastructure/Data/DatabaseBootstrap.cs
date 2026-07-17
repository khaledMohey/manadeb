using Microsoft.EntityFrameworkCore;

namespace WDMS.Infrastructure.Data;

public static class DatabaseBootstrap
{
    public static async Task EnsureAsync(WdmsDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        // جداول قد تكون ناقصة في قواعد بيانات قديمة (EnsureCreated لا يحدّث المخطط)
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS Attendances (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                RepresentativeId INTEGER NOT NULL,
                WorkDate TEXT NOT NULL,
                CheckIn TEXT NULL,
                CheckOut TEXT NULL,
                WorkHours REAL NOT NULL DEFAULT 0,
                HourlyRate REAL NOT NULL DEFAULT 0,
                Notes TEXT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NULL,
                IsDeleted INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (RepresentativeId) REFERENCES Representatives(Id)
            );
            """);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS Salaries (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                RepresentativeId INTEGER NOT NULL,
                Year INTEGER NOT NULL,
                Month INTEGER NOT NULL,
                TotalHours REAL NOT NULL DEFAULT 0,
                TotalAmount REAL NOT NULL DEFAULT 0,
                IsPaid INTEGER NOT NULL DEFAULT 0,
                PaidDate TEXT NULL,
                Notes TEXT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NULL,
                IsDeleted INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (RepresentativeId) REFERENCES Representatives(Id)
            );
            """);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS Expenses (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                Description TEXT NOT NULL,
                Amount REAL NOT NULL,
                ExpenseDate TEXT NOT NULL,
                AccountId INTEGER NULL,
                Category TEXT NULL,
                Notes TEXT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NULL,
                IsDeleted INTEGER NOT NULL DEFAULT 0
            );
            """);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS RawMaterials (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Code TEXT NOT NULL,
                CurrentQuantity REAL NOT NULL DEFAULT 0,
                Unit TEXT NOT NULL DEFAULT 'قطعة',
                Notes TEXT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NULL,
                IsDeleted INTEGER NOT NULL DEFAULT 0
            );
            """);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE UNIQUE INDEX IF NOT EXISTS IX_RawMaterials_Code ON RawMaterials(Code);
            """);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS RawMaterialTransactions (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                RawMaterialId INTEGER NOT NULL,
                Type INTEGER NOT NULL,
                Quantity REAL NOT NULL,
                QuantityBefore REAL NOT NULL,
                QuantityAfter REAL NOT NULL,
                Reference TEXT NULL,
                Notes TEXT NULL,
                TransactionDate TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NULL,
                IsDeleted INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (RawMaterialId) REFERENCES RawMaterials(Id)
            );
            """);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS ProductBatches (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                ProductId INTEGER NOT NULL,
                BatchNumber TEXT NOT NULL,
                Quantity REAL NOT NULL,
                RemainingQuantity REAL NOT NULL,
                UnitCost REAL NOT NULL,
                SalePrice REAL NOT NULL,
                ProductionDate TEXT NOT NULL,
                Notes TEXT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NULL,
                IsDeleted INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (ProductId) REFERENCES Products(Id)
            );
            """);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE UNIQUE INDEX IF NOT EXISTS IX_ProductBatches_BatchNumber ON ProductBatches(BatchNumber);
            """);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS ProductBatchMaterials (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                ProductBatchId INTEGER NOT NULL,
                RawMaterialId INTEGER NOT NULL,
                Quantity REAL NOT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NULL,
                IsDeleted INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (ProductBatchId) REFERENCES ProductBatches(Id),
                FOREIGN KEY (RawMaterialId) REFERENCES RawMaterials(Id)
            );
            """);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS RepresentativeStocks (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                RepresentativeId INTEGER NOT NULL,
                ProductId INTEGER NOT NULL,
                ProductBatchId INTEGER NULL,
                BatchNumber TEXT NULL,
                Quantity REAL NOT NULL DEFAULT 0,
                UnitCost REAL NOT NULL DEFAULT 0,
                SalePrice REAL NOT NULL DEFAULT 0,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NULL,
                IsDeleted INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (RepresentativeId) REFERENCES Representatives(Id),
                FOREIGN KEY (ProductId) REFERENCES Products(Id),
                FOREIGN KEY (ProductBatchId) REFERENCES ProductBatches(Id)
            );
            """);

        // إزالة الفهرس القديم القديم عشان نسمح بأكثر من دفعة لنفس المنتج مع المندوب
        try { await db.Database.ExecuteSqlRawAsync("DROP INDEX IF EXISTS IX_RepresentativeStocks_Rep_Product;"); } catch { }

        try { await db.Database.ExecuteSqlRawAsync("ALTER TABLE RepresentativeStocks ADD COLUMN ProductBatchId INTEGER NULL;"); } catch { }
        try { await db.Database.ExecuteSqlRawAsync("ALTER TABLE RepresentativeStocks ADD COLUMN BatchNumber TEXT NULL;"); } catch { }
        try { await db.Database.ExecuteSqlRawAsync("ALTER TABLE RepresentativeStocks ADD COLUMN UnitCost REAL NOT NULL DEFAULT 0;"); } catch { }
        try { await db.Database.ExecuteSqlRawAsync("ALTER TABLE RepresentativeStocks ADD COLUMN SalePrice REAL NOT NULL DEFAULT 0;"); } catch { }

        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS AppUsers (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL,
                PasswordHash TEXT NOT NULL,
                DisplayName TEXT NOT NULL,
                Role INTEGER NOT NULL,
                RepresentativeId INTEGER NULL,
                IsActive INTEGER NOT NULL DEFAULT 1,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NULL,
                IsDeleted INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (RepresentativeId) REFERENCES Representatives(Id)
            );
            """);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE UNIQUE INDEX IF NOT EXISTS IX_AppUsers_Username ON AppUsers(Username);
            """);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS AppSessions (
                Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                UserId INTEGER NOT NULL,
                Token TEXT NOT NULL,
                ExpiresAt TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NULL,
                IsDeleted INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (UserId) REFERENCES AppUsers(Id)
            );
            """);

        await db.Database.ExecuteSqlRawAsync("""
            CREATE UNIQUE INDEX IF NOT EXISTS IX_AppSessions_Token ON AppSessions(Token);
            """);

        // إضافة عمود المندوب على الفواتير إن لم يوجد
        try
        {
            await db.Database.ExecuteSqlRawAsync("""
                ALTER TABLE Invoices ADD COLUMN RepresentativeId INTEGER NULL REFERENCES Representatives(Id);
                """);
        }
        catch { /* العمود موجود مسبقاً */ }

        // إنشاء أدمن افتراضي إن لم يوجد
        var adminExists = await db.AppUsers.AnyAsync(u => u.Username == "admin");
        if (!adminExists)
        {
            db.AppUsers.Add(new WDMS.Domain.Entities.AppUser
            {
                Username = "admin",
                PasswordHash = WDMS.Application.Common.PasswordHasher.Hash("admin123"),
                DisplayName = "المدير",
                Role = WDMS.Domain.Enums.UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }
    }
}
