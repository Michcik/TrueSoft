
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using TrueSoft.Models;


public class ProductRepository : IProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        using (var connection = new SqlConnection(_connectionString)) 
        {
            return await connection.QueryAsync<Product>(
            "dbo.uspGetAllProducts",
            commandType: CommandType.StoredProcedure);
        }
    }

    public async Task<Product> GetByIdAsync(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            return await connection.QueryFirstOrDefaultAsync<Product>(
            "dbo.uspGetProductById",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
        }
    }

    public async Task<int> AddAsync(Product product)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            var result = await connection.QuerySingleAsync<int>(
            "dbo.uspInsertProduct",
            new
            {
                product.Name,
                product.Description,
                product.Price,
                product.Stock,
                product.CreatedAt
            },
            commandType: CommandType.StoredProcedure);

            return result;
        }
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            var result = await connection.QuerySingleAsync<int>(
            "dbo.uspUpdateProduct",
            new
            {
                product.Id,
                product.Name,
                product.Description,
                product.Price,
                product.Stock
            },
            commandType: CommandType.StoredProcedure);

            return result > 0;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            var result = await connection.QuerySingleAsync<int>(
            "dbo.uspDeleteProduct",
            new { Id = id },
            commandType: CommandType.StoredProcedure);

            return result > 0;
        }
    }

    public async Task<IEnumerable<Product>> SearchAsync(string searchTerm)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            return await connection.QueryAsync<Product>(
            "dbo.uspSearchProducts",
            new { SearchTerm = searchTerm },
            commandType: CommandType.StoredProcedure);
        }
    }
}
