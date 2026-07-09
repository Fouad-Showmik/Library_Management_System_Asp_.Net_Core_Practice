using LibraryManagementSystem.Models.Entities;
using MediatR;
using System.Text.Json.Serialization;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Commands
{
    public class UpdateRecordCommand:IRequest<BorrowRecord?>
    {
        [JsonIgnore]
        public int Id { get; set; }
        public int? MemberId { get; set; }
        public int? BookId { get; set; }
        public DateTime? BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool? IsReturned { get; set; }
    }
}
