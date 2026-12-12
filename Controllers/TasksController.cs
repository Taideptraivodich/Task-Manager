using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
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
    var task = await _db.Tasks.OrderBy(t => t.DueDate).ToListAsync();
    return View(task);
  }
  public IActionResult Create()
  {
    return View();
  }
  [HttpPost]
  public async Task<IActionResult> Create(TaskItem task)
  {
    if (!ModelState.IsValid)
    {
      return View(task);
    }

    _db.Add(task);
    await _db.SaveChangesAsync();
    return RedirectToAction("Index");
  }
}
