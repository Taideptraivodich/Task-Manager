using Microsoft.EntityFrameworkCore;
using TaskManager.Models;

namespace TaskManager.Data;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
  public DbSet<TaskItem> Tasks => Set<TaskItem>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<TaskItem>().HasData(
new TaskItem { Id = 1, Title = "Học Razor", Status = WorkStatus.Done, DueDate = new DateTime(2026, 12, 10) },
new TaskItem { Id = 2, Title = "Làm trang Công việc", Status = WorkStatus.Doing, DueDate = new DateTime(2026, 12, 15) },
new TaskItem { Id = 3, Title = "Thiết kế database", Status = WorkStatus.Todo }
        );
  }
}
