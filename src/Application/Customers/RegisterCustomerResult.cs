namespace SmartExpense.Application.Customers;

public sealed record RegisterCustomerResult(Guid Id, string Name, string Email);
