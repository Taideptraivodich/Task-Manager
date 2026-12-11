using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models;

public enum WorkStatus { Todo, Doing, Done }

public class TaskItem
{
  public int Id { get; set; }

  [Required, StringLength(200)]
  public string Title { get; set; } = string.Empty;

  public WorkStatus Status { get; set; }
  public DateTime? DueDate { get; set; }
}
