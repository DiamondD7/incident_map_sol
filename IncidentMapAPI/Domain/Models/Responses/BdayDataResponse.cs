namespace IncidentMapAPI.Domain.Models.Responses
{
    public class BdayDataResponse
    {
        public Guid Id { get; set; }
        public string ShopType { get; set; } = string.Empty;
        public string ShopName { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? ShopUrl { get; set; }
    }
}
