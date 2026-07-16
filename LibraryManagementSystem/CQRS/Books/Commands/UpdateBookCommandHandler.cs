using LibraryManagementSystem.Models.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Search.Documents;
using LibraryManagementSystem.Search.Interfaces;
using MediatR;

namespace LibraryManagementSystem.CQRS.Books.Commands
{
    public class UpdateBookCommandHandler:IRequestHandler<UpdateBookCommand,Book?>
    {
        private readonly IBookRepository _repository;
        private readonly ISearchService _searchService;

        public UpdateBookCommandHandler(IBookRepository bookRepository, ISearchService searchService)
        {
            _repository = bookRepository;
            _searchService = searchService;
        }

        public async Task<Book?> Handle(
            UpdateBookCommand request,
            CancellationToken cancellationToken
            )
        {
            var existing = await _repository.GetBookById(request.Id);
            if (existing is null) return null;

            existing.Title = request.Title ?? existing.Title;
            existing.ISBN = request.ISBN ?? existing.ISBN;
            existing.AuthorId = request.AuthorId ?? existing.AuthorId;
            existing.CategoryId = request.CategoryId ?? existing.CategoryId;
            existing.AvailableCopies = request.AvailableCopies ?? existing.AvailableCopies;
            existing.TotalCopies = request.TotalCopies ?? existing.TotalCopies;

            //save to sql server
            var updated = await _repository.UpdateBook(request.Id, existing);

            var bookWithDetails = await _repository.GetBookById(request.Id);
            //re-index in elasticSearch

            await _searchService.IndexBookAsync(new BookSearchDocument
            {
                Id = existing.Id,
                Title = existing.Title,
                ISBN = existing.ISBN,
                AuthorName = bookWithDetails?.Author?.Name ?? string.Empty,
                CategoryName = bookWithDetails?.Category?.Name ?? string.Empty,
                TotalCopies = existing.TotalCopies,
                AvailableCopies = existing.AvailableCopies
            });
            return updated;
        }
    }
}
