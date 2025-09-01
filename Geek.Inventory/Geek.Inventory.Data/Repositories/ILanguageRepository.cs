using Geek.Inventory.Data.Models;

namespace Geek.Inventory.Data.Repositories;

public interface ILanguageRepository
{
    public Task<IEnumerable<LanguageModel>> GetAllAsync();

    public Task<LanguageModel?> GetLanguageByName(string languageName);

    public Task<int> InsertAsync(string languageName);
}