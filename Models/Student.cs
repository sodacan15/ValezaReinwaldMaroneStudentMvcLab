using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Student name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Program or major is required.")]
    [StringLength(50)]
    public string Course { get; set; } = string.Empty;

    [Range(15, 100, ErrorMessage = "Age must be between 15 and 100.")]
    public int Age { get; set; }

    // Many-to-Many with Course via Enrollment join entity
    public List<Enrollment> Enrollments { get; set; } = new();
}
