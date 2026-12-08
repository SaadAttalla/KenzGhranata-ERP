using KenzGhranata.API.Data;
using KenzGhranata.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KenzGhranata.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public EmployeesController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET: api/employees
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await _db.Employees.ToListAsync();

        return Ok(employees);
    }

    // GET: api/employees/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await _db.Employees.FindAsync(id);

        if (employee == null)
            return NotFound();

        return Ok(employee);
    }
    // POST: api/employees
[HttpPost]
public async Task<IActionResult> Create(Employee employee)
{
    _db.Employees.Add(employee);

    await _db.SaveChangesAsync();

    return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
}
// PUT: api/employees/5
[HttpPut("{id}")]
public async Task<IActionResult> Update(int id, Employee employee)
{
    var existing = await _db.Employees.FindAsync(id);

    if (existing == null)
        return NotFound();

    existing.Name = employee.Name;
    existing.Department = employee.Department;
    existing.Email = employee.Email;
    existing.Phone = employee.Phone;

    await _db.SaveChangesAsync();

    return Ok(existing);

}
// DELETE: api/employees/5
[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id)
{
    var employee = await _db.Employees.FindAsync(id);

    if (employee == null)
        return NotFound();

    _db.Employees.Remove(employee);

    await _db.SaveChangesAsync();

    return NoContent();
}
}