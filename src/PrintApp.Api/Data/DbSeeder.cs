using PrintApp.Api.Domain;

namespace PrintApp.Api.Data;

public static class DbSeeder
{
    public static readonly Guid DemoTenantId = Guid.Parse("123e4567-e89b-12d3-a456-426614174000");

    public static async Task SeedAsync(PrintAppDbContext dbContext)
    {
        if (dbContext.Tenants.Any())
        {
            return;
        }

        dbContext.Tenants.Add(new TenantEntity
        {
            Id = DemoTenantId,
            Name = "Demo Tenant",
            CreatedAt = DateTime.UtcNow
        });

        dbContext.Users.AddRange(
            new UserEntity
            {
                Id = 1,
                TenantId = DemoTenantId,
                Email = "alex@demo.local",
                DisplayName = "Alex Carter"
            },
            new UserEntity
            {
                Id = 2,
                TenantId = DemoTenantId,
                Email = "sam@demo.local",
                DisplayName = "Sam Walker"
            });

        dbContext.Printers.AddRange(
            new PrinterEntity
            {
                Id = 1,
                TenantId = DemoTenantId,
                Name = "Main Office Printer",
                Location = "Floor 2"
            },
            new PrinterEntity
            {
                Id = 2,
                TenantId = DemoTenantId,
                Name = "Warehouse Printer",
                Location = "Dock A"
            });

        dbContext.PrintJobs.AddRange(
            new PrintJobEntity
            {
                Id = 1,
                TenantId = DemoTenantId,
                UserId = 1,
                PrinterId = 1,
                Title = "Quarterly Report Q4 2023",
                Pages = 25,
                Status = JobStatus.Completed,
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new PrintJobEntity
            {
                Id = 2,
                TenantId = DemoTenantId,
                UserId = 2,
                PrinterId = 2,
                Title = "Shipping Labels",
                Pages = 8,
                Status = JobStatus.Queued,
                CreatedAt = DateTime.UtcNow.AddHours(-6)
            });

        await dbContext.SaveChangesAsync();
    }
}
