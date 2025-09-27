using Microsoft.EntityFrameworkCore;
using Egitim.WebApi.Entitiy;

namespace Egitim.WebApi.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options):base(options) { }
        public DbSet<DALMusteri> Musteriler { get; set;}
    }
}
