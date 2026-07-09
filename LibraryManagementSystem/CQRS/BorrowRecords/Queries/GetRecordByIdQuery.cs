using LibraryManagementSystem.Models.Entities;
using MediatR;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Queries
{
    public class GetRecordByIdQuery:IRequest<BorrowRecord?>
    {
        public int Id { get; set; }

        public GetRecordByIdQuery(int id)
        {
            Id = id;
        }
    }
}
