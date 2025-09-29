using System.ComponentModel.DataAnnotations;

namespace CRMBackend.Models;

public enum InteractionType
{
    Email,
    Meeting,
    Call
}

public class Interaction
{
    public int Id { get; set; }

    [Required]
    public InteractionType Type { get; set; }

    public string? Description { get; set; }

    [Required]
    public DateTime Date { get; set; } = DateTime.UtcNow;

    [Required]
    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    [Required]
    public int SalesId { get; set; }

    public User Sales { get; set; } = null!;
}
