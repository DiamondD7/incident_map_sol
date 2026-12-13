using IncidentMapAPI.Domain.Models.Requests;
using IncidentMapAPI.Domain.Models.Responses;

namespace IncidentMapAPI.Application.Services
{
    public interface IBdayPromotionService
    {
        Task<List<BdayDataResponse>> GetBdayPromotions();
        Task<BdayDataResponse> CreateBdayPromotion(BdayDataRequests req);
    }
}
