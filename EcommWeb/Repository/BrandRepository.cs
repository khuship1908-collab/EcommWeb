using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;
using EcommWeb.Models;
using EcommWeb.Repository.Interface;

public class BrandRepository : IBrandRepository
{
    private readonly IDbConnection _db;

    public BrandRepository(IConfiguration config)
    {
        _db = new SqlConnection(config.GetConnectionString("DefaultConnection"));
    }
    public async Task<IEnumerable<Brand>> GetAllAsync()
    {
        return await _db.QueryAsync<Brand>("SELECT * FROM Brands");
    }


    public async Task<IEnumerable<Brand>> GetByCategoryIdAsync(int categoryId)
    {
        return await _db.QueryAsync<Brand>(
            "SELECT * FROM Brands WHERE CategoryId = @CategoryId",
            new { CategoryId = categoryId });
    }


}
