using SmartExpense.Application.Common;
using SmartExpense.Application.Customers;
using SmartExpense.Domain.Customers;

namespace SmartExpense.Tests.Application;

internal sealed class FakeCustomerRepository : ICustomerRepository
{
    public List<Customer> Added { get; } = [];
    public bool RaceOnAdd { get; init; }
    public int Calls { get; private set; }
    public CancellationToken LastToken { get; private set; }

    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken)
    {
        Calls++;
        LastToken = cancellationToken;
        return Task.FromResult(Added.Any(c => c.Email == normalizedEmail));
    }

    public Task<bool> TryAddAsync(Customer customer, CancellationToken cancellationToken)
    {
        Calls++;
        if (RaceOnAdd)
        {
            return Task.FromResult(false);
        }

        Added.Add(customer);
        return Task.FromResult(true);
    }
}

public class RegisterCustomerHandlerTests
{
    [Fact]
    public async Task HandleAsync_WithValidCommand_PersistsAndReturnsSuccess()
    {
        var repository = new FakeCustomerRepository();
        var handler = new RegisterCustomerHandler(repository);

        var result = await handler.HandleAsync(new RegisterCustomerCommand("Ada", "Ada@Example.com"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Single(repository.Added);
        Assert.Equal("ada@example.com", result.Value!.Email);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidInput_ReturnsValidationFailureWithoutTouchingRepository()
    {
        var repository = new FakeCustomerRepository();
        var handler = new RegisterCustomerHandler(repository);

        var result = await handler.HandleAsync(new RegisterCustomerCommand("", "bad"), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultError.Validation, result.Error);
        Assert.Equal(0, repository.Calls);
    }

    [Fact]
    public async Task HandleAsync_WithDuplicateEmail_ReturnsConflict()
    {
        var repository = new FakeCustomerRepository();
        var handler = new RegisterCustomerHandler(repository);
        await handler.HandleAsync(new RegisterCustomerCommand("Ada", "ada@example.com"), CancellationToken.None);

        var result = await handler.HandleAsync(new RegisterCustomerCommand("Other", " ADA@example.com "), CancellationToken.None);

        Assert.Equal(ResultError.Conflict, result.Error);
        Assert.Single(repository.Added);
    }

    [Fact]
    public async Task HandleAsync_WhenAddLosesRace_ReturnsConflict()
    {
        var handler = new RegisterCustomerHandler(new FakeCustomerRepository { RaceOnAdd = true });

        var result = await handler.HandleAsync(new RegisterCustomerCommand("Ada", "ada@example.com"), CancellationToken.None);

        Assert.Equal(ResultError.Conflict, result.Error);
    }

    [Fact]
    public async Task HandleAsync_PropagatesCancellationToken()
    {
        var repository = new FakeCustomerRepository();
        using var cts = new CancellationTokenSource();

        await new RegisterCustomerHandler(repository).HandleAsync(new RegisterCustomerCommand("Ada", "ada@example.com"), cts.Token);

        Assert.Equal(cts.Token, repository.LastToken);
    }
}
