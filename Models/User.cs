using System.ComponentModel.DataAnnotations;

namespace MyFirstApi.Models;

public class User
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Name should be at least 3 characters long.")]
    public string Name { get; set; } = string.Empty;
    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password should be at least 6 characters long.")]
    public string Password { get; set; } = string.Empty;
}