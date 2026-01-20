using Dms.Identity.Domain.Models;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Dms.Identity.Infrastructure.Persistance.EntityFramework
{
    public class DmsIdentityDbContext : IdentityDbContext<User, Role, Guid>, IDataProtectionKeyContext
    {
        public DmsIdentityDbContext(DbContextOptions<DmsIdentityDbContext> options) : base(options)
        {
        }

        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }
    }
}
