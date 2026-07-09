using LibraryManagementSystem.Models.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using MediatR;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Queries
{
    public class GetAllRecordQueryHandler:IRequestHandler<GetAllRecordQuery, List<BorrowRecord>>
    {
        private readonly IBorrowRecordRepository _repository;

        public GetAllRecordQueryHandler(IBorrowRecordRepository borrowRecordRepository)
        {
            _repository = borrowRecordRepository;
        }

        public async Task<List<BorrowRecord>> Handle(
            GetAllRecordQuery request,
            CancellationToken cancellationToken
            )
        {
            return await _repository.GetAllAsync();
        }
    }
}
