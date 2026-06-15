using System.ComponentModel.DataAnnotations;

namespace ShopServer.Models
{
    public class Set
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal DiscountPercent { get; set; }
    }
}