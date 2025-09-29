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
public class DealsController : ControllerBase
{
    private readonly CrmDbContext _context;

    public DealsController(CrmDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetDeals(string? status)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        IQueryable<Deal> query = _context.Deals.Include(d => d.Customer).Include(d => d.Opportunity).Include(d => d.Sales);

        if (role != "Admin")
        {
            query = query.Where(d => d.SalesId == userId);
        }

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<DealStatus>(status, true, out var dealStatus))
        {
            query = query.Where(d => d.Status == dealStatus);
        }

        var deals = await query.Select(d => new DealDto
        {
            Id = d.Id,
            Title = d.Title,
            Value = d.Value,
            Status = d.Status,
            CustomerId = d.CustomerId,
            CustomerName = d.Customer.Name,
            OpportunityId = d.OpportunityId,
            OpportunityTitle = d.Opportunity != null ? d.Opportunity.Title : null,
            SalesId = d.SalesId,
            SalesUsername = d.Sales.Username,
            ClosedDate = d.ClosedDate,
            CreatedAt = d.CreatedAt
        }).ToListAsync();

        return Ok(deals);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDeal(int id)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var deal = await _context.Deals.Include(d => d.Customer).Include(d => d.Opportunity).Include(d => d.Sales).FirstOrDefaultAsync(d => d.Id == id);
        if (deal == null) return NotFound();

        if (role != "Admin" && deal.SalesId != userId) return Forbid();

        var dealDto = new DealDto
        {
            Id = deal.Id,
            Title = deal.Title,
            Value = deal.Value,
            Status = deal.Status,
            CustomerId = deal.CustomerId,
            CustomerName = deal.Customer.Name,
            OpportunityId = deal.OpportunityId,
            OpportunityTitle = deal.Opportunity?.Title,
            SalesId = deal.SalesId,
            SalesUsername = deal.Sales.Username,
            ClosedDate = deal.ClosedDate,
            CreatedAt = deal.CreatedAt
        };

        return Ok(dealDto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateDeal([FromBody] Deal deal)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var customer = await _context.Customers.FindAsync(deal.CustomerId);
        if (customer == null) return BadRequest("Customer not found");

        if (role != "Admin" && customer.AssignedSalesId != userId) return Forbid();

        deal.SalesId = userId;
        deal.CreatedAt = DateTime.UtcNow;

        _context.Deals.Add(deal);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetDeal), new { id = deal.Id }, deal);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDeal(int id, [FromBody] Deal deal)
    {
        if (id != deal.Id) return BadRequest();

        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var existing = await _context.Deals.FirstOrDefaultAsync(d => d.Id == id);
        if (existing == null) return NotFound();

        if (role != "Admin" && existing.SalesId != userId) return Forbid();

        existing.Title = deal.Title;
        existing.Value = deal.Value;
        existing.Status = deal.Status;
        existing.ClosedDate = deal.Status == DealStatus.Success ? DateTime.UtcNow : null;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDeal(int id)
    {
        var userId = int.Parse(User.FindFirst("UserId")?.Value);
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

        var deal = await _context.Deals.FirstOrDefaultAsync(d => d.Id == id);
        if (deal == null) return NotFound();

        if (role != "Admin" && deal.SalesId != userId) return Forbid();

        _context.Deals.Remove(deal);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
