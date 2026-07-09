using LibraryManagementSystem.Models.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using MediatR;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Commands
{
    public class DeleteRecordCommandHandler:IRequestHandler<DeleteRecordCommand,BorrowRecord?>
    {
        private readonly IBorrowRecordRepository _repository;

        public DeleteRecordCommandHandler(IBorrowRecordRepository borrowRecordRepository)
        {
            _repository = borrowRecordRepository;
        }

        public async Task<BorrowRecord?> Handle(DeleteRecordCommand request, CancellationToken cancellationToken)
        {
            return await _repository.DeleteAsync(request.Id);
        }
    }
}
