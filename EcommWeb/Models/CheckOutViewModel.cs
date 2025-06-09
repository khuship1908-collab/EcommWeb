// Models/CheckoutViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace EcommWeb.Models
{
    public class CheckoutViewModel
    {
        [Required]
        public string  ShippingAddress { get; set; }

        [Required]
        public string BillingAddress { get; set; }

        public List<CartItem> CartItems { get; set; }
        public decimal Total => (CartItems?.Sum(c => c.Price * c.Quantity)) ?? 0;


    }

}
