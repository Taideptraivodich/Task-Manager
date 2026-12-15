using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Controllers;

public class ProjectsController : Controller
{
  public AppDbContext _db;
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
  public async Task<IActionResult> Create(Project project)
  {
    if (!ModelState.IsValid)
    {
      return View(project);
    }

    _db.Projects.Add(project);
    await _db.SaveChangesAsync();
    return RedirectToAction("Index");
  }

  [HttpGet]
  public async Task<IActionResult> Edit(int id)
  {
    var projectDb = await _db.Projects.FindAsync(id);
    return View(projectDb);
  }

  [HttpPost]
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

    return RedirectToAction("Index");
  }

  [HttpPost]
  public async Task<IActionResult> Delete(int id)
  {
    var projectDb = await _db.Projects.FirstOrDefaultAsync(p => p.Id == id);
    if (projectDb == null)
    {
      return NotFound();
    }
    try
    {
      _db.Projects.Remove(projectDb);
      await _db.SaveChangesAsync();
    }
    catch (DbUpdateException ex)
    {
      TempData["Danger"] = $"Không thể xóa dự án {projectDb.Name} vì vẫn còn công việc tham chiếu đến dự án này!";
    }
    return RedirectToAction("Index");
  }
}
