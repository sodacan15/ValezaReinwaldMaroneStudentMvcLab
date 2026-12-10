using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

namespace StudentMvcLab.Controllers;

public class DepartmentsController : Controller
{
    private readonly SchoolDbContext _context;
    public DepartmentsController(SchoolDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        var departments = await _context.Departments
            .Include(d => d.Courses)
            .ToListAsync();
        return View(departments);
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Department department)
    {
        if (!ModelState.IsValid) return View(department);
        _context.Departments.Add(department);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        return department == null ? NotFound() : View(department);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Department department)
    {
        if (id != department.Id) return BadRequest();
        if (!ModelState.IsValid) return View(department);
        _context.Departments.Update(department);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == id);
        return department == null ? NotFound() : View(department);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var department = await _context.Departments
            .Include(d => d.Courses)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department == null) return NotFound();

        if (department.Courses.Any())
        {
            ModelState.AddModelError(string.Empty,
                "Cannot delete this department because it still has assigned courses.");
            return View("Delete", department);
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
