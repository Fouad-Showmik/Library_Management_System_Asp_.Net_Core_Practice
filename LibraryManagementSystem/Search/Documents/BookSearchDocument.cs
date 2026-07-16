namespace LibraryManagementSystem.Search.Documents
{
    //This is what gets stored in the elastic search
    public class BookSearchDocument
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string AuthorName {  get; set; } = string.Empty;
        public string CategoryName {  get; set; } = string.Empty;
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
    }
}
