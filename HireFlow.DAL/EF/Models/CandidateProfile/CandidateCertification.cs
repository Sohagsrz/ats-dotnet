using System.ComponentModel.DataAnnotations;

namespace HireFlow.DAL.EF.Models
{
    public class CandidateCertification
    {
        [Key]
        public int Id { get; set; }

        public int CandidateProfileId { get; set; }

        [Display(Name = "Certification name")]
        [Required(ErrorMessage = "Enter the certification name.")]
        [StringLength(150, ErrorMessage = "Certification name cannot exceed 150 characters.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Certification provider")]
        [Required(ErrorMessage = "Enter the certification provider.")]
        [StringLength(150, ErrorMessage = "Certification provider cannot exceed 150 characters.")]
        public string Provider { get; set; } = string.Empty;

        [Display(Name = "Verification link")]
        [Url(ErrorMessage = "Enter a valid verification URL.")]
        [StringLength(250, ErrorMessage = "Verification link cannot exceed 250 characters.")]
        public string? VerificationLink { get; set; }
    }
}
