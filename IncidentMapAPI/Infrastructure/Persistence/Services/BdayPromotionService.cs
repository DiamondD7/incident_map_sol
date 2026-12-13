using IncidentMapAPI.Application.Interfaces.Repositories;
using IncidentMapAPI.Application.Services;
using IncidentMapAPI.Domain.Models.Requests;
using IncidentMapAPI.Domain.Models.Responses;

namespace IncidentMapAPI.Infrastructure.Persistence.Services
{
    public class BdayPromotionService : IBdayPromotionService
    {
        private readonly IBdayPromotionRepository _bdayRepo;
        public BdayPromotionService(IBdayPromotionRepository bdayRepo)
        {
            _bdayRepo = bdayRepo;
        }

        public async Task<List<BdayDataResponse>> GetBdayPromotions()
        {
            var promotions = await _bdayRepo.GetBdayPromotions();
            if(promotions == null || !promotions.Any())
            {
                return null;
            }

           var dto = promotions.Select(x => new BdayDataResponse
            {
                Id = x.Id,
                ShopName = x.ShopName,
                ShopType = x.ShopType,
                ShopUrl = x.ShopUrl,
                Title = x.Title,
                Description = x.Description
            }).ToList();

            return dto;
        }


        public async Task<BdayDataResponse>CreateBdayPromotion(BdayDataRequests req)
        {
            var addPromotion = await _bdayRepo.CreateBdayPromotionAsync(req);

            var response = new BdayDataResponse
            {
                Id = addPromotion.Id,
                ShopName = addPromotion.ShopName,
                ShopType = addPromotion.ShopType,
                ShopUrl = addPromotion.ShopUrl,
                Title = addPromotion.Title,
                Description = addPromotion.Description
            };

            return response;
        }
    }
}
