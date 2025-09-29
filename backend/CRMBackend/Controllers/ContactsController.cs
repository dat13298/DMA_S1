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
public class ContactsController : ControllerBase
{
    private readonly CrmDbContext _context;

    public ContactsController(CrmDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetContacts()
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        IQueryable<Contact> query = _context.Contacts.Include(c => c.Customer);

        if (role != "Admin")
        {
            query = query.Where(c => c.Customer.AssignedSalesId == userId);
        }

        var contacts = await query.Select(c => new ContactDto
        {
            Id = c.Id,
            Name = c.Name,
            Email = c.Email,
            Phone = c.Phone,
            Position = c.Position,
            CustomerId = c.CustomerId,
            CustomerName = c.Customer.Name
        }).ToListAsync();

        return Ok(contacts);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetContact(int id)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var contact = await _context.Contacts.Include(c => c.Customer).FirstOrDefaultAsync(c => c.Id == id);
        if (contact == null) return NotFound();

        if (role != "Admin" && contact.Customer.AssignedSalesId != userId) return Forbid();

        var contactDto = new ContactDto
        {
            Id = contact.Id,
            Name = contact.Name,
            Email = contact.Email,
            Phone = contact.Phone,
            Position = contact.Position,
            CustomerId = contact.CustomerId,
            CustomerName = contact.Customer.Name
        };

        return Ok(contactDto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateContact([FromBody] Contact contact)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var customer = await _context.Customers.FindAsync(contact.CustomerId);
        if (customer == null) return BadRequest("Customer not found");

        if (role != "Admin" && customer.AssignedSalesId != userId) return Forbid();

        _context.Contacts.Add(contact);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetContact), new { id = contact.Id }, contact);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateContact(int id, [FromBody] Contact contact)
    {
        if (id != contact.Id) return BadRequest();

        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var existing = await _context.Contacts.Include(c => c.Customer).FirstOrDefaultAsync(c => c.Id == id);
        if (existing == null) return NotFound();

        if (role != "Admin" && existing.Customer.AssignedSalesId != userId) return Forbid();

        existing.Name = contact.Name;
        existing.Email = contact.Email;
        existing.Phone = contact.Phone;
        existing.Position = contact.Position;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteContact(int id)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var contact = await _context.Contacts.Include(c => c.Customer).FirstOrDefaultAsync(c => c.Id == id);
        if (contact == null) return NotFound();

        if (role != "Admin" && contact.Customer.AssignedSalesId != userId) return Forbid();

        _context.Contacts.Remove(contact);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
