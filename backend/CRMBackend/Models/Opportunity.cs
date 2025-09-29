using System.ComponentModel.DataAnnotations;

namespace CRMBackend.Models;

public enum OpportunityStatus
{
    Open,
    Won,
    Lost
}

public class Opportunity
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Value { get; set; }

    [Required]
    public OpportunityStatus Status { get; set; } = OpportunityStatus.Open;

    [Required]
    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public int? AssignedSalesId { get; set; }

    public User? AssignedSales { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Deal> Deals { get; set; } = new List<Deal>();
}
