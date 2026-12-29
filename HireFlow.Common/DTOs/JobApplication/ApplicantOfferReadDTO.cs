using System;

namespace HireFlow.Common.DTOs
{
    public class ApplicantOfferReadDTO
    {
        public int Id { get; set; }
        public int JobApplicationId { get; set; }
        public decimal OfferedSalary { get; set; }
        public DateTime JoiningDate { get; set; }
        public string OfferTerms { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime SentAt { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}
