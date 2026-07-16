using LibraryManagementSystem.Models.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Search.Documents;
using LibraryManagementSystem.Search.Interfaces;
using MediatR;

namespace LibraryManagementSystem.CQRS.Books.Commands
{
    public class CreateBookCommandHandler:IRequestHandler<CreateBookCommand,Book>
    {
        private readonly IBookRepository _repository;
        private readonly ISearchService _searchService;

        public CreateBookCommandHandler(IBookRepository bookRepository, ISearchService searchService)
        {
            _repository = bookRepository;
            _searchService = searchService;
        }

        public async Task<Book> Handle(
            CreateBookCommand request,
            CancellationToken cancellationToken
            )
        {
            //save to sql server
            var book = new Book
            {
                Title = request.Title,
                ISBN = request.ISBN,
                AuthorId = request.AuthorId,
                CategoryId = request.CategoryId,
                AvailableCopies = request.AvailableCopies,
                TotalCopies = request.TotalCopies,
            };

            var created = await _repository.CreateBook(book);

            //get details for indexing
            var bookWithDetails = await _repository.GetBookById(created.Id);

            //index in elasticSearch

            await _searchService.IndexBookAsync(new BookSearchDocument
            {
                Id = created.Id,
                Title = created.Title,
                ISBN = created.ISBN,
                AuthorName = bookWithDetails?.Author?.Name ?? string.Empty,
                CategoryName = bookWithDetails?.Category?.Name ?? string.Empty,
                TotalCopies = created.TotalCopies,
                AvailableCopies = created.AvailableCopies
            });
            return created;
        }
    }
}
