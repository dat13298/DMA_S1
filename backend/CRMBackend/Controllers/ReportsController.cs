using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRMBackend.Data;
using CRMBackend.Models;

namespace CRMBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Manager")]
public class ReportsController : ControllerBase
{
    private readonly CrmDbContext _context;

    public ReportsController(CrmDbContext context)
    {
        _context = context;
    }

    [HttpGet("customers/new")]
    public async Task<IActionResult> GetNewCustomersByMonth(int year)
    {
        var customers = await _context.Customers
            .Where(c => c.CreatedAt.Year == year)
            .GroupBy(c => c.CreatedAt.Month)
            .Select(g => new { Month = g.Key, Count = g.Count() })
            .ToListAsync();

        return Ok(customers);
    }

    [HttpGet("opportunities/status")]
    public async Task<IActionResult> GetOpportunitiesByStatus()
    {
        var opportunities = await _context.Opportunities
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key.ToString(), Count = g.Count(), TotalValue = g.Sum(o => o.Value) })
            .ToListAsync();

        return Ok(opportunities);
    }

    [HttpGet("deals/revenue")]
    public async Task<IActionResult> GetRevenueBySales()
    {
        var revenue = await _context.Deals
            .Where(d => d.Status == DealStatus.Success)
            .Include(d => d.Sales)
            .GroupBy(d => d.Sales.Username)
            .Select(g => new { Sales = g.Key, TotalRevenue = g.Sum(d => d.Value) })
            .ToListAsync();

        return Ok(revenue);
    }

    [HttpGet("customers/top")]
    public async Task<IActionResult> GetTopCustomers()
    {
        var topCustomers = await _context.Customers
            .Include(c => c.Deals.Where(d => d.Status == DealStatus.Success))
            .Select(c => new
            {
                c.Id,
                c.Name,
                TotalRevenue = c.Deals.Sum(d => d.Value)
            })
            .OrderByDescending(c => c.TotalRevenue)
            .Take(5)
            .ToListAsync();

        return Ok(topCustomers);
    }
}
