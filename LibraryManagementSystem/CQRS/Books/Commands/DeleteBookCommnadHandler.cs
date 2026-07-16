using LibraryManagementSystem.Models.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Search.Interfaces;
using MediatR;

namespace LibraryManagementSystem.CQRS.Books.Commands
{
    public class DeleteBookCommnadHandler:IRequestHandler<DeleteBookCommnad, Book?>
    {
        private readonly IBookRepository _repository;
        private readonly ISearchService _searchService;

        public DeleteBookCommnadHandler(IBookRepository bookRepository, ISearchService searchService)
        {
            _repository = bookRepository;
            _searchService = searchService;
        }

        public async Task<Book?> Handle(
            DeleteBookCommnad request,
            CancellationToken cancellationToken
            )
        {
            var deleted = await _repository.DeleteBook(request.Id);
            if (deleted is null) return null;

            //delete from elasticSearch
            await _searchService.DeleteBookAsync(request.Id);

            return deleted;
        }
    }
}
