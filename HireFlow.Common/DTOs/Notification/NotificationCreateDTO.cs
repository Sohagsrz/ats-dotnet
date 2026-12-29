using System.ComponentModel.DataAnnotations;

namespace HireFlow.Common.DTOs
{
    public class NotificationCreateDTO
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Message { get; set; } = string.Empty;
    }
}
