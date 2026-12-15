using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Controllers;

public class TasksController : Controller
{
  private readonly AppDbContext _db;
  public TasksController(AppDbContext db)
  {
    _db = db;
  }
  public async Task<IActionResult> Index()
  {
    var tasks = await _db.Tasks
      .Include(t => t.Project)
      .OrderBy(t => t.DueDate)
      .ToListAsync();
    return View(tasks);
  }
  [HttpGet]
  public IActionResult Create()
  {
    ViewBag.Projects = new SelectList(_db.Projects, "Id", "Name");
    return View();
  }
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Create(TaskItem task)
  {
    if (!ModelState.IsValid)
    {
      ViewBag.Projects = new SelectList(_db.Projects, "Id", "Name", task.ProjectId);
      return View(task);
    }

    _db.Tasks.Add(task);
    await _db.SaveChangesAsync();
    TempData["Success"] = $"Đã thêm công việc {@task.Title}";
    return RedirectToAction("Index");
  }

  [HttpGet]
  public async Task<IActionResult> Edit(int id)
  {
    var taskDb = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id);

    if (taskDb == null)
    {
      return NotFound();
    }

    ViewBag.Projects = new SelectList(_db.Projects, "Id", "Name", taskDb.ProjectId);
    return View(taskDb);
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Edit(int id, TaskItem task)
  {
    var taskDb = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
    if (taskDb == null)
    {
      return NotFound();
    }
    if (!ModelState.IsValid)
    {
      ViewBag.Projects = new SelectList(_db.Projects, "Id", "Name", task.ProjectId);
      return View(task);
    }

    taskDb.Title = task.Title;
    taskDb.Status = task.Status;
    taskDb.DueDate = task.DueDate;
    taskDb.ProjectId = task.ProjectId;

    await _db.SaveChangesAsync();
    TempData["Success"] = $"Đã sửa công việc {task.Title}";
    return RedirectToAction("Index");
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Delete(int id)
  {
    var taskDb = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
    if (taskDb == null)
    {
      return NotFound();
    }
    _db.Tasks.Remove(taskDb);
    await _db.SaveChangesAsync();
    TempData["Danger"] = $"Đã xóa công việc {taskDb.Title}";
    return RedirectToAction("Index");
  }
}
