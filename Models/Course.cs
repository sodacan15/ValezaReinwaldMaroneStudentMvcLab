using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models;

public class Course
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Course title is required.")]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    // Foreign Key + Navigation Property for One-to-Many with Department
    [Display(Name = "Department")]
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    // Many-to-Many with Student via Enrollment join entity
    public List<Enrollment> Enrollments { get; set; } = new();
}
