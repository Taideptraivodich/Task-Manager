using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;
using Serilog;

namespace TaskManager.Controllers;

public class ProjectsController : Controller
{
  private readonly AppDbContext _db;
  public ProjectsController(AppDbContext db)
  {
    _db = db;
  }
  public async Task<IActionResult> Index(int page = 1)
  {
    var projects = _db.Projects.AsQueryable();
    var result = await PagedResult<Project>.CreateAsync(projects, page, 5);
    return View(result);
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
    TempData["Success"] = $"Đã thêm dự án {@project.Name}";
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
  public async Task<IActionResult> Edit(Project project, [FromRoute] int id)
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

    TempData["Success"] = $"Đã sửa dự án {project.Name}";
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
      TempData["Danger"] = $"Đã xóa dự án {@projectDb.Name}";
    }
    catch (DbUpdateException ex)
    {
      var innerEx = ex.InnerException;
      if (innerEx is SqlException sqlEx && sqlEx.Number == 547)
      {
        var tasks = await _db.Tasks
            .Where(t => t.ProjectId == projectDb.Id)
            .CountAsync();
        TempData["Danger"] = $"Không thể xóa, do vẫn còn {tasks} công việc đang tham chiếu đến dự án này";
      }
      else
      {
        Log.Error(ex, "Lỗi khi xóa dự án {ProjectId}", id);
        TempData["Danger"] = $"Lỗi chưa xác định, vui lòng thử lại sau";
      }
    }
    return RedirectToAction("Index");
  }
}
