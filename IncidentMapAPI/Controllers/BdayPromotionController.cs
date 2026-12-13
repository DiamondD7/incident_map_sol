using IncidentMapAPI.Application.Services;
using IncidentMapAPI.Domain.Models.Requests;
using IncidentMapAPI.Domain.Models.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IncidentMapAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BdayPromotionController : ControllerBase
    {
        private readonly IBdayPromotionService _bdayService;
        public BdayPromotionController(IBdayPromotionService bdayService)
        {
            _bdayService = bdayService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBdayPromotions()
        {
            var result = await _bdayService.GetBdayPromotions();
            
            if(result == null || !result.Any())
            {
                return NotFound(new BdayDataResponse { });
            }

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBdayPromotion([FromBody] BdayDataRequests req)
        {
            var result = await _bdayService.CreateBdayPromotion(req);

            if(result == null)
            {
                return BadRequest();
            }

            return Ok(result);
        }
    }
}
