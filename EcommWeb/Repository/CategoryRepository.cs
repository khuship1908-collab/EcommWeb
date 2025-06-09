using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;
using EcommWeb.Models;
using EcommWeb.Repository.Interface;

public class CategoryRepository : ICategoryRepository
{
    private readonly IDbConnection _db;

    public CategoryRepository(IConfiguration config)
    {
        _db = new SqlConnection(config.GetConnectionString("DefaultConnection"));
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _db.QueryAsync<Category>("SELECT * FROM Categories");
    }
}
