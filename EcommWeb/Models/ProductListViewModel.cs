namespace EcommWeb.Models
{
    public class ProductListViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int Stock { get; set; }
        public string CategoryId { get; set; }
        public string BrandId { get; set; }
        public string ImageUrl { get; set; }

        public string CategoryName { get; set; }

        public string BrandName { get; set; }



    }
}