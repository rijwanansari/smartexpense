using Microsoft.EntityFrameworkCore;
using SmartExpense.Domain.Customers;
using SmartExpense.Domain.Expenses;

namespace SmartExpense.Infrastructure.Expenses;

public sealed class SmartExpenseDbContext(DbContextOptions<SmartExpenseDbContext> options) : DbContext(options)
{
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Expense>(builder =>
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Amount).IsRequired();
            builder.Property(e => e.Category).IsRequired();
            builder.Property(e => e.ExpenseDate).IsRequired();
            builder.Property(e => e.Description).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<Customer>(builder =>
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(Customer.MaxNameLength);
            builder.Property(c => c.Email).IsRequired().HasMaxLength(Customer.MaxEmailLength);
            builder.HasIndex(c => c.Email).IsUnique();
        });
    }
}
