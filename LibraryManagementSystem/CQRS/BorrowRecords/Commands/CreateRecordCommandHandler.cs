using LibraryManagementSystem.Models.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using MediatR;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Commands
{
    public class CreateRecordCommandHandler:IRequestHandler<CreateRecordCommand, BorrowRecord>
    {
        private readonly IBorrowRecordRepository _repository;

        public CreateRecordCommandHandler(IBorrowRecordRepository borrowRecordRepository)
        {
            _repository = borrowRecordRepository;
        }

        public async Task<BorrowRecord> Handle(
            CreateRecordCommand request,
            CancellationToken cancellationToken
            )
        {
            var record = new BorrowRecord
            {
                BookId = request.BookId,
                MemberId = request.MemberId,
                BorrowDate = request.BorrowDate,
                ReturnDate = request.ReturnDate,
                IsReturned = request.IsReturned,
            };
            return await _repository.CreateAsync(record);
        }
    }
}
