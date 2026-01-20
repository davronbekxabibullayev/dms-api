using Dms.Warehouse.Domain.Entities;
using Dms.Warehouse.Infrastructure.Persistance.EntityFramework.EntityTypeConfigurations;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Infrastructure.Persistance.EntityFramework
{
    public class WarehouseDbContext : DbContext, IDbContext
    {
        public WarehouseDbContext(DbContextOptions<WarehouseDbContext> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Income> ProductIncomes { get; set; }
        public DbSet<IncomeItem> ProductIncomeItems { get; set; }
        public DbSet<Outcome> ProductOutcomes { get; set; }
        public DbSet<OutcomeItem> ProductOutcomeItems { get; set; }
        public DbSet<ProductProvider> ProductProviders { get; set; }
        public DbSet<MeasurementUnit> MeasurementUnits { get; set; }
        public DbSet<Domain.Entities.Warehouse> Warehouses { get; set; }
        public DbSet<WarehouseSku> WarehouseSkues { get; set; }
        public DbSet<Sku> Skues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new ProductEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new MeasurementUnitEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ProductProviderEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ProductIncomeEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ProductIncomeItemEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ProductOutcomeEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ProductOutcomeItemEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new WarehouseSkuEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new WarehouseEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new SkuEntityTypeConfiguration());
        }
    }
}
