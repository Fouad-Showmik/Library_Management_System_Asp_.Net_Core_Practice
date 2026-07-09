using LibraryManagementSystem.Models.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Commands
{
    public class UpdateRecordCommandHandler:IRequestHandler<UpdateRecordCommand,BorrowRecord?>
    {
        private readonly IBorrowRecordRepository _repository;

        public UpdateRecordCommandHandler(IBorrowRecordRepository borrowRecordRepository)
        {
            _repository = borrowRecordRepository;
        }

        public async Task<BorrowRecord?> Handle(
            UpdateRecordCommand request,
            CancellationToken cancellationToken
            )
        {
            var existign = await _repository.GetByIdAsync( request.Id );
            if (existign is null) return null;

            existign.BookId = request.BookId ?? existign.BookId;
            existign.MemberId = request.MemberId ?? existign.MemberId;
            existign.BorrowDate = request.BorrowDate ?? existign.BorrowDate;
            existign.ReturnDate = request.ReturnDate ?? existign.ReturnDate;
            existign.IsReturned = request.IsReturned ?? existign.IsReturned;
            
            return await _repository.UpdateAsync(existign);
        }
    }
}
