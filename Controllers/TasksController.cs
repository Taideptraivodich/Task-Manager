using Microsoft.AspNetCore.Mvc;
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
    var tasks = await _db.Tasks.OrderBy(t => t.DueDate).ToListAsync();
    return View(tasks);
  }
  [HttpGet]
  public IActionResult Create()
  {
    return View();
  }
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Create(TaskItem task)
  {
    if (!ModelState.IsValid)
    {
      return View(task);
    }

    _db.Tasks.Add(task);
    await _db.SaveChangesAsync();
    TempData["Success"] = $"Đã thêm công việc {@task.Title}";
    return RedirectToAction("Index");
  }
}
