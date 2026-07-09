using LibraryManagementSystem.Models.Entities;
using MediatR;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Commands
{
    public class DeleteRecordCommand:IRequest<BorrowRecord?>
    {
        public int Id { get; set; }

        public DeleteRecordCommand(int id)
        {
            Id = id;
        }
    }
}
