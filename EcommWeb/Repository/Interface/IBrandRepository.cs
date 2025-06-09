namespace EcommWeb.Repository.Interface
{
    public interface IBrandRepository
    {
        Task<IEnumerable<Brand>> GetAllAsync();

        Task<IEnumerable<Brand>> GetByCategoryIdAsync(int categoryId);
        
    }
}
