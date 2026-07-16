using LibraryManagementSystem.Search.Documents;

namespace LibraryManagementSystem.Search.Interfaces
{
    public interface ISearchService
    {
        //add to elasticSearch
        Task IndexBookAsync(BookSearchDocument book);
        //search books
        Task<List<BookSearchDocument>> SearchBookAsync(string searchTerm);
        //delete from index
        Task DeleteBookAsync(int id);
    }
}
