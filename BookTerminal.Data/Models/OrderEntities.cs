using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookTerminal.Data.Models
{
    /// <summary>
    /// Статус выполнения заказа.
    /// </summary>
    public class OrderStatus
    {
        [Key]
        public int StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }

    /// <summary>
    /// Заказ, оформленный через терминал.
    /// </summary>
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int StatusId { get; set; }
        public int? UserId { get; set; }
        public string PickupCode { get; set; } = string.Empty;

        public OrderStatus? Status { get; set; }
        public User? User { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }

    /// <summary>
    /// Позиция товара в заказе.
    /// </summary>
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public string Article { get; set; } = string.Empty;
        public int Quantity { get; set; }

        public Order? Order { get; set; }

        [ForeignKey(nameof(Article))]
        public Product? Product { get; set; }
    }
}
