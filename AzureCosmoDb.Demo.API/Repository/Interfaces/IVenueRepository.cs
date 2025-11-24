using AzureCosmoDb.Demo.API.Models;

namespace AzureCosmoDb.Demo.API.Repository.Interfaces
{
    public interface IVenueRepository
    {
        Task<IEnumerable<Venue>> GetAllByLocalityAsync(string locality);
        Task<IEnumerable<Venue>> GetAllAsync();
        Task<Venue> GetByIdAsync(string id, string partitionKey);
        Task<Venue>  AddAsync(Venue venue);
        Task<Venue> UpdateAsync(Venue venue);
        Task DeleteAsync(string id, string partitionKey);
        Task BulkInsert(IEnumerable<Venue> venues);
    }
}
