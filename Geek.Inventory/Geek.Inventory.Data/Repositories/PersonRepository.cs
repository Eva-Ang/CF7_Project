using Dapper;
using Geek.Inventory.Data.Models;
using Microsoft.Data.Sqlite;

namespace Geek.Inventory.Data.Repositories;

public class PersonRepository : IPersonRepository
{
    private readonly string _connectionString;

    public PersonRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<IEnumerable<PersonModel>> GetAll()
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           SELECT
                            ID_Person as Id,
                            FirstName,
                            LastName
                           FROM Person;
                           """;
        return await connection.QueryAsync<PersonModel>(sql);
    }
    
    public async Task<PersonModel?> GetPersonByName(string firstName, string lastName)
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();

        const string sql = """
                           SELECT 
                               ID_Person AS Id, 
                               FirstName, 
                               LastName 
                           FROM Person 
                           WHERE FirstName = @firstName AND LastName = @lastName;
                           """;

        var result = await connection.QueryAsync<PersonModel>(sql, new { firstName, lastName });
        return result.FirstOrDefault();
    }

    public async Task<int> InsertAsync(string firstName, string lastName)
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        const string sql = """
                           INSERT INTO Person (FirstName, LastName) 
                           VALUES (@firstName, @lastName); 
                           """;
        return await connection.ExecuteAsync(sql, new { firstName, lastName });
    }
    
    private SqliteConnection GetConnection()
    {
        var conn = new SqliteConnection(_connectionString);
        return conn;
    }
}