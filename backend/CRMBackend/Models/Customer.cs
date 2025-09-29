using System.ComponentModel.DataAnnotations;

namespace CRMBackend.Models;

public class Customer
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Company { get; set; }

    public string? Phone { get; set; }

    public int? AssignedSalesId { get; set; }

    public User? AssignedSales { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Contact> Contacts { get; set; } = new List<Contact>();

    public ICollection<Opportunity> Opportunities { get; set; } = new List<Opportunity>();

    public ICollection<Deal> Deals { get; set; } = new List<Deal>();
}
