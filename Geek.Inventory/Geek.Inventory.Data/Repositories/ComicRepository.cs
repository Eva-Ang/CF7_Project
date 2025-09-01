using Dapper;
using Geek.Inventory.Data.Models;
using Microsoft.Data.Sqlite;

namespace Geek.Inventory.Data.Repositories;

public class ComicRepository : IComicRepository
{
    private readonly string _connectionString;

    public ComicRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<ComicModel>> GetAllAsync()
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           SELECT 
                           	   ID_Comic AS Id,
                               SeriesNumber,
                               GreekTitle,
                               OriginalTitle,
                               Year,
                               Part AS PartNumber,
                               Comments,
                               CompanyName AS Publisher,
                               SeriesName AS Series,
                               CONCAT(FirstName, ' ', LastName) AS Author,
                               Language AS LanguageName
                           FROM Comics C
                           JOIN Person P ON C.ID_Person = P.ID_Person  
                           JOIN Publisher PU ON C.ID_Publisher  = PU.ID_Publisher 
                           JOIN Series S ON C.ID_Series = S.ID_Series 
                           JOIN Language L ON C.ID_Language = L.ID_Language;
                           """;
        var result = await connection.QueryAsync<ComicModel>(sql);
        return result;
    }

    public async Task<int> InsertAsync(
        int seriesNumber, 
        string greekTitle, 
        string originalTitle, 
        int year, 
        int part,
        string comments,
        int? seriesId,
        int? publisherId,
        int personId,
        int? languageId)
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           Insert Into Comics 
                               (GreekTitle, GreekTitle, OriginalTitle, Part,  Year , ID_Series , ID_Publisher , ID_Person, ID_Language , Comments)
                           Values 
                               (@seriesNumber, @greekTitle, @originalTitle, @part,  @year, @seriesId, @publisherId, @personId, @languageId, @comments);
                           """;
        var result = await connection.ExecuteAsync(sql, new
        {
            seriesNumber,
            greekTitle,
            originalTitle,
            year,
            part,
            comments,
            seriesId,
            publisherId,
            personId,
            languageId
        });
        return result;
    }
    
    public async Task<int> UpdateAsync(
        int id, 
        int seriesNumber, 
        string greekTitle, 
        string originalTitle,
        int year,
        int part,
        string comments, 
        int? seriesId,
        int? publisherId,
        int personId,
        int? languageId)
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           UPDATE Comics 
                           SET 
                               SeriesNumber = @seriesNumber
                               , GreekTitle = @greekTitle
                               , OriginalTitle = @originalTitle
                               , Year = @year
                               , Part = @part
                               , Comments = @comments
                               , ID_Series = @seriesId
                               , ID_Publisher = @publisherId
                               , ID_Person = @personId
                               , ID_Language = @languageId
                           WHERE ID_Comic = @id;
                           """;
        var result = await connection.ExecuteAsync(sql, new
        {
            id,
            seriesNumber,
            greekTitle,
            originalTitle,
            year,
            part,
            comments,
            seriesId,
            publisherId,
            personId,
            languageId
        });
        
        return result;
    }
    
    public async Task<int> DeleteAsync(int id)
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           Delete From Comics
                           WHERE ID_Comic = @id 
                           """;
        var result = await connection.ExecuteAsync(sql, new { id });
        return result;
    }
    
    private SqliteConnection GetConnection()
    {
        var conn = new SqliteConnection(_connectionString);
        return conn;
    }
}