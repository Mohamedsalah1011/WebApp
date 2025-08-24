using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace WebApp.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        [ValidateNever]
        public Department? Department { get; set; }
        public int DepartmentId { get; set; }
    }
}
