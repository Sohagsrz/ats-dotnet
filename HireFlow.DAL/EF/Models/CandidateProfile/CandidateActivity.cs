using HireFlow.Common.Validation;
using System.ComponentModel.DataAnnotations;

namespace HireFlow.DAL.EF.Models
{
    public class CandidateActivity
    {
        [Key]
        public int Id { get; set; }

        public int CandidateProfileId { get; set; }

        [Display(Name = "Activity description")]
        [Required(ErrorMessage = "Describe the activity.")]
        [WordCount(1, 300, ErrorMessage = "Each activity description can contain up to 300 words.")]
        [StringLength(2500, ErrorMessage = "Activity description cannot exceed 2500 characters.")]
        public string Description { get; set; } = string.Empty;
    }
}
