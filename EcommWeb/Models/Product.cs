
using System.ComponentModel.DataAnnotations;

namespace EcommWeb.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product Name is required.")]

        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Price is required.")]

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]

        public decimal Price { get; set; }

       // [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        //[Required(ErrorMessage = "Brand is required.")]
        public int BrandId { get; set; }

        [Required(ErrorMessage = "Stock is required.")]

        [Range(0, int.MaxValue, ErrorMessage = "Stock must be 0 or more.")]

        public int Stock { get; set; }

        

        public string? ImageUrl { get; set; }

        public bool IsDeleted { get; set; }
        // public virtual ICollection<ProductImage> ProductImages { get; set; }
    }
}



