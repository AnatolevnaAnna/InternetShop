using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopServer.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalSum { get; set; }
        public string Status { get; set; } = "Новый"; // Новый, Оплачен, Отгружен, Завершён

        [ForeignKey("ClientId")]
        public virtual Client? Client { get; set; }
    }
}