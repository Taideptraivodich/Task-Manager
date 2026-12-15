using System.ComponentModel.DataAnnotations;

namespace TaskManager.Models;

public class Project
{
  public int Id { get; set; }

  [Required(ErrorMessage = "Yêu cầu nhập tên dự án")]
  [StringLength(200, ErrorMessage = "Tên dự án không vượt quá 200 ký tự")]
  [Display(Name = "Tên dự án")]
  public string Name { get; set; } = string.Empty;

  public ICollection<TaskItem>? TaskItems { get; set; }

  [Display(Name = "Mô tả")]
  public string? Description { get; set; } = string.Empty;
}
