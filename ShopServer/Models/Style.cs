using System.ComponentModel.DataAnnotations;

namespace ShopServer.Models
{
    public class Style
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}