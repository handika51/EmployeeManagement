using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Models
{
    public class OverTime
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The NIK (Employee) field is required.")]
        [ForeignKey("Employee")]
        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        [Required]
        public DateTime TimeStart { get; set; }

        [Required]
        public DateTime TimeFinish { get; set; }

        public int ActualHours { get; set; }

        public int CalculatedHours { get; set; }
    }
}
