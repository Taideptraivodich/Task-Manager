using Microsoft.EntityFrameworkCore;
using TaskManager.Models;

namespace TaskManager.Data;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
  public DbSet<TaskItem> Tasks => Set<TaskItem>();
  public DbSet<Project> Projects => Set<Project>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
    modelBuilder
      .Entity<Project>()
      .HasMany(x => x.TaskItems)
      .WithOne(x => x.Project)
      .HasForeignKey(x => x.ProjectId)
      .OnDelete(DeleteBehavior.Restrict);
  }
}
