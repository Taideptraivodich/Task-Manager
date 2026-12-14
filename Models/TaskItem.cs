using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models;

public enum WorkStatus { Todo, Doing, Done }

public class TaskItem
{
  public int Id { get; set; }

  [Required(ErrorMessage = "Vui lòng nhập Tiêu đề")]
  [StringLength(200, ErrorMessage = "Tiêu đề công việc không quá 200 ký tự")]
  [Display(Name = "Tiêu đề")]
  public string Title { get; set; } = string.Empty;

  [Display(Name = "Trạng thái")]
  public WorkStatus Status { get; set; }
  [Display(Name = "Hạn chót")]
  public DateTime? DueDate { get; set; }
  public int? ProjectId { get; set; }
  public Project? Project { get; set; }
}
