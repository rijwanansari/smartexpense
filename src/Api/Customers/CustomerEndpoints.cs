using SmartExpense.Application.Common;
using SmartExpense.Application.Customers;

namespace SmartExpense.Api.Customers;

/// <summary>
/// HTTP endpoints for customers. Maps HTTP to Application commands and results
/// back to HTTP (success or ProblemDetails); no business logic lives here.
/// </summary>
public static class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/customers", async (
            CreateCustomerRequest request,
            RegisterCustomerHandler handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(new RegisterCustomerCommand(request.Name, request.Email), cancellationToken);

            if (result.IsSuccess)
            {
                var value = result.Value!;
                return Results.Created($"/api/customers/{value.Id}", new CustomerResponse(value.Id, value.Name, value.Email));
            }

            if (result.Error == ResultError.Conflict)
            {
                return Results.Problem(
                    title: "Customer already exists.",
                    detail: result.Errors.First(),
                    statusCode: StatusCodes.Status409Conflict);
            }

            return Results.ValidationProblem(ToFieldErrors(result.Errors));
        })
        .WithName("RegisterCustomer")
        .Produces<CustomerResponse>(StatusCodes.Status201Created)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status409Conflict);

        return app;
    }

    private static Dictionary<string, string[]> ToFieldErrors(IEnumerable<string> errors) =>
        errors
            .GroupBy(e => e.StartsWith("Name", StringComparison.Ordinal) ? "name" : "email")
            .ToDictionary(g => g.Key, g => g.ToArray());
}
