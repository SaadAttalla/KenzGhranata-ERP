using Microsoft.EntityFrameworkCore;
using KenzGhranata.API.Models;

namespace KenzGhranata.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }

    public DbSet<Role> Roles { get; set; }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Employee> Employees { get; set; }
}