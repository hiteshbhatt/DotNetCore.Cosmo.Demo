using AzureCosmoDb.Demo.API.Models;
using AzureCosmoDb.Demo.API.Repository.Interfaces;
using Microsoft.Azure.Cosmos;
using System.Numerics;

namespace AzureCosmoDb.Demo.API.Repository.Implementation
{
    /*
     SELECT * FROM products p WHERE p.category = @category
C#
string query = "SELECT * FROM products p WHERE p.category = @category"

var query = new QueryDefinition(query)
  .WithParameter("@category", "gear-surf-surfboards");

using FeedIterator<Product> feed = container.GetItemQueryIterator<Product>(
    queryDefinition: query


    https://www.youtube.com/watch?v=a_1k3CqJBFo
);
     */
    public class VenueRepository : IVenueRepository
    {
        CosmosClient _client;
        Container _container;
        // IConfiguration _configuration;
        public VenueRepository(CosmosClient client, IConfiguration configuration)
        {
            _client = client;
            _container = _client.GetContainer(configuration["CosmosDb:DatabaseName"], "venue");

        }
        public async Task<Venue> AddAsync(Venue venue)
        {
            ItemResponse<Venue> response = await _container.CreateItemAsync<Venue>(venue);
            return response.Resource;
        }

        public async Task<IEnumerable<Venue>> GetAllAsync()
        {
            FeedIterator<Venue> query = _container.GetItemQueryIterator<Venue>("SELECT * FROM v");
            List<Venue> results = new();

            while (query.HasMoreResults)
            {
                var response = await query.ReadNextAsync();
                results.AddRange(response);
            }

            return results;
        }

        public async Task<IEnumerable<Venue>> GetAllByLocalityAsync(string locality)
        {
            string query = @"SELECT * FROM v where v.locality like @locality";
            QueryDefinition queryDefinition = new QueryDefinition(query).WithParameter("@locality", locality);
            FeedIterator<Venue> queryFeed = _container.GetItemQueryIterator<Venue>(queryDefinition);
            List <Venue> results = new();

            while (queryFeed.HasMoreResults)
            {
                var response = await queryFeed.ReadNextAsync();
                results.AddRange(response);
            }

            return results;
        }


        public async Task<Venue> GetByIdAsync(string id, string partitionKey)
        {
            try
            {
                ItemResponse<Venue> response = await _container.ReadItemAsync<Venue>(id, new PartitionKey(partitionKey));
                return response.Resource;
            }
            catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public async Task<Venue> UpdateAsync(Venue venue)
        {
            ItemResponse<Venue> response = await _container.ReplaceItemAsync<Venue>(venue,venue.Id, new PartitionKey(venue.City));


            return response.Resource;

        }
        public async Task<Venue> UpsertAsync(Venue venue)
        {
            ItemResponse<Venue> response = await _container.UpsertItemAsync<Venue>(venue, new PartitionKey(venue.City));


            return response.Resource;

        }

        public async Task DeleteAsync(string id, string partitionKey)
        {
            await _container.DeleteItemAsync<Venue>(id, new PartitionKey(partitionKey));
        }

        public async Task BulkInsert(IEnumerable<Venue> venues)
        {
            List<Task> tasks = new();
            foreach (var venue in venues)
            {
                tasks.Add(_container.UpsertItemAsync<Venue>(venue, new PartitionKey(venue.City)).ContinueWith(itemResponse =>
                {
                    if (!itemResponse.IsCompletedSuccessfully)
                    {
                        AggregateException innerExceptions = itemResponse.Exception.Flatten();
                        if (innerExceptions.InnerExceptions.FirstOrDefault(innerEx => innerEx is CosmosException) is CosmosException cosmosException)
                        {
                            Console.WriteLine($"Received {cosmosException.StatusCode} ({cosmosException.Message}).");
                        }
                        else
                        {
                            Console.WriteLine($"Exception {innerExceptions.InnerExceptions.FirstOrDefault()}.");
                        }
                    }
                }));
            }
            await Task.WhenAll(tasks);
        }
    }
}
