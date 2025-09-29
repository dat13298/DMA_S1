using CRMBackend.Models;

namespace CRMBackend.DTOs;

public class InteractionDto
{
    public int Id { get; set; }
    public InteractionType Type { get; set; }
    public string? Description { get; set; }
    public DateTime Date { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int SalesId { get; set; }
    public string SalesUsername { get; set; } = string.Empty;
}
