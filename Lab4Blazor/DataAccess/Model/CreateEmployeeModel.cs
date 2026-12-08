using System.ComponentModel.DataAnnotations;

namespace Lab4Blazor.DataAccess.Model
{
    public class CreateEmployeeModel
    {
        [Required(ErrorMessage = "Name is required")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Email is required")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Age is required")]
        public int Age { get; set; }
        [Required(ErrorMessage = "Department Id is required")]
        public int DepartmentId { get; set; }
    }
}
