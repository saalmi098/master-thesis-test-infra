using Microsoft.Playwright;
using TestInfra.Controls.Base;

namespace TestInfra.Controls;

/// <summary>
/// A single-line text input.
/// </summary>
/// <param name="locator">Locator of the element this control wraps.</param>
public sealed class TextInput(ILocator locator) : Control(locator)
{
    /// <summary>
    /// Replaces the input's content with <paramref name="value"/>.
    /// </summary>
    /// <param name="value">Text to enter.</param>
    public Task FillAsync(string value) => Locator.FillAsync(value);

    /// <summary>
    /// Returns the input's current value.
    /// </summary>
    public Task<string> ValueAsync() => Locator.InputValueAsync();

    /// <summary>
    /// The validation (or helper) message shown below the input, e.g. "Enter a city.".
    /// Assert it with <c>ValidationMessage.Expect().ToHaveTextAsync(...)</c>.
    /// </summary>
    public Label ValidationMessage => new(Locator
        .Locator("xpath=ancestor::div[contains(concat(' ', normalize-space(@class), ' '), ' mud-input-control ')][1]")
        .Locator(".mud-input-helper-text"));
}
