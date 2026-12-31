using System;

namespace HireFlow.DAL.EF.Models
{
    public class JobOffer
    {
        public int Id { get; set; }
        public int JobApplicationId { get; set; }
        public JobApplication? JobApplication { get; set; }
        public decimal OfferedSalary { get; set; }
        public DateTime JoiningDate { get; set; }
        public string? OfferTerms { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime? SentAt { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}
