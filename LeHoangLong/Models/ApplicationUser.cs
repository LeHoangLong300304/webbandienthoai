using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace LeHoangLong.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string Fullname {  get; set; }
        public string? Address { get; set; }
        public string? Age { get; set; }
    }
}