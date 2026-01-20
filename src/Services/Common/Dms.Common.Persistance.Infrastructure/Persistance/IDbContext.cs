using Dms.Common.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Infrastructure.Persistance
{
    public interface IDbContext
    {
        public DbSet<City> Cities { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<DentalService> DentalServices { get; set; }
        public DbSet<DentalServiceGroup> DentalServiceGroups { get; set; }
        public DbSet<Diagnose> Diagnoses { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
        public DbSet<ServiceGroup> ServiceGroups { get; set; }
        public DbSet<Tooth> Tooth { get; set; }
        public DbSet<Profession> Professions { get; set; }
        public DbSet<Price> Prices { get; set; }
        public DbSet<Specialization> Specializations { get; set; }
        public DbSet<RestrictionReason> RestrictionReasons { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
