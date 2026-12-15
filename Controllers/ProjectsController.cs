using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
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

    TempData["Success"] = $"Đã sửa dự án {project.Name}";
    return RedirectToAction("Index");
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Delete(int id)
  {
    var projectDb = await _db.Projects
      .FirstOrDefaultAsync(p => p.Id == id);

    var tasks = await _db.Tasks
        .Where(t => t.ProjectId == projectDb.Id)
        .CountAsync();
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
      var InnerEx = ex.InnerException;
      if (InnerEx is SqlException SqlEx && SqlEx.Number == 547)
      {
        TempData["Danger"] = $"Không thể xóa, do vẫn còn {tasks} công việc đang tham chiếu đến dự án này";
      }
      else
      {
        TempData["Danger"] = $"Lỗi chưa xác định, vui lòng liên hệ kỹ thuật viên hỗ trợ, Chi tiết lỗi: {InnerEx}";
      }
    }
    return RedirectToAction("Index");
  }
}
