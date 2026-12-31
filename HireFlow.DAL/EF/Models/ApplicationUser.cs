using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace HireFlow.DAL.EF.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
