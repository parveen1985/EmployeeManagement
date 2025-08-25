using System;
using System.ComponentModel.DataAnnotations;

namespace EmployeeApp.Validations
{
    public class NotFutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value == null) return true; // [Required] will handle null case

            DateTime hireDate = (DateTime)value;
            return hireDate <= DateTime.Today;
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} cannot be a future date.";
        }
    }
}
