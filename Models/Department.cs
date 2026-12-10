using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Department
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Department name is required.")]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    // One-to-Many: One Department has many Courses
    public List<Course> Courses { get; set; } = new();
}
