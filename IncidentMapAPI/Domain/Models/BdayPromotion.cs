using System.ComponentModel.DataAnnotations;

namespace IncidentMapAPI.Domain.Models
{
    public class BdayPromotion
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ShopType { get; set; } = string.Empty;
        public string ShopName { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? ShopUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
