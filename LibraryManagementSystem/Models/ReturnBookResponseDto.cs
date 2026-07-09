namespace LibraryManagementSystem.Models
{
    public class ReturnBookResponseDto
    {
        public int BorrowRecordId { get; set; }
        public  string BookTitle { get; set; } = string.Empty;
        public string MemberName { get; set; } = string.Empty;
        public string MemberType { get; set; } = string.Empty;
        public int DaysLate { get; set; }
        public decimal LateFee { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
