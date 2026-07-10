namespace LibraryManagementSystem.Events
{
    public class EmailSentEvent
    {
        public int BorrowRecordId { get; set; }
        public string MemberEmail { get; set; } = string.Empty;
        public string EmailType { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }
        public DateTime SentAt { get; set; }
    }
}
