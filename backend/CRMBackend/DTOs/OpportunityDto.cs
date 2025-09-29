using CRMBackend.Models;

namespace CRMBackend.DTOs;

public class OpportunityDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Value { get; set; }
    public OpportunityStatus Status { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int? AssignedSalesId { get; set; }
    public string? AssignedSalesUsername { get; set; }
    public DateTime CreatedAt { get; set; }
}
