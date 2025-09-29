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
public class OpportunitiesController : ControllerBase
{
    private readonly CrmDbContext _context;

    public OpportunitiesController(CrmDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetOpportunities(string? status)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        IQueryable<Opportunity> query = _context.Opportunities.Include(o => o.Customer).Include(o => o.AssignedSales);

        if (role != "Admin")
        {
            query = query.Where(o => o.AssignedSalesId == userId);
        }

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<OpportunityStatus>(status, true, out var oppStatus))
        {
            query = query.Where(o => o.Status == oppStatus);
        }

        var opportunities = await query.Select(o => new OpportunityDto
        {
            Id = o.Id,
            Title = o.Title,
            Description = o.Description,
            Value = o.Value,
            Status = o.Status,
            CustomerId = o.CustomerId,
            CustomerName = o.Customer.Name,
            AssignedSalesId = o.AssignedSalesId,
            AssignedSalesUsername = o.AssignedSales.Username,
            CreatedAt = o.CreatedAt
        }).ToListAsync();

        return Ok(opportunities);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOpportunity(int id)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var opportunity = await _context.Opportunities.Include(o => o.Customer).Include(o => o.AssignedSales).FirstOrDefaultAsync(o => o.Id == id);
        if (opportunity == null) return NotFound();

        if (role != "Admin" && opportunity.AssignedSalesId != userId) return Forbid();

        var opportunityDto = new OpportunityDto
        {
            Id = opportunity.Id,
            Title = opportunity.Title,
            Description = opportunity.Description,
            Value = opportunity.Value,
            Status = opportunity.Status,
            CustomerId = opportunity.CustomerId,
            CustomerName = opportunity.Customer.Name,
            AssignedSalesId = opportunity.AssignedSalesId,
            AssignedSalesUsername = opportunity.AssignedSales?.Username,
            CreatedAt = opportunity.CreatedAt
        };

        return Ok(opportunityDto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOpportunity([FromBody] Opportunity opportunity)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        if (role == "Sales")
        {
            opportunity.AssignedSalesId = userId;
        }

        opportunity.CreatedAt = DateTime.UtcNow;
        _context.Opportunities.Add(opportunity);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOpportunity), new { id = opportunity.Id }, opportunity);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOpportunity(int id, [FromBody] Opportunity opportunity)
    {
        if (id != opportunity.Id) return BadRequest();

        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var existing = await _context.Opportunities.FindAsync(id);
        if (existing == null) return NotFound();

        if (role != "Admin" && existing.AssignedSalesId != userId) return Forbid();

        existing.Title = opportunity.Title;
        existing.Description = opportunity.Description;
        existing.Value = opportunity.Value;
        existing.Status = opportunity.Status;
        if (role == "Admin")
        {
            existing.AssignedSalesId = opportunity.AssignedSalesId;
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOpportunity(int id)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var opportunity = await _context.Opportunities.FindAsync(id);
        if (opportunity == null) return NotFound();

        if (role != "Admin" && opportunity.AssignedSalesId != userId) return Forbid();

        _context.Opportunities.Remove(opportunity);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] OpportunityStatus newStatus)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var opportunity = await _context.Opportunities.FindAsync(id);
        if (opportunity == null) return NotFound();

        if (role != "Admin" && opportunity.AssignedSalesId != userId) return Forbid();

        opportunity.Status = newStatus;
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Status updated" });
    }
}
