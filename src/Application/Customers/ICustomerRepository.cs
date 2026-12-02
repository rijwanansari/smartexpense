using SmartExpense.Domain.Customers;

namespace SmartExpense.Application.Customers;

/// <summary>
/// Persistence port for <see cref="Customer"/>. Implemented in Infrastructure.
/// </summary>
public interface ICustomerRepository
{
    Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken);

    /// <returns><c>false</c> when the email is already registered (including a concurrent duplicate).</returns>
    Task<bool> TryAddAsync(Customer customer, CancellationToken cancellationToken);
}
