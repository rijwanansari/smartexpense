using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using SmartExpense.Api.Customers;

namespace SmartExpense.Tests.Api;

public class CustomerEndpointsTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private static string UniqueEmail() => $"{Guid.NewGuid():N}@example.com";

    [Fact]
    public async Task PostCustomers_WithValidRequest_Returns201WithBody()
    {
        var client = factory.CreateClient();
        var email = UniqueEmail();

        var response = await client.PostAsJsonAsync("/api/customers", new CreateCustomerRequest("Ada Lovelace", email));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var body = await response.Content.ReadFromJsonAsync<CustomerResponse>();
        Assert.Equal("Ada Lovelace", body!.Name);
        Assert.Equal(email, body.Email);
        Assert.NotEqual(Guid.Empty, body.Id);
    }

    [Theory]
    [InlineData("Ada", "not-an-email")]
    [InlineData("", "ok@example.com")]
    [InlineData(null, null)]
    public async Task PostCustomers_WithInvalidInput_Returns400ProblemDetails(string? name, string? email)
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/customers", new CreateCustomerRequest(name, email));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotEmpty(problem!.Errors);
    }

    [Fact]
    public async Task PostCustomers_WithInvalidInput_ReportsErrorsUnderFieldKeys()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/customers", new CreateCustomerRequest("", "bad"));

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("name", problem!.Errors.Keys);
        Assert.Contains("email", problem.Errors.Keys);
    }

    [Fact]
    public async Task PostCustomers_WithMalformedJson_Returns400()
    {
        var client = factory.CreateClient();
        using var content = new StringContent("{ not json", Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/api/customers", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task PostCustomers_WithDuplicateEmail_Returns409ProblemDetailsWithoutEmail()
    {
        var client = factory.CreateClient();
        var email = UniqueEmail();
        await client.PostAsJsonAsync("/api/customers", new CreateCustomerRequest("Ada", email));

        var response = await client.PostAsJsonAsync("/api/customers", new CreateCustomerRequest("Other", $"  {email.ToUpperInvariant()} "));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var raw = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain(email, raw, StringComparison.OrdinalIgnoreCase);
    }
}
