using Microsoft.AspNetCore.Identity;

namespace LibraryManagementSystem.Models.Entities
{
    public class ApplicationUser : IdentityUser 
    {
        public string FullName { get; set; } = string.Empty;
        public int? MemberId { get; set; } 
        public Member? Member { get; set; }
    }
}
