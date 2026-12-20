using System.ComponentModel.DataAnnotations;

namespace HireFlow.Common.Validation
{
    public class WordCountAttribute : ValidationAttribute
    {
        private readonly int minimum;
        private readonly int maximum;

        public WordCountAttribute(int minimum, int maximum)
        {
            this.minimum = minimum;
            this.maximum = maximum;
        }

        public override bool IsValid(object? value)
        {
            if (value == null)
            {
                return true; // Required handles missing values.
            }

            if (value is not string text)
            {
                return false;
            }

            int count = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
            return count >= minimum && count <= maximum;
        }
    }
}
