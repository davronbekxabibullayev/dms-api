using Dms.Warehouse.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Infrastructure.Persistance
{
    public interface IDbContext
    {
        DbSet<Product> Products { get; set; }
        DbSet<Income> ProductIncomes { get; set; }
        DbSet<IncomeItem> ProductIncomeItems { get; set; }
        DbSet<Outcome> ProductOutcomes { get; set; }
        DbSet<OutcomeItem> ProductOutcomeItems { get; set; }
        DbSet<ProductProvider> ProductProviders { get; set; }
        DbSet<MeasurementUnit> MeasurementUnits { get; set; }
        DbSet<Warehouse.Domain.Entities.Warehouse> Warehouses { get; set; }
        DbSet<WarehouseSku> WarehouseSkues { get; set; }
        DbSet<Sku> Skues { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
