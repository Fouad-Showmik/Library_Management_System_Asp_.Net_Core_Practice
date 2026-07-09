using LibraryManagementSystem.Models;
using MediatR;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Commands
{
    public class ReturnBookCommand:IRequest<ReturnBookResponseDto>
    {
        public int BorrowRecordId { get; set; }

        public ReturnBookCommand(int borrowRecordId)
        {
            BorrowRecordId = borrowRecordId;
        }
    }
}
