using KenzGhranata.API.Data;
using KenzGhranata.API.Models;
using Microsoft.EntityFrameworkCore;

namespace KenzGhranata.API.Services;

public class EmployeeService
{
    private readonly ApplicationDbContext _db;

    public EmployeeService(ApplicationDbContext db)
    {
        _db = db;
    }
    
}