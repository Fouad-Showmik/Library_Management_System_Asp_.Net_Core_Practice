using LibraryManagementSystem.Models.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using MediatR;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Queries
{
    public class GetRecordByIdQueryHandler:IRequestHandler<GetRecordByIdQuery, BorrowRecord?>
    {
        private readonly IBorrowRecordRepository _repository;

        public GetRecordByIdQueryHandler(IBorrowRecordRepository borrowRecordRepository)
        {
            _repository = borrowRecordRepository;
        }

        public async Task<BorrowRecord?> Handle(
            GetRecordByIdQuery request,
            CancellationToken cancellationToken
            )
        {
            return await _repository.GetByIdAsync(request.Id);
        }
    }
}
