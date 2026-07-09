using LibraryManagementSystem.Models.Entities;
using MediatR;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Queries
{
    public class GetAllRecordQuery:IRequest<List<BorrowRecord>>
    {
    }
}
