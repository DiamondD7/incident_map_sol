namespace IncidentMapAPI.Domain.Models.Requests
{
    public class BdayDataRequests
    {
        public Guid Id { get; set; }
        public string ShopType { get; set; } = string.Empty;
        public string ShopName { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? ShopUrl { get; set; }
    }
}
