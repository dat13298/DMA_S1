using System.ComponentModel.DataAnnotations;
using CRMBackend.Models;

namespace CRMBackend.DTOs;

public class RegisterModel
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public Role Role { get; set; }
}
