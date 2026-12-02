using SmartExpense.Api.Customers;
using SmartExpense.Api.Expenses;
using SmartExpense.Application;
using SmartExpense.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    // Unhandled exceptions (e.g. database failures) return a generic ProblemDetails, never exception details.
    app.UseExceptionHandler();
}

app.UseHttpsRedirection();

app.MapExpenseEndpoints();
app.MapCustomerEndpoints();

app.Run();

// Exposed so SmartExpense.Tests can use WebApplicationFactory<Program> for integration tests.
public partial class Program;
