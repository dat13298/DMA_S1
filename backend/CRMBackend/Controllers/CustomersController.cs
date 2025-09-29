using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRMBackend.Data;
using CRMBackend.Models;
using CRMBackend.DTOs;

namespace CRMBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly CrmDbContext _context;

    public CustomersController(CrmDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetCustomers()
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        IQueryable<Customer> query = _context.Customers.Include(c => c.AssignedSales);

        if (role != "Admin")
        {
            query = query.Where(c => c.AssignedSalesId == userId);
        }

        var customers = await query.Select(c => new CustomerDto
        {
            Id = c.Id,
            Name = c.Name,
            Email = c.Email,
            Company = c.Company,
            Phone = c.Phone,
            AssignedSalesId = c.AssignedSalesId,
            AssignedSalesUsername = c.AssignedSales.Username,
            CreatedAt = c.CreatedAt,
            TotalOpportunities = c.Opportunities.Count,
            TotalDeals = c.Deals.Count
        }).ToListAsync();

        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCustomer(int id)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var customer = await _context.Customers.Include(c => c.AssignedSales).FirstOrDefaultAsync(c => c.Id == id);
        if (customer == null) return NotFound();

        if (role != "Admin" && customer.AssignedSalesId != userId) return Forbid();

        var customerDto = new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            Company = customer.Company,
            Phone = customer.Phone,
            AssignedSalesId = customer.AssignedSalesId,
            AssignedSalesUsername = customer.AssignedSales?.Username,
            CreatedAt = customer.CreatedAt,
            TotalOpportunities = customer.Opportunities.Count,
            TotalDeals = customer.Deals.Count
        };

        return Ok(customerDto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer([FromBody] Customer customer)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        if (role == "Sales")
        {
            customer.AssignedSalesId = userId;
        }

        customer.CreatedAt = DateTime.UtcNow;
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(int id, [FromBody] Customer customer)
    {
        if (id != customer.Id) return BadRequest();

        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var existing = await _context.Customers.FindAsync(id);
        if (existing == null) return NotFound();

        if (role != "Admin" && existing.AssignedSalesId != userId) return Forbid();

        existing.Name = customer.Name;
        existing.Email = customer.Email;
        existing.Company = customer.Company;
        existing.Phone = customer.Phone;
        if (role == "Admin")
        {
            existing.AssignedSalesId = customer.AssignedSalesId;
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var customer = await _context.Customers.FindAsync(id);
        if (customer == null) return NotFound();

        if (role != "Admin" && customer.AssignedSalesId != userId) return Forbid();

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
