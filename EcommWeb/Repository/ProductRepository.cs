using EcommWeb.Models;
using EcommWeb.Repository.Interface;
using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;

public class ProductRepository : IProductRepository
{
    private readonly IDbConnection _db;

    public ProductRepository(IConfiguration config)
    {
        _db = new SqlConnection(config.GetConnectionString("DefaultConnection"));
    }
    public async Task<string> GetImageUrlByIdAsync(int productId)
    {
        var sql = "SELECT ImageUrl FROM Products WHERE Id = @Id";
        return await _db.QueryFirstOrDefaultAsync<string>(sql, new { Id = productId });
    }
    // Inserts a new product record into the database
    public async Task AddProductAsync(Product product)
    {
        var sql = @"INSERT INTO Products (Name, Description, Price, CategoryId, BrandId, Stock, ImageUrl) 
                    VALUES (@Name, @Description, @Price, @CategoryId, @BrandId, @Stock, @ImageUrl)";
        await _db.ExecuteAsync(sql, product);
    }

    // Retrieves all non-deleted products
    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        var sql = "SELECT * FROM Products WHERE IsDeleted = 0";
        return await _db.QueryAsync<Product>(sql);
    }

    // Retrieves a single product by ID
    public async Task<Product> GetProductByIdAsync(int id)
    {
        var sql = "SELECT * FROM Products WHERE Id = @Id";
        return await _db.QuerySingleOrDefaultAsync<Product>(sql, new { Id = id });
    }

    //public async Task<Product> GetByIdAsync(int id)
    //{
    //    var sql = "SELECT * FROM Products WHERE Id = @Id AND IsDeleted = 0";
    //    return await _db.QueryFirstOrDefaultAsync<Product>(sql, new { Id = id });
    //}


    // Updates an existing product's details
    public async Task UpdateProductAsync(Product product)
    {
        var sql = @"
            UPDATE Products SET 
                Name = @Name,
                Description = @Description,
                Price = @Price,
                CategoryId = @CategoryId,
                BrandId = @BrandId,
                Stock = @Stock,
                ImageUrl = @ImageUrl
            WHERE Id = @Id";
        await _db.ExecuteAsync(sql, product);
    }

    // Performs a soft delete by setting IsDeleted to true
    public async Task SoftDeleteAsync(int id)
    {
        var sql = "UPDATE Products SET IsDeleted = 1 WHERE Id = @Id";
        await _db.ExecuteAsync(sql, new { Id = id });
    }

    // Retrieves all products along with category and brand names for user display
    public async Task<IEnumerable<ProductListViewModel>> GetAllProductsWithDetailsAsync()
    {
        var sql = @"
            SELECT 
                p.Id, 
                p.Name, 
                p.Price, 
                p.Stock,
                p.ImageUrl,
                p.CategoryId,
                p.BrandId,
                c.Category_Name AS CategoryName,
                b.Brand_Name AS BrandName
            FROM Products p
            INNER JOIN Categories c ON p.CategoryId = c.CategoryId
            INNER JOIN Brands b ON p.BrandId = b.BrandId
            WHERE p.IsDeleted = 0";
        return await _db.QueryAsync<ProductListViewModel>(sql);
    }

    // Retrieves a paginated list of products
    public async Task<IEnumerable<Product>> GetPagedProductsAsync(int page, int pageSize)
    {
        page = Math.Max(1, page);
        int offset = (page - 1) * pageSize;

        var sql = @"SELECT * FROM Products
                ORDER BY Name
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

        return await _db.QueryAsync<Product>(sql, new { Offset = offset, PageSize = pageSize });
    }


    // Returns the total count of non-deleted products
    public async Task<int> GetTotalProductCountAsync()
    {
        var sql = "SELECT COUNT(*) FROM Products WHERE IsDeleted = 0";
        return await _db.ExecuteScalarAsync<int>(sql);
    }

    // Retrieves a product by ID excluding deleted ones
   

}
