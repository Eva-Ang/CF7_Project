using Dapper;
using Geek.Inventory.Data.Models;
using Microsoft.Data.Sqlite;

namespace Geek.Inventory.Data.Repositories;

public class SeriesRepository : ISeriesRepository
{
    private readonly string _connectionString;

    public SeriesRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<SeriesModel?> GetSeriesBySeriesName(string seriesName)
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = "SELECT ID_Series AS Id, SeriesName FROM Series WHERE SeriesName = @seriesName";
        var result = await connection.QueryAsync<SeriesModel>(sql, new { seriesName });
        return result.SingleOrDefault();
    }

    public async Task<IEnumerable<SeriesModel>> GetAll()
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           SELECT
                            ID_Series as Id,
                            SeriesName
                           FROM Series;
                           """;
        return await connection.QueryAsync<SeriesModel>(sql);
    }

    public async Task<int> InsertAsync(string seriesName)
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           INSERT INTO Series (SeriesName) 
                           VALUES (@seriesName); 
                           """;
        return await connection.ExecuteAsync(sql, new { seriesName });
    }

    private SqliteConnection GetConnection()
    {
        var conn = new SqliteConnection(_connectionString);
        return conn;
    }
}