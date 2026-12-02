using SmartExpense.Domain.Common;

namespace SmartExpense.Domain.Customers;

/// <summary>
/// A registered customer. Invariants are enforced only through <see cref="Create"/>.
/// </summary>
/// <remarks>
/// NOTE: AGENTS.md rule 7 requires tenant-owned data to carry a TenantId. Tenant
/// resolution does not exist yet, so (as with <c>Expense</c>) this entity has no
/// TenantId and is not tenant-isolated. This is a known, approved gap (issue #2,
/// plan B) that must be closed, with a per-tenant email uniqueness scope, before
/// multi-tenant use.
/// </remarks>
public sealed class Customer
{
    public const int MaxNameLength = 200;
    public const int MaxEmailLength = 254;

    public Guid Id { get; }
    public string Name { get; }

    /// <summary>Trimmed and lower-cased so uniqueness is case-insensitive.</summary>
    public string Email { get; }

    private Customer(Guid id, string name, string email)
    {
        Id = id;
        Name = name;
        Email = email;
    }

    /// <exception cref="DomainValidationException">Thrown with every violated invariant.</exception>
    public static Customer Create(string? name, string? email)
    {
        var errors = new List<string>();

        var trimmedName = name?.Trim();
        if (string.IsNullOrEmpty(trimmedName))
        {
            errors.Add("Name is required.");
        }
        else if (trimmedName.Length > MaxNameLength)
        {
            errors.Add($"Name must not exceed {MaxNameLength} characters.");
        }
        else if (trimmedName.Any(char.IsControl))
        {
            errors.Add("Name must not contain control characters.");
        }

        var normalizedEmail = NormalizeEmail(email);
        if (string.IsNullOrEmpty(normalizedEmail))
        {
            errors.Add("Email is required.");
        }
        else if (!IsValidEmail(normalizedEmail))
        {
            errors.Add("Email is not a valid email address.");
        }

        if (errors.Count > 0)
        {
            throw new DomainValidationException(errors);
        }

        return new Customer(Guid.NewGuid(), trimmedName!, normalizedEmail!);
    }

    public static string? NormalizeEmail(string? email) => email?.Trim().ToLowerInvariant();

    private static bool IsValidEmail(string email)
    {
        if (email.Length > MaxEmailLength || email.Any(char.IsWhiteSpace) || email.Any(char.IsControl))
        {
            return false;
        }

        var at = email.IndexOf('@');
        if (at <= 0 || at != email.LastIndexOf('@') || at == email.Length - 1)
        {
            return false;
        }

        var local = email[..at];
        var domain = email[(at + 1)..];

        if (local.Length > 64 || local.StartsWith('.') || local.EndsWith('.') || local.Contains(".."))
        {
            return false;
        }

        var labels = domain.Split('.');
        return labels.Length >= 2
            && labels.All(l => l.Length is > 0 and <= 63 && !l.StartsWith('-') && !l.EndsWith('-')
                && l.All(c => char.IsAsciiLetterOrDigit(c) || c == '-'));
    }
}
