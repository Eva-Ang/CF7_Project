using Geek.Inventory.Data.Models;

namespace Geek.Inventory.Data.Repositories;

public interface IComicRepository
{
    public Task<IEnumerable<ComicModel>> GetAllAsync();

    public Task<int> InsertAsync(int seriesNumber, string greekTitle, string originalTitle, int year, int part,
        string comments, int? seriesId, int? publisherId, int personId, int? languageId);

    public Task<int> UpdateAsync(int id, int seriesNumber, string greekTitle, string originalTitle, int year, int part,
        string comments, int? seriesId, int? publisherId, int personId, int? languageId);

    public Task<int> DeleteAsync(int id);
}