using Microsoft.EntityFrameworkCore;
using SmartExpense.Application.Customers;
using SmartExpense.Domain.Customers;
using SmartExpense.Infrastructure.Expenses;

namespace SmartExpense.Infrastructure.Customers;

public sealed class EfCustomerRepository(SmartExpenseDbContext dbContext) : ICustomerRepository
{
    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken) =>
        dbContext.Customers.AnyAsync(c => c.Email == normalizedEmail, cancellationToken);

    public async Task<bool> TryAddAsync(Customer customer, CancellationToken cancellationToken)
    {
        await dbContext.Customers.AddAsync(customer, cancellationToken);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            // Treat as a duplicate only if the email now exists (unique-index race);
            // otherwise rethrow so real failures are not masked as 409.
            dbContext.Entry(customer).State = EntityState.Detached;
            if (await dbContext.Customers.AnyAsync(c => c.Email == customer.Email, cancellationToken))
            {
                return false;
            }

            throw;
        }
    }
}
