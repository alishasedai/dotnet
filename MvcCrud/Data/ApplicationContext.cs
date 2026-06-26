namespace MvcCrud.Data;

using Microsoft.EntityFrameworkCore;
using MvcCrud.Models;

public class ApplicationContext : DbContext
{
    public ApplicationContext(DbContextOptions<ApplicationContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }
}