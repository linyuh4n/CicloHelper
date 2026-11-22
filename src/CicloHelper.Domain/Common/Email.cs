using CicloHelper.Domain.Common;

namespace CicloHelper.Domain.Common;

public sealed class Email : ValueObject
{
    private Email() { } // EF Core

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email cannot be empty.", nameof(value));

        Value = value.Trim().ToLowerInvariant();
        NormalizedValue = Value;

        if (!IsValidFormat(Value))
            throw new ArgumentException("Invalid email format.", nameof(value));
    }

    public string Value { get; private set; } = string.Empty;
    public string NormalizedValue { get; private set; } = string.Empty;

    public static bool IsValidFormat(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    public static implicit operator string(Email email) => email.Value;
    public static explicit operator Email(string value) => new(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return NormalizedValue;
    }

    public override string ToString() => Value;
}
