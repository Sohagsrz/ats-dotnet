using System.ComponentModel.DataAnnotations;

namespace HireFlow.Common.DTOs
{
    public class OfferResponseDTO
    {
        [Required]
        public bool Accept { get; set; }
    }
}
