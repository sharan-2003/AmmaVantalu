using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AmmaVantalu.Models
{
    public class OrderItem
    {

        [Key]
        public int OrderItemId { get; set; }

        // Foreign key to Order
        [ForeignKey("Order")]
        public int OrderId { get; set; }
        public Order Order { get; set; }

        // Foreign key to Item
        [ForeignKey("Item")]
        public int ItemId { get; set; }
        public Item Item { get; set; }

        // Quantity of the item in this order
        public int Quantity { get; set; }

        // Price of the item at the time of order(single time)
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }
    }
}