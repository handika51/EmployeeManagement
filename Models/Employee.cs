using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20, MinimumLength = 16)]
        [RegularExpression("^[0-9]*$", ErrorMessage = "NIK must be numeric.")]
        public string NIK { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "The Department field is required.")]
        [ForeignKey("Department")]
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        [Required]
        [StringLength(50)]
        public string Position { get; set; }

        [Required(ErrorMessage = "Please select at least one allowance.")]
        public string? Allowances { get; set; }

    }
}
