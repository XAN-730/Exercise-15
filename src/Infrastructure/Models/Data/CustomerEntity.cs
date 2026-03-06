using System.Text.RegularExpressions;

namespace UTMMRKT.Infrastructure.Models.Data;

/// <summary>
/// Direct mapping of the dbo.Customer table.
/// Optimized for Native AOT with C# 14 'field'.
/// </summary>
public partial class CustomerEntity(int customerId, string fullName, string email, bool isActive)
{
    public int CustomerId { get; } = customerId;
    public string FullName { get; set; } = fullName;
    public bool IsActive { get; set; } = isActive;

    /// <summary>
    /// Database-level email address. Validated for format at the object level.
    /// </summary>
    public string Email
    {
        get => field;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !Regex.IsMatch(value, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("Invalid email format for database entity.", nameof(Email));
            }
            field = value;
        }
    } = email;
}
