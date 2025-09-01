using Geek.Inventory.Data.Models;

namespace Geek.Inventory.Data.Repositories;

public interface IPublisherRepository
{
    public Task<IEnumerable<PublisherModel>> GetAll();

    public Task<PublisherModel?> GetPublisherByCompanyName(string companyName);

    public Task<int> InsertAsync(string companyName);
}