namespace LibraryManagementSystem.Models
{
    public class RegisterDto
    {
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string PassWord { get; set; }
        public required string Role { get; set; } // Authorize (Admin/Member)
    }
}
