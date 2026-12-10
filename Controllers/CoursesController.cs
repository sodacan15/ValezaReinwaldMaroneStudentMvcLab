using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

namespace StudentMvcLab.Controllers;

public class CoursesController : Controller
{
    private readonly SchoolDbContext _context;
    public CoursesController(SchoolDbContext context) => _context = context;

    public async Task<IActionResult> Index(string? searchString, int? departmentId)
    {
        var query = _context.Courses
            .Include(c => c.Department)
            .Include(c => c.Enrollments)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(c => c.Title.Contains(searchString));
        }
        if (departmentId.HasValue)
        {
            query = query.Where(c => c.DepartmentId == departmentId.Value);
        }

        ViewBag.Departments = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", departmentId);
        ViewBag.CurrentSearch = searchString;

        return View(await query.ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.DepartmentId = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course course)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.DepartmentId = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", course.DepartmentId);
            return View(course);
        }
        _context.Courses.Add(course);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null) return NotFound();
        ViewBag.DepartmentId = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", course.DepartmentId);
        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Course course)
    {
        if (id != course.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            ViewBag.DepartmentId = new SelectList(await _context.Departments.ToListAsync(), "Id", "Name", course.DepartmentId);
            return View(course);
        }
        _context.Courses.Update(course);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var course = await _context.Courses.Include(c => c.Department).FirstOrDefaultAsync(c => c.Id == id);
        return course == null ? NotFound() : View(course);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course != null)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
