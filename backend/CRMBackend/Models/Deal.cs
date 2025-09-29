using System.ComponentModel.DataAnnotations;

namespace CRMBackend.Models;

public enum DealStatus
{
    Pending,
    Success,
    Cancelled
}

public class Deal
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Value { get; set; }

    [Required]
    public DealStatus Status { get; set; } = DealStatus.Pending;

    [Required]
    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public int? OpportunityId { get; set; }

    public Opportunity? Opportunity { get; set; }

    [Required]
    public int SalesId { get; set; }

    public User Sales { get; set; } = null!;

    public DateTime? ClosedDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
