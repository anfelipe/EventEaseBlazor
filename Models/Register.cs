using System.ComponentModel.DataAnnotations;

namespace EventEaseBlazor.Models;

public class Register
{
  public int Id { get; set; }
  public int EventId { get; set; }

  [Required(ErrorMessage = "Name is required")]
  public string Name { get; set; } = string.Empty;

  [Required(ErrorMessage = ("Email is required"))]
  [EmailAddress(ErrorMessage = "Invalid email address")]
  public string Email { get; set; } = string.Empty;
  public DateTime Date { get; set; } = DateTime.Now;
}
