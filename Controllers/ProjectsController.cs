using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Controllers;

public class ProjectsController : Controller
{
  private readonly AppDbContext _db;
  public ProjectsController(AppDbContext db)
  {
    _db = db;
  }
  public async Task<IActionResult> Index()
  {
    var project = await _db.Projects.ToListAsync();
    return View(project);
  }

  [HttpGet]
  public IActionResult Create()
  {
    return View();
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Create(Project project)
  {
    if (!ModelState.IsValid)
    {
      return View(project);
    }

    _db.Projects.Add(project);
    await _db.SaveChangesAsync();
    TempData["Success"] = $"Đã thêm công việc {@project.Name}";
    return RedirectToAction("Index");
  }

  [HttpGet]
  public async Task<IActionResult> Edit(int id)
  {
    var projectDb = await _db.Projects.FindAsync(id);
    if (projectDb == null)
    {
      return NotFound();
    }
    return View(projectDb);
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Edit(Project project, int id)
  {
    var projectDb = await _db.Projects.FirstOrDefaultAsync(p => p.Id == id);
    if (projectDb == null)
    {
      return NotFound();
    }
    if (!ModelState.IsValid)
    {
      return View(project);
    }
    projectDb.Name = project.Name;
    projectDb.Description = project.Description;

    await _db.SaveChangesAsync();

    TempData["Success"] = $"Đã sửa công việc {project.Name}";
    return RedirectToAction("Index");
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Delete(int id)
  {
    var projectDb = await _db.Projects
      .FirstOrDefaultAsync(p => p.Id == id);
    if (projectDb == null)
    {
      return NotFound();
    }
    try
    {
      _db.Projects.Remove(projectDb);
      await _db.SaveChangesAsync();
      TempData["Danger"] = $"Đã xóa công việc {@projectDb.Name}";
    }
    catch (DbUpdateException ex)
    {
      var tasks = await _db.Tasks
        .Where(t => t.ProjectId == projectDb.Id)
        .ToListAsync();
      if (ex != null && ex.InnerException.ToString().Contains("The DELETE statement conflicted with the REFERENCE constraint"))
      {

        TempData["Danger"] = $"Không thể xóa, vì còn {tasks.Count} công việc đang được tham chiếu đến dự án này";
      }
    }
    return RedirectToAction("Index");
  }
}
