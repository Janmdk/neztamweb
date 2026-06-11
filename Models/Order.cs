namespace NeztamWeb.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public string DeliveryAddress { get; set; } = string.Empty;
        public DateTime? DeliveryDate { get; set; }

        // Navigation properties
        public ApplicationUser? User { get; set; }
        public ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
