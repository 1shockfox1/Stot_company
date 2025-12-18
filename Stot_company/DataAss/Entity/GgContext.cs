using Microsoft.EntityFrameworkCore;

namespace Stot_company.DataAss.Entity
{
        public class GgContext : DbContext
        {
        public GgContext(DbContextOptions options) : base(options)
        {

            Database.EnsureCreated();
        }

        public DbSet<Client> Clients { get; set; }
            public DbSet<Order> Orders { get; set; }
            public DbSet<Const_Comp> Consts { get; set; }
            public DbSet<Worker> Workers { get; set; }
        }
    }

