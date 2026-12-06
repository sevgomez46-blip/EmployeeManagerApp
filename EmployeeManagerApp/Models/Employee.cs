using System.ComponentModel.DataAnnotations;

namespace EmployeeManagerApp.Models
{
    public class Employee
    {
        public int ID { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Department { get; set; } = string.Empty;

        [Range(1, 1000000)]
        public decimal Salary { get; set; }

        public decimal CalculateAnnualBonus()
        {
            if (Salary < 0)
            {
                throw new ArgumentException("Salary cannot be negative.");
            }

            // Bonus is 10% of the salary
            return Salary * 0.10m;
        }

    }
}