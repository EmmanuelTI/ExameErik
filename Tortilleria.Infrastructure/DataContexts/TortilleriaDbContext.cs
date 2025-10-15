using Microsoft.EntityFrameworkCore;
using Tortillas.Domain.Entities;

namespace Tortilleria.Infrastructure.DataContexts
{
    public class TortilleriaDbContext : DbContext
    {
      
        public DbSet<Usuario> Usuario => Set<Usuario>();
     

        public DbSet<Rol> Rol => Set<Rol>();
     
        public IEnumerable<object> Role { get; internal set; }

        public TortilleriaDbContext(DbContextOptions<TortilleriaDbContext> options) : base(options) { }
    }
}
