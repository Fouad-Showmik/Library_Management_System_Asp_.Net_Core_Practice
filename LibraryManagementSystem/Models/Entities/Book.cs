using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Models.Entities
{
    //1 book --> 1 Author and 1 book ---> 1 Category
    public class Book
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string ISBN { get; set; }
        public int AuthorId { get; set; }
        [JsonIgnore]
        public Author? Author { get; set; }
        public int CategoryId { get; set; }
        [JsonIgnore]
        public Category? Category {  get; set; }
        public required int TotalCopies { get; set; }
        public required int AvailableCopies { get; set; }
    }
}
