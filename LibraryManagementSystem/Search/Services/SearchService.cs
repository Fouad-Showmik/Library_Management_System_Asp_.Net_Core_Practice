using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Nodes;
using Elastic.Clients.Elasticsearch.QueryDsl;
using Elastic.Esql.Extensions;
using LibraryManagementSystem.Search.Documents;
using LibraryManagementSystem.Search.Interfaces;
using System.Globalization;

namespace LibraryManagementSystem.Search.Services
{
    public class SearchService : ISearchService
    {
        private readonly ILogger<SearchService> _logger;
        private readonly ElasticsearchClient _elasticsearchClient;
        private readonly string _indexName;

        public SearchService(ILogger<SearchService> logger, ElasticsearchClient elasticsearchClient, IConfiguration configuration)
        {
            _logger = logger;
            _elasticsearchClient = elasticsearchClient;
            _indexName = configuration["Elasticsearch:IndexName"]!;
        }

        //add

        //public async Task IndexBookAsync(BookSearchDocument book)
        //{
        //    var response = await _elasticsearchClient.IndexAsync(
        //        book,
        //        idx => idx.Index(_indexName).Id(book.Id)
        //        );

        //    if (response.IsValidResponse)
        //    {
        //        _logger.LogInformation("Book indexed in ElasticSearch: {Title}", book.Title);
        //    }
        //    else
        //    {
        //        _logger.LogError("Failed to index book: {Title}", book.Title);
        //    }
        //}

        public async Task IndexBookAsync(BookSearchDocument book)
        {
            var response = await _elasticsearchClient.IndexAsync(
                book,
                i => i.Index(_indexName).Id(book.Id));

            if (response.IsValidResponse)
            {
                _logger.LogInformation(
                    "✅ Book indexed: {Title}", book.Title);
            }
            else
            {
                _logger.LogError(
                    "Failed to index book: {Title}. " +
                    "Error: {Error}. " +
                    "Debug: {Debug}",
                    book.Title,
                    response.ElasticsearchServerError?.Error?.Reason ?? "Unknown",
                    response.DebugInformation);
            }
        }

        //used only fuziness

        //public async Task<List<BookSearchDocument>> SearchBookAsync(string searchTerm)
        //{
        //    var response = await _elasticsearchClient.SearchAsync<BookSearchDocument>(s => s.Indices(_indexName).Query(q => q.MultiMatch(m => m.Fields(new[]
        //    {
        //        "title",
        //        "authorName",
        //        "categoryName",
        //        "isbn"
        //    }).Query(searchTerm).Fuzziness(new Fuzziness("AUTO"))
        //    )));
        //    if (response.IsValidResponse)
        //    {
        //        _logger.LogInformation(
        //        "Search for {Term} return {Count} results",
        //         searchTerm,
        //         response.Documents.Count
        //         );
        //        return response.Documents.ToList();
        //    }

        //    _logger.LogError(
        //        "Search failed for term: {Term}",
        //        searchTerm);

        //    return new List<BookSearchDocument>();
        //}


        //=================================================================================
        //bool queury
        public async Task<List<BookSearchDocument>> SearchBookAsync(string searchTerm)
        {
            var response = await _elasticsearchClient.SearchAsync<BookSearchDocument>(s => s
                .Indices(_indexName)
                .Explain(true)
                .Query(q => q
                    .Bool(b => b
                        .Should(

                            // Exact phrase match (highest boost)
                            sh => sh.MultiMatch(m => m
                                .Fields(Fields.FromStrings(new[]
                                {
                            "title",
                            "authorName",
                            "categoryName",
                            "isbn"
                                }))
                                .Query(searchTerm)
                                .Type(TextQueryType.PhrasePrefix)
                                .Boost(10.0f)  // high boost for phrase!
                            ),

                            // Priority 2 — Fuzzy match (lower boost)
                            sh => sh.MultiMatch(m => m
                                .Fields(Fields.FromStrings(new[]
                                {
                            "title",
                            "authorName",
                            "categoryName",
                            "isbn"
                                }))
                                .Query(searchTerm)
                                .Fuzziness(new Fuzziness("AUTO"))
                                .Boost(1.0f)  // low boost for fuzzy
                            )
                        )
                        .MinimumShouldMatch(1)
                    )
                )
                .MinScore(5.0)  // threshold — filters weak matches!
                .Size(10)
                .Sort(so => so
                    .Score(sc => sc.Order(SortOrder.Desc))
                )
            );
            foreach (var hit in response.Hits)
            {
                _logger.LogInformation(
                    "Book: {Title}, Score: {Score}",
                    hit.Source?.Title,
                    hit.Score);
            }

            if (response.IsValidResponse)
            {
                _logger.LogInformation(
                    "Search '{Term}' returned {Count} results.",
                    searchTerm,
                    response.Documents.Count);

                return response.Documents.ToList();
            }

            _logger.LogError("Search failed for: {Term}", searchTerm);
            return new List<BookSearchDocument>();
        }


        //remove form the elasticSearch
        public async Task DeleteBookAsync(int id)
        {
            var response = await _elasticsearchClient.DeleteAsync(_indexName, id.ToString());
            if (response.IsValidResponse)
            {
                _logger.LogInformation("Book deleted successfully: {Id}", id);
            }
        }

    }
}


// http://localhost:9200/books/_search?pretty (See all data index)