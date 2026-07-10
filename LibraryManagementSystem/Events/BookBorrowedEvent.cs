namespace LibraryManagementSystem.Events
{
    public class BookBorrowedEvent
    {
        public int BorrowRecordId { get; set; }
        public int BookId {  get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public int MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string MemberEmail {  get; set; } = string.Empty;
        public string MemberType { get; set; } = string.Empty;
        public DateTime BorrowDate { get; set; }
    }
}
