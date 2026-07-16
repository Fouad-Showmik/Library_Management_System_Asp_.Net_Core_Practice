using Elastic.Clients.Elasticsearch;
using LibraryManagementSystem.Search.Interfaces;
using LibraryManagementSystem.Search.Services;

namespace LibraryManagementSystem.Extensions
{
    public static class ElasticSearchExtensions
    {
        public static IServiceCollection AddElasticSearch(this IServiceCollection services, IConfiguration configuration) {
            var url = configuration["Elasticsearch:Url"]!;
            var settings = new ElasticsearchClientSettings(new Uri(url)).DefaultIndex(configuration["Elasticsearch:IndexName"]!);
            var client = new ElasticsearchClient(settings);
            services.AddSingleton(client);
            services.AddScoped<ISearchService, SearchService>();
            services.AddScoped<ElasticSearchSyncService>();
            return services;
         }
    }
}
