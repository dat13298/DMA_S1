using CRMBackend.Models;

namespace CRMBackend.DTOs;

public class CustomerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Company { get; set; }
    public string? Phone { get; set; }
    public int? AssignedSalesId { get; set; }
    public string? AssignedSalesUsername { get; set; }
    public DateTime CreatedAt { get; set; }
    public int TotalOpportunities { get; set; }
    public int TotalDeals { get; set; }
}
