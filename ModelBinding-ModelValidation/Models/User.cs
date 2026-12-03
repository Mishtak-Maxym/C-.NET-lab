using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ProductsValidation.Models;

public class User
{
    [BindRequired, Range(1, int.MaxValue)]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = "";
    [Required, EmailAddress]
    public string Email { get; set; } = "";
    [Required]
    public string Role { get; set; } = "";
}
