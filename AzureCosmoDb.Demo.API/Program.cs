
using AzureCosmoDb.Demo.API.Repository.Implementation;
using AzureCosmoDb.Demo.API.Repository.Interfaces;
using Microsoft.Azure.Cosmos;

namespace AzureCosmoDb.Demo.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            var config = builder.Configuration;
            // Register CosmosClient as a Singleton
            builder.Services.AddSingleton<CosmosClient>(sp =>
            {
                return new CosmosClient(
                    config["CosmosDb:Endpoint"],
                    config["CosmosDb:Key"],
                    new CosmosClientOptions
                    {
                        ConnectionMode = ConnectionMode.Gateway, // good for Azure VM / low traffic
                        SerializerOptions = new CosmosSerializationOptions
                        {
                            PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
                        }
                    });
            });
            builder.Services.AddScoped<IVenueRepository, VenueRepository>();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
