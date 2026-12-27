using Ghando.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Ghando.Identity.PersistenceEF;

public class EFIdentityDataContext
    : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public EFIdentityDataContext(DbContextOptions<EFIdentityDataContext> options)
        : base(options) { }
}