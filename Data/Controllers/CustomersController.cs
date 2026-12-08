using KenzGhranata.API.Data;
using KenzGhranata.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KenzGhranata.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ApplicationDbContext _db;
private readonly ILogger<CustomersController> _logger;

public CustomersController(
    ApplicationDbContext db,
    ILogger<CustomersController> logger)
{
    _db = db;
    _logger = logger;
}

    // GET: api/customers
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await _db.Customers.ToListAsync();

        return Ok(customers);
    }

    // GET: api/customers/5
    [HttpGet("{id}")]
public async Task<IActionResult> GetById(int id)
{
    _logger.LogInformation(
        "Getting customer with ID {CustomerId}", id);

    var customer = await _db.Customers.FindAsync(id);

    if (customer == null)
    {
        _logger.LogWarning(
            "Customer with ID {CustomerId} was not found", id);

        return NotFound();
    }

    _logger.LogInformation(
        "Customer with ID {CustomerId} retrieved successfully", id);

    return Ok(customer);
}

    // POST: api/customers
    [HttpPost]
    public async Task<IActionResult> Create(Customer customer)
    {
        _db.Customers.Add(customer);

        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    // PUT: api/customers/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Customer customer)
    {
        var existing = await _db.Customers.FindAsync(id);

        if (existing == null)
            return NotFound();

        existing.Name = customer.Name;
        existing.Phone = customer.Phone;
        existing.Email = customer.Email;
        existing.Address = customer.Address;
        existing.Notes = customer.Notes;

        await _db.SaveChangesAsync();

        return Ok(existing);
    }

    // DELETE: api/customers/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var customer = await _db.Customers.FindAsync(id);

        if (customer == null)
            return NotFound();

        _db.Customers.Remove(customer);

        await _db.SaveChangesAsync();

        return NoContent();
    }
}