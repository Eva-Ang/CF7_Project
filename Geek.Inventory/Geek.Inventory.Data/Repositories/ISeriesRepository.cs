using Geek.Inventory.Data.Models;

namespace Geek.Inventory.Data.Repositories;

public interface ISeriesRepository
{
    public Task<IEnumerable<SeriesModel>> GetAll();

    public Task<SeriesModel?> GetSeriesBySeriesName(string seriesName);

    public Task<int> InsertAsync(string seriesName);
}