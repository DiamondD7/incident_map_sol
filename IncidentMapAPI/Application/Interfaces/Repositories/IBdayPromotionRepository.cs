using IncidentMapAPI.Domain.Models;
using IncidentMapAPI.Domain.Models.Requests;

namespace IncidentMapAPI.Application.Interfaces.Repositories
{
    public interface IBdayPromotionRepository
    {
        Task<IEnumerable<BdayPromotion>> GetBdayPromotions();
        Task<BdayPromotion> CreateBdayPromotionAsync(BdayDataRequests req);
    }
}
