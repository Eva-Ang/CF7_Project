using Dapper;
using Geek.Inventory.Data.Models;
using Microsoft.Data.Sqlite;

namespace Geek.Inventory.Data.Repositories;

public class PublisherRepository : IPublisherRepository
{
    private readonly string _connectionString;

    public PublisherRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<PublisherModel>> GetAll()
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           SELECT
                            ID_Publisher as Id,
                            CompanyName
                           FROM Publisher;
                           """;
        return await connection.QueryAsync<PublisherModel>(sql);
    }

    public async Task<PublisherModel?> GetPublisherByCompanyName(string companyName)
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           SELECT 
                               ID_Publisher AS Id, 
                               CompanyName
                           FROM Publisher 
                           WHERE CompanyName = @companyName;
                           """;
        var result = await connection.QueryAsync<PublisherModel>(sql, new { companyName });
        return result.FirstOrDefault();
    }

    public async Task<int> InsertAsync(string companyName)
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           INSERT INTO Publisher (CompanyName) 
                           VALUES (@companyName); 
                           """;
        return await connection.ExecuteAsync(sql, new { companyName });
    }

    private SqliteConnection GetConnection()
    {
        var conn = new SqliteConnection(_connectionString);
        return conn;
    }
}