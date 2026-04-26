using Microsoft.EntityFrameworkCore;
using WebAppDiplomchick.Models;

namespace WebAppDiplomchick.Data;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (context.Database.IsRelational())
            await context.Database.MigrateAsync();
        else
            await context.Database.EnsureCreatedAsync();

        if (!await context.Users.AnyAsync())
        {
            context.Users.Add(new User
            {
                Login = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = "Admin"
            });
        }

        if (!await context.Departments.AnyAsync())
        {
            context.Departments.AddRange(
                new Department { Name = "Radiology" },
                new Department { Name = "Intensive Care" },
                new Department { Name = "Laboratory" });
        }

        if (!await context.Suppliers.AnyAsync())
        {
            context.Suppliers.AddRange(
                new Supplier { Name = "MedSupply Pro", Phone = "+1-202-555-0101" },
                new Supplier { Name = "BioTech Services", Phone = "+1-202-555-0122" },
                new Supplier { Name = "Clinical Systems", Phone = "+1-202-555-0188" });
        }

        await context.SaveChangesAsync();

        if (!await context.Equipments.AnyAsync())
        {
            var radiologyId = await context.Departments.Where(x => x.Name == "Radiology").Select(x => x.Id).FirstAsync();
            var icuId = await context.Departments.Where(x => x.Name == "Intensive Care").Select(x => x.Id).FirstAsync();
            var labId = await context.Departments.Where(x => x.Name == "Laboratory").Select(x => x.Id).FirstAsync();

            var sup1 = await context.Suppliers.Where(x => x.Name == "MedSupply Pro").Select(x => x.Id).FirstAsync();
            var sup2 = await context.Suppliers.Where(x => x.Name == "BioTech Services").Select(x => x.Id).FirstAsync();
            var sup3 = await context.Suppliers.Where(x => x.Name == "Clinical Systems").Select(x => x.Id).FirstAsync();

            context.Equipments.AddRange(
                new Equipment
                {
                    Name = "MRI Scanner",
                    SerialNumber = "MRI-AX-001",
                    PurchaseDate = DateTime.UtcNow.AddYears(-2),
                    NextMaintenanceDate = DateTime.UtcNow.AddDays(2),
                    DepartmentId = radiologyId,
                    SupplierId = sup1,
                    Status = "Warning"
                },
                new Equipment
                {
                    Name = "Ventilator V300",
                    SerialNumber = "VENT-V300-44",
                    PurchaseDate = DateTime.UtcNow.AddYears(-1),
                    NextMaintenanceDate = DateTime.UtcNow.AddDays(-1),
                    DepartmentId = icuId,
                    SupplierId = sup2,
                    Status = "Critical"
                },
                new Equipment
                {
                    Name = "Blood Analyzer B20",
                    SerialNumber = "LAB-B20-992",
                    PurchaseDate = DateTime.UtcNow.AddMonths(-8),
                    NextMaintenanceDate = DateTime.UtcNow.AddDays(20),
                    DepartmentId = labId,
                    SupplierId = sup3,
                    Status = "Active"
                });
            await context.SaveChangesAsync();
        }

        if (!await context.Maintenances.AnyAsync())
        {
            var eq = await context.Equipments.OrderBy(x => x.Id).ToListAsync();
            if (eq.Count >= 3)
            {
                context.Maintenances.AddRange(
                    new Maintenance
                    {
                        EquipmentId = eq[0].Id,
                        ScheduledDate = DateTime.UtcNow.AddDays(2),
                        Status = "Planned"
                    },
                    new Maintenance
                    {
                        EquipmentId = eq[1].Id,
                        ScheduledDate = DateTime.UtcNow.AddDays(-3),
                        Status = "Overdue"
                    },
                    new Maintenance
                    {
                        EquipmentId = eq[2].Id,
                        ScheduledDate = DateTime.UtcNow.AddDays(-10),
                        CompletedDate = DateTime.UtcNow.AddDays(-9),
                        Status = "Completed"
                    });
            }
        }

        if (!await context.SpareParts.AnyAsync())
        {
            var eq = await context.Equipments.OrderBy(x => x.Id).ToListAsync();
            context.SpareParts.AddRange(
                new SparePart
                {
                    Name = "MRI Cooling Filter",
                    PartNumber = "SP-MRI-001",
                    QuantityInStock = 4,
                    MinimumRequired = 3,
                    EquipmentId = eq.FirstOrDefault()?.Id,
                    UpdatedAt = DateTime.UtcNow
                },
                new SparePart
                {
                    Name = "Ventilator Valve Kit",
                    PartNumber = "SP-VENT-VALVE",
                    QuantityInStock = 1,
                    MinimumRequired = 3,
                    EquipmentId = eq.Skip(1).FirstOrDefault()?.Id,
                    UpdatedAt = DateTime.UtcNow
                },
                new SparePart
                {
                    Name = "Analyzer Sensor Pack",
                    PartNumber = "SP-LAB-SEN-9",
                    QuantityInStock = 8,
                    MinimumRequired = 5,
                    EquipmentId = eq.Skip(2).FirstOrDefault()?.Id,
                    UpdatedAt = DateTime.UtcNow
                });
        }

        await context.SaveChangesAsync();
    }
}
