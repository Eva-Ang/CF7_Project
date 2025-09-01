using Geek.Inventory.Data.Models;

namespace Geek.Inventory.Data.Repositories;

public interface IPersonRepository
{
    public Task<IEnumerable<PersonModel>> GetAll();

    public Task<PersonModel?> GetPersonByName(string firstName, string lastName);

    public Task<int> InsertAsync(string firstName, string lastName);
}