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
public class InteractionsController : ControllerBase
{
    private readonly CrmDbContext _context;

    public InteractionsController(CrmDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetInteractions()
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        IQueryable<Interaction> query = _context.Interactions.Include(i => i.Customer).Include(i => i.Sales);

        if (role != "Admin")
        {
            query = query.Where(i => i.SalesId == userId);
        }

        var interactions = await query.Select(i => new InteractionDto
        {
            Id = i.Id,
            Type = i.Type,
            Description = i.Description,
            Date = i.Date,
            CustomerId = i.CustomerId,
            CustomerName = i.Customer.Name,
            SalesId = i.SalesId,
            SalesUsername = i.Sales.Username
        }).ToListAsync();

        return Ok(interactions);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetInteraction(int id)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var interaction = await _context.Interactions.Include(i => i.Customer).Include(i => i.Sales).FirstOrDefaultAsync(i => i.Id == id);
        if (interaction == null) return NotFound();

        if (role != "Admin" && interaction.SalesId != userId) return Forbid();

        var interactionDto = new InteractionDto
        {
            Id = interaction.Id,
            Type = interaction.Type,
            Description = interaction.Description,
            Date = interaction.Date,
            CustomerId = interaction.CustomerId,
            CustomerName = interaction.Customer.Name,
            SalesId = interaction.SalesId,
            SalesUsername = interaction.Sales.Username
        };

        return Ok(interactionDto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateInteraction([FromBody] Interaction interaction)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var customer = await _context.Customers.FindAsync(interaction.CustomerId);
        if (customer == null) return BadRequest("Customer not found");

        if (role != "Admin" && customer.AssignedSalesId != userId) return Forbid();

        interaction.SalesId = userId;
        interaction.Date = DateTime.UtcNow;

        _context.Interactions.Add(interaction);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetInteraction), new { id = interaction.Id }, interaction);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateInteraction(int id, [FromBody] Interaction interaction)
    {
        if (id != interaction.Id) return BadRequest();

        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var existing = await _context.Interactions.Include(i => i.Customer).FirstOrDefaultAsync(i => i.Id == id);
        if (existing == null) return NotFound();

        if (role != "Admin" && existing.SalesId != userId) return Forbid();

        existing.Type = interaction.Type;
        existing.Description = interaction.Description;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteInteraction(int id)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var interaction = await _context.Interactions.FirstOrDefaultAsync(i => i.Id == id);
        if (interaction == null) return NotFound();

        if (role != "Admin" && interaction.SalesId != userId) return Forbid();

        _context.Interactions.Remove(interaction);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
