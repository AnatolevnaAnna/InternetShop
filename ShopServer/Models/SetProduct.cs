using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopServer.Models
{
    public class SetProduct
    {
        [Key]
        public int Id { get; set; }
        public int SetId { get; set; }
        public int ProductId { get; set; }

        [ForeignKey("SetId")]
        public virtual Set? Set { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}