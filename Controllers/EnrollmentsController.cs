using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

namespace StudentMvcLab.Controllers;

public class EnrollmentsController : Controller
{
    private readonly SchoolDbContext _context;
    public EnrollmentsController(SchoolDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var enrollments = await _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
                .ThenInclude(c => c!.Department)
            .ToListAsync();
        return View(enrollments);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.StudentId = new SelectList(await _context.Students.ToListAsync(), "Id", "Name");
        ViewBag.CourseId = new SelectList(await _context.Courses.ToListAsync(), "Id", "Title");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Enrollment enrollment)
    {
        bool alreadyEnrolled = await _context.Enrollments
            .AnyAsync(e => e.StudentId == enrollment.StudentId && e.CourseId == enrollment.CourseId);

        if (alreadyEnrolled)
        {
            ModelState.AddModelError(string.Empty, "This student is already enrolled in the selected course.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.StudentId = new SelectList(await _context.Students.ToListAsync(), "Id", "Name", enrollment.StudentId);
            ViewBag.CourseId = new SelectList(await _context.Courses.ToListAsync(), "Id", "Title", enrollment.CourseId);
            return View(enrollment);
        }

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var enrollment = await _context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == id);
        return enrollment == null ? NotFound() : View(enrollment);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var enrollment = await _context.Enrollments.FindAsync(id);
        if (enrollment != null)
        {
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
