using LibraryManagementSystem.Models.Entities;
using MediatR;
using System.Text.Json.Serialization;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Commands
{
    public class CreateRecordCommand:IRequest<BorrowRecord>
    {
        public int MemberId { get; set; }
        public int BookId { get; set; }
        public required DateTime BorrowDate { get; set; }
        //public DateTime? ReturnDate { get; set; }
        [JsonIgnore]
        public bool IsReturned { get; set; }
    }
}
