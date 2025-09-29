using Microsoft.EntityFrameworkCore;
using CRMBackend.Models;

namespace CRMBackend.Data;

public class CrmDbContext : DbContext
{
    public CrmDbContext(DbContextOptions<CrmDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Contact> Contacts { get; set; }
    public DbSet<Opportunity> Opportunities { get; set; }
    public DbSet<Interaction> Interactions { get; set; }
    public DbSet<Deal> Deals { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure relationships
        modelBuilder.Entity<Customer>()
            .HasOne(c => c.AssignedSales)
            .WithMany()
            .HasForeignKey(c => c.AssignedSalesId);

        modelBuilder.Entity<Contact>()
            .HasOne(c => c.Customer)
            .WithMany(c => c.Contacts)
            .HasForeignKey(c => c.CustomerId);

        modelBuilder.Entity<Opportunity>()
            .HasOne(o => o.Customer)
            .WithMany(c => c.Opportunities)
            .HasForeignKey(o => o.CustomerId);

        modelBuilder.Entity<Opportunity>()
            .HasOne(o => o.AssignedSales)
            .WithMany()
            .HasForeignKey(o => o.AssignedSalesId);

        modelBuilder.Entity<Interaction>()
            .HasOne(i => i.Customer)
            .WithMany()
            .HasForeignKey(i => i.CustomerId);

        modelBuilder.Entity<Interaction>()
            .HasOne(i => i.Sales)
            .WithMany()
            .HasForeignKey(i => i.SalesId);

        modelBuilder.Entity<Deal>()
            .HasOne(d => d.Customer)
            .WithMany(c => c.Deals)
            .HasForeignKey(d => d.CustomerId);

        modelBuilder.Entity<Deal>()
            .HasOne(d => d.Opportunity)
            .WithMany(o => o.Deals)
            .HasForeignKey(d => d.OpportunityId);

        modelBuilder.Entity<Deal>()
            .HasOne(d => d.Sales)
            .WithMany()
            .HasForeignKey(d => d.SalesId);
    }
}
