using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;


namespace WebProject.Pages;

public class Student
{
    public int Id {get;set;}
    public string? Name  { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
}
public class IndexModel : PageModel
{
    private readonly IConfiguration _config;

    public IndexModel(IConfiguration config) //contructor ho yo..
    {
        _config = config;
        System.Console.WriteLine("Hello Config");
    }
    public List<Student> Students {get;set;} = new();
    public Student Student {get;set;}

    public void OnGet()
    {
        

    }
}
