using IncidentMapAPI.Application.Interfaces.Repositories;
using IncidentMapAPI.Domain.Models;
using IncidentMapAPI.Domain.Models.Requests;
using Microsoft.EntityFrameworkCore;

namespace IncidentMapAPI.Infrastructure.Persistence.Repositories
{
    public class BdayPromotionRepository : IBdayPromotionRepository
    {
        private readonly AppDbContext _context;
        public BdayPromotionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BdayPromotion>> GetBdayPromotions()
        {
            return await _context.BdayPromotionTable.ToListAsync();
        }

        public async Task<BdayPromotion>CreateBdayPromotionAsync(BdayDataRequests req)
        {
            var newBday = new BdayPromotion
            {
                ShopName = req.ShopName,
                ShopType = req.ShopType,
                ShopUrl = req.ShopUrl,
                Title = req.Title,
                Description = req.Description
            };

            _context.BdayPromotionTable.Add(newBday);
            await _context.SaveChangesAsync();

            return newBday;
        }
    }
}
