using Microsoft.AspNetCore.Identity;

namespace EcommWeb.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; }  // Foreign key to your User table
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string ShippingAddress { get; set; }
        public string BillingAddress { get; set; }
        public decimal TotalAmount { get; set; }

        public IdentityUser User { get; set; }
        public List<OrderItem> OrderItems { get; set; }
    }

}
