using SmartExpense.Domain.Common;
using SmartExpense.Domain.Customers;

namespace SmartExpense.Tests.Domain;

public class CustomerTests
{
    [Fact]
    public void Create_WithValidInput_TrimsNameAndNormalizesEmail()
    {
        var customer = Customer.Create("  Ada Lovelace ", "  Ada@Example.COM ");

        Assert.NotEqual(Guid.Empty, customer.Id);
        Assert.Equal("Ada Lovelace", customer.Name);
        Assert.Equal("ada@example.com", customer.Email);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithMissingName_Throws(string? name)
    {
        var ex = Assert.Throws<DomainValidationException>(() => Customer.Create(name, "a@example.com"));
        Assert.Contains("Name is required.", ex.Errors);
    }

    [Fact]
    public void Create_WithTooLongName_Throws()
    {
        var ex = Assert.Throws<DomainValidationException>(() => Customer.Create(new string('a', Customer.MaxNameLength + 1), "a@example.com"));
        Assert.Single(ex.Errors);
    }

    [Fact]
    public void Create_WithNameAtMaxLength_Succeeds() =>
        Assert.Equal(Customer.MaxNameLength, Customer.Create(new string('a', Customer.MaxNameLength), "a@example.com").Name.Length);

    [Fact]
    public void Create_WithControlCharactersInName_Throws()
    {
        var ex = Assert.Throws<DomainValidationException>(() => Customer.Create("Ada\nLovelace", "a@example.com"));
        Assert.Contains("Name must not contain control characters.", ex.Errors);
    }

    [Fact]
    public void Create_WithEmailLocalPartOver64_Throws() =>
        Assert.Throws<DomainValidationException>(() => Customer.Create("Ada", new string('a', 65) + "@example.com"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithMissingEmail_Throws(string? email)
    {
        var ex = Assert.Throws<DomainValidationException>(() => Customer.Create("Ada", email));
        Assert.Contains("Email is required.", ex.Errors);
    }

    [Theory]
    [InlineData("plainaddress")]
    [InlineData("@example.com")]
    [InlineData("a@")]
    [InlineData("a@@example.com")]
    [InlineData("a b@example.com")]
    [InlineData("a@example")]
    [InlineData("a@.example.com")]
    [InlineData("a@example..com")]
    [InlineData("a@-example.com")]
    [InlineData(".a@example.com")]
    [InlineData("a..b@example.com")]
    public void Create_WithInvalidEmail_Throws(string email)
    {
        var ex = Assert.Throws<DomainValidationException>(() => Customer.Create("Ada", email));
        Assert.Contains("Email is not a valid email address.", ex.Errors);
    }

    [Fact]
    public void Create_WithTooLongEmail_Throws()
    {
        var email = new string('a', 60) + "@" + new string('b', 60) + "." + new string('c', 60) + "." + new string('d', 60) + "." + new string('e', 20) + ".com";
        Assert.True(email.Length > Customer.MaxEmailLength);
        Assert.Throws<DomainValidationException>(() => Customer.Create("Ada", email));
    }

    [Fact]
    public void Create_WithMultipleViolations_ReportsAll()
    {
        var ex = Assert.Throws<DomainValidationException>(() => Customer.Create(null, "bad"));
        Assert.Equal(2, ex.Errors.Count);
    }
}
