using CRMBackend.Models;

namespace CRMBackend.DTOs;

public class DealDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public DealStatus Status { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int? OpportunityId { get; set; }
    public string? OpportunityTitle { get; set; }
    public int SalesId { get; set; }
    public string SalesUsername { get; set; } = string.Empty;
    public DateTime? ClosedDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
