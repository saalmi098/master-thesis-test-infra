using Microsoft.Playwright;

namespace TestInfra.Pom.Attributes;

/// <summary>
/// Base type for locator attributes. 
/// Stores locator instructions, resolves them against a scope.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public abstract class LocatorAttribute : Attribute
{
    /// <summary>
    /// Element may be absent when the page object is created (it may appear or disappear later).
    /// It is not waited for, but the property is always set, so its presence can be asserted at any
    /// time with the retrying assertions, e.g. <c>Expect().ToBeVisibleAsync()</c> or
    /// <c>Expect().Not.ToBeVisibleAsync()</c>. For a nested page object, its required elements are not
    /// waited for either.
    /// </summary>
    public bool Optional { get; init; }

    /// <summary>
    /// Builds the Playwright locator for this attribute, scoped to <paramref name="root"/>.
    /// </summary>
    /// <param name="root">Scope to search in.</param>
    public abstract ILocator Resolve(ILocator root);
}
