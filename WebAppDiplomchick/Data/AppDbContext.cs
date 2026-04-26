using Microsoft.EntityFrameworkCore;
using WebAppDiplomchick.Models;

namespace WebAppDiplomchick.Data
{

    public class AppDbContext : DbContext
    {
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Maintenance> Maintenances { get; set; }
        public DbSet<SparePart> SpareParts { get; set; }
        public DbSet<EventLog> EventLogs { get; set; }
        public DbSet<User> Users { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();

    }

}