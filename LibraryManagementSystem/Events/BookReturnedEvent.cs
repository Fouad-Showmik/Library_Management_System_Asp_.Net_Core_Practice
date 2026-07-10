namespace LibraryManagementSystem.Events
{
    public class BookReturnedEvent
    {
        public int BorrowRecordId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string MemberName { get; set; } = string.Empty;
        public string MemberEmail { get; set; } = string.Empty;
        public string MemberType {  get; set; } = string.Empty;
        public int DaysLate { get; set; }
        public decimal LateFee { get; set; }
        public bool IsLate { get; set; }
        public DateTime ReturnDate { get; set; }
    }
}
