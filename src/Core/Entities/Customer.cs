using System.Text.RegularExpressions;

namespace UTMMRKT.Core.Entities;

/// <summary>
/// Represents a pure domain customer entity for UTMMRKT.
/// Optimized with C# 14 'field' keyword for property validation.
/// </summary>
public class Customer(int customerID, string fullName, string email, bool isActive = true)
{
    public int CustomerID { get; } = customerID;
    public string FullName { get; set; } = fullName;
    public bool IsActive { get; set; } = isActive;

    /// <summary>
    /// Customer's email address. Validated using C# 14 'field' keyword.
    /// </summary>
    public string Email
    {
        get => field;
        set
        {
            var trimmedValue = value?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmedValue) || !Regex.IsMatch(trimmedValue, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("Invalid email format.", nameof(Email));
            }
            field = trimmedValue;
        }
    } = email.Trim();
}
