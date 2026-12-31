using System.ComponentModel.DataAnnotations;

namespace HireFlow.Common.Validation
{
    public class PastDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return true; // Required handles missing values.
            }

            if (value is not DateTime date)
            {
                return false;
            }

            return date.Date < DateTime.Today;
        }
    }
}
