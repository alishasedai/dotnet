using System.ComponentModel.DataAnnotations;

namespace MvcCrud.Models;

public class Student
{
    [Required]
   public int Id{get;set;}
    [Required]
    public string? Name { get; set; }
    [Required]
    public string? Email { get; set; }
    [Required]
    public string? Address { get; set; }
}
