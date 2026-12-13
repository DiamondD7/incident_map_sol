using IncidentMapAPI.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace IncidentMapAPI.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>opt) : base(opt)
        {
            
        }

        public DbSet<Incident>IncidentTable { get; set; }
        public DbSet<Promotion> PromotionTable { get; set; }

        public DbSet<PromotionImages> PromotionImagesTable { get; set; }
        public DbSet<Deals> DealsTable { get; set; }
        public DbSet<BdayPromotion> BdayPromotionTable { get; set; }
    }
}
