
using collection_tracker_estradac.Models;
using Microsoft.EntityFrameworkCore;

namespace collection_tracker_estradac.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Comics> Comics {get;set;}
    }
}