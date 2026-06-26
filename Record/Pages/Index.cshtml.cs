using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Record.Pages;

public class IndexModel : PageModel
{
    [BindProperty]
    [Required(ErrorMessage = "Enter the name")]
    [MinLength(10, ErrorMessage = "Name must be at least 10 characters")]
    public string? Name { get; set; }

    [BindProperty]
    [Required]
    [EmailAddress(ErrorMessage = "Enter valid email")]
    public string? Email { get; set; }

    [BindProperty]
    [Required]
    public string? Address { get; set; }

    [BindProperty]
    [Required]
    public string? Password { get; set; }

    [BindProperty]
    [Required]
    public string? Gender { get; set; }

    [BindProperty]
    public List<string> Courses { get; set; } = new();

    [BindProperty]
    [Required]
    public string Country { get; set; } = "";

    [BindProperty]
    public DateTime Date { get; set; }

    [BindProperty]
    public IFormFile? Image { get; set; }

    [BindProperty]
    public string Description { get; set; } = "";

    public void OnPost()
    {
        if (!ModelState.IsValid)
        {
            return;
        }

        // You can handle data here (save to DB etc.)
    }
}