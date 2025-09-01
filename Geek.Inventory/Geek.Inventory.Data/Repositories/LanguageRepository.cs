using Dapper;
using Geek.Inventory.Data.Models;
using Microsoft.Data.Sqlite;

namespace Geek.Inventory.Data.Repositories;

public class LanguageRepository : ILanguageRepository
{
    private readonly string _connectionString;

    public LanguageRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<LanguageModel>> GetAllAsync()
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           SELECT 
                               ID_Language AS Id, 
                               Language AS LanguageName 
                           FROM Language 
                           """;
        var result = await connection.QueryAsync<LanguageModel>(sql);
        return result;
    }
    
    public async Task<LanguageModel?> GetLanguageByName(string languageName)
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           SELECT 
                               ID_Language AS Id, 
                               Language AS LanguageName 
                           FROM Language WHERE Language = @languageName;
                           """;
        var result = await connection.QueryAsync<LanguageModel>(sql, new { languageName });
        return result.SingleOrDefault();
    }
    
    public async Task<int> InsertAsync(string languageName)
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           INSERT INTO Language (Language) 
                           VALUES (@languageName); 
                           """;
        return await connection.ExecuteAsync(sql, new { languageName });
    }
    
    private SqliteConnection GetConnection()
    {
        var conn = new SqliteConnection(_connectionString);
        return conn;
    }
}