using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopServer.Models
{
    public class Expense
    {
        [Key]
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string Reason { get; set; } = string.Empty; // Продажа, Возврат, Брак

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}