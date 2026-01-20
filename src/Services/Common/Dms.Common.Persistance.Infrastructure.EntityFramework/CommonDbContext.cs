using Dms.Common.Domain.Entities;
using Dms.Common.Infrastructure.Persistance.EntityFramework.EntityConfigurations;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Infrastructure.Persistance.EntityFramework
{
    public class CommonDbContext : DbContext, IDbContext
    {
        public CommonDbContext(DbContextOptions<CommonDbContext> options) : base(options) { }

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
        public DbSet<Domain.Entities.RestrictionReason> RestrictionReasons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CountryConfiguration());
            modelBuilder.ApplyConfiguration(new CityConfiguration());
            modelBuilder.ApplyConfiguration(new RegionConfiguration());
            modelBuilder.ApplyConfiguration(new DentalServiceConfiguration());
            modelBuilder.ApplyConfiguration(new DentalServiceGroupConfiguration());
            modelBuilder.ApplyConfiguration(new DiagnoseConfiguration());
            modelBuilder.ApplyConfiguration(new ServiceCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new ServiceGroupConfiguration());
            modelBuilder.ApplyConfiguration(new ToothConfiguration());
            modelBuilder.ApplyConfiguration(new ProfessionConfiguration());
            modelBuilder.ApplyConfiguration(new PriceConfiguration());
            modelBuilder.ApplyConfiguration(new RestrictionReasonConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
