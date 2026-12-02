using SmartExpense.Application.Common;
using SmartExpense.Domain.Common;
using SmartExpense.Domain.Customers;

namespace SmartExpense.Application.Customers;

public sealed class RegisterCustomerHandler(ICustomerRepository repository)
{
    public const string DuplicateEmailError = "A customer with this email address is already registered.";

    public async Task<Result<RegisterCustomerResult>> HandleAsync(RegisterCustomerCommand command, CancellationToken cancellationToken)
    {
        Customer customer;
        try
        {
            customer = Customer.Create(command.Name, command.Email);
        }
        catch (DomainValidationException ex)
        {
            return Result<RegisterCustomerResult>.Failure(ex.Errors);
        }

        if (await repository.EmailExistsAsync(customer.Email, cancellationToken)
            || !await repository.TryAddAsync(customer, cancellationToken))
        {
            return Result<RegisterCustomerResult>.Conflict(DuplicateEmailError);
        }

        return Result<RegisterCustomerResult>.Success(new RegisterCustomerResult(customer.Id, customer.Name, customer.Email));
    }
}
