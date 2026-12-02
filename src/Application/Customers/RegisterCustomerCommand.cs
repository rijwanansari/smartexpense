namespace SmartExpense.Application.Customers;

public sealed record RegisterCustomerCommand(string? Name, string? Email);
