using Microsoft.Playwright;
using TestInfra.Controls.Base;
using TestInfra.Core;

namespace TestInfra.Controls;

/// <summary>
/// A MudBlazor dropdown (MudSelect). The located element is a container (div) around the select; the options open
/// in a popover elsewhere in the page and are identified by their own test id.
/// </summary>
/// <param name="locator">Locator of the container around the select.</param>
public sealed class Select(ILocator locator) : Control(locator)
{
    /// <summary>
    /// Element showing the selected option's text. (MudSelect's input holds the raw value, e.g. an enum name,
    /// not the displayed text.)
    /// </summary>
    private ILocator SelectedTextElement => Locator.Locator("div.mud-input-slot.mud-select-input").First;

    /// <summary>
    /// Opens the dropdown and picks the option with the given test id.
    /// </summary>
    /// <param name="optionTestId">Value of the option's data-testid attribute.</param>
    public async Task SelectAsync(string optionTestId)
    {
        await Locator.ClickAsync();
        await Locator.Page.GetByTestId(optionTestId).ClickAsync();
    }

    /// <summary>
    /// Returns the displayed text of the selected option (empty if nothing is selected).
    /// </summary>
    public async Task<string> SelectedTextAsync() => (await SelectedTextElement.TextContentAsync())?.Trim() ?? string.Empty;

    /// <summary>
    /// Starts an assertion chain on the displayed text of the selected option.
    /// Usage: <c>select.ExpectSelectedText().ToHaveTextAsync("Price: high to low")</c>.
    /// </summary>
    public ILocatorAssertions ExpectSelectedText() => SelectedTextElement.Expect();
}
