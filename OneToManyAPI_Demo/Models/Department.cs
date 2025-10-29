using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OneToManyAPI_Demo.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        public string DepartmentName { get; set; }

        // Navigation property
        public ICollection<Employee> Employees { get; set; }
    }
}
