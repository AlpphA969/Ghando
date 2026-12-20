using Ghando.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Ghando.PersistenceEF;

public class EFDataContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public EFDataContext(DbContextOptions<EFDataContext> options) : base(options) { }

    public DbSet<Ghando.Entity.Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
