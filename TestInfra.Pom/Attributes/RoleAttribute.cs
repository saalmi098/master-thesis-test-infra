using Microsoft.Playwright;

namespace TestInfra.Pom.Attributes;

/// <summary>
/// Locate by ARIA role and optional accessible name (substring match unless <see cref="Exact"/> is set).
/// </summary>
/// <param name="role">ARIA role to match.</param>
public sealed class RoleAttribute(AriaRole role) : LocatorAttribute
{
    /// <summary>
    /// ARIA role to match.
    /// </summary>
    public AriaRole Role { get; } = role;

    /// <summary>
    /// Accessible name filter (case-insensitive substring match unless <see cref="Exact"/> is set); null matches any name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// If true, <see cref="Name"/> must match the whole accessible name (case-sensitive) instead of a substring,
    /// e.g. to tell "Page 1" from "Page 10". Default false.
    /// </summary>
    public bool Exact { get; init; }

    /// <inheritdoc />
    public override ILocator Resolve(ILocator root) =>
        root.GetByRole(Role, new LocatorGetByRoleOptions { Name = Name, Exact = Exact });
}
