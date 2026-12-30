namespace HireFlow.Common.DTOs.JobOffer;

public class CreateJobOfferDto
{
    public int JobApplicationId { get; set; }
    public decimal OfferedSalary { get; set; }
    public DateTime JoiningDate { get; set; }
    public string? OfferTerms { get; set; }
}