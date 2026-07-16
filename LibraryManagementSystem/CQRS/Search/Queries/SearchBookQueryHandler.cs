using LibraryManagementSystem.Search.Documents;
using LibraryManagementSystem.Search.Interfaces;
using MediatR;

namespace LibraryManagementSystem.CQRS.Search.Queries
{
    public class SearchBookQueryHandler:IRequestHandler<SearchBooksQuery, List<BookSearchDocument>>
    {
        private readonly ISearchService _searchService;

        public SearchBookQueryHandler(ISearchService searchService)
        {
            _searchService = searchService;
        }

        public async Task<List<BookSearchDocument>> Handle(
            SearchBooksQuery request, CancellationToken cancellationToken) {
            return await _searchService.SearchBookAsync(request.SearchTerm);
        }
    }
}
