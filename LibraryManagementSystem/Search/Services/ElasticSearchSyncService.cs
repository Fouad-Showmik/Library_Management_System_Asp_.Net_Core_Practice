using Elastic.Clients.Elasticsearch;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Search.Documents;
using LibraryManagementSystem.Search.Interfaces;

namespace LibraryManagementSystem.Search.Services
{
    public class ElasticSearchSyncService
    {
        private readonly IBookRepository _bookRepository;
        private readonly ISearchService _searchService;
        private readonly ElasticsearchClient _elasticsearchClient;
        private readonly ILogger<ElasticSearchSyncService> _logger;
        private readonly string _indexName;

        public ElasticSearchSyncService(IBookRepository bookRepository, ISearchService searchService, ElasticsearchClient elasticsearchClient, ILogger<ElasticSearchSyncService> logger, IConfiguration configuration)
        {
            _bookRepository = bookRepository;
            _searchService = searchService;
            _elasticsearchClient = elasticsearchClient;
            _logger = logger;
            _indexName = configuration["Elasticsearch:IndexName"]!;
        }

        public async Task SyncAllBooksAsync()
        {
            //create index if it does not exist
            var indexExists = await _elasticsearchClient.Indices.ExistsAsync(_indexName);

            if (!indexExists.Exists)
            {
                _logger.LogInformation("Creating Elasticsearch index: {IndexName}", _indexName);

                await _elasticsearchClient.Indices.CreateAsync(_indexName, c => c
                .Mappings(m => m
                     .Properties<BookSearchDocument>(p => p
                         .IntegerNumber(n => n.Id)
                         .Text(t => t.Title)
                         .Text(t => t.ISBN)
                         .Text(t => t.AuthorName)
                         .Text(t => t.CategoryName)
                         .IntegerNumber(n => n.TotalCopies)
                         .IntegerNumber(n => n.AvailableCopies)
                     )
                 )
             );
                _logger.LogInformation("Index {IndexName} has created", _indexName);
            }


            //check if index already has documents
            var countResponse = await _elasticsearchClient.CountAsync<BookSearchDocument>(c => c.Indices(_indexName));

            if (countResponse.IsValidResponse && countResponse.Count > 0)
            {
                _logger.LogInformation(
                    "Elasticsearch already has {Count} books indexed. Skipping sync.",
                    countResponse.Count
                    );
                return;
            }
            var books = await _bookRepository.GetAllBooks();
            _logger.LogInformation("Syncing {Count} books to Elasticsearch", books.Count);

            foreach (var book in books)
            {
                await _searchService.IndexBookAsync(new BookSearchDocument
                {
                    Id = book.Id,
                    Title = book.Title,
                    ISBN = book.ISBN,
                    AuthorName = book.Author?.Name ?? string.Empty,
                    CategoryName = book.Category?.Name ?? string.Empty,
                    TotalCopies = book.TotalCopies,
                    AvailableCopies = book.AvailableCopies,
                });
            }
            _logger.LogInformation("Elasticsearch sync completed.");
        }
    }
}
