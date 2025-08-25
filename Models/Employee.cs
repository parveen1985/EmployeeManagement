using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EmployeeApp.Validations;

namespace EmployeeApp.Models
{
    public enum Department
    {
        IT,
        HR,
        Finance,
        Marketing
    }

    public class Employee
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public Department Department { get; set; }

        [Required, DataType(DataType.Date)]
        [NotFutureDate(ErrorMessage = "Hire Date cannot be in the future.")]
        public DateTime HireDate { get; set; } = DateTime.Today;//By default today date

        [Range(1, double.MaxValue, ErrorMessage = "Salary must be positive.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        // Custom validation
        public static ValidationResult ValidateHireDate(DateTime hireDate, ValidationContext context)
        {
            return hireDate > DateTime.Now
                ? new ValidationResult("Hire date cannot be in the future.")
                : ValidationResult.Success;
        }
    }
}
