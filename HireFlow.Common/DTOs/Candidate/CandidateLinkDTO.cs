using System.ComponentModel.DataAnnotations;

namespace HireFlow.Common.DTOs
{
    public class CandidateLinkDTO
    {
        public int Id { get; set; }

        [Display(Name = "Link name")]
        [Required(ErrorMessage = "Enter the link name.")]
        [StringLength(50, ErrorMessage = "Link name cannot exceed 50 characters.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "URL")]
        [Required(ErrorMessage = "Enter the link URL.")]
        [Url(ErrorMessage = "Enter a valid URL.")]
        [StringLength(250, ErrorMessage = "URL cannot exceed 250 characters.")]
        public string Url { get; set; } = string.Empty;
    }
}
