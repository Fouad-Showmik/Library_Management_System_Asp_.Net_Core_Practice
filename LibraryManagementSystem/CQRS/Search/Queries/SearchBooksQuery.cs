using LibraryManagementSystem.Search.Documents;
using MediatR;

namespace LibraryManagementSystem.CQRS.Search.Queries
{
    public class SearchBooksQuery:IRequest<List<BookSearchDocument>>
    {
        public string SearchTerm { get; set; } = string.Empty;
        public SearchBooksQuery(string searchTerm)
        {
            SearchTerm = searchTerm;
        }
    }
}
