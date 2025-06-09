using EcommWeb.Models;

namespace EcommWeb.Repository.Interface
{
    // Interface
    public interface IProductRepository
      {
        Task<IEnumerable<Product>> GetAllAsync();
       
        Task<Product> GetProductByIdAsync(int id);
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task<IEnumerable<ProductListViewModel>> GetAllProductsWithDetailsAsync();
        Task<int> GetTotalProductCountAsync();
        Task<IEnumerable<Product>> GetPagedProductsAsync(int pageNumber, int pageSize);
        Task SoftDeleteAsync(int id);
       // Task<Product> GetByIdAsync(int productId);
        Task<string> GetImageUrlByIdAsync(int productId);
    }
}
