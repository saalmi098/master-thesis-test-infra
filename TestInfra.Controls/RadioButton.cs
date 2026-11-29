using Microsoft.Playwright;
using TestInfra.Controls.Base;

namespace TestInfra.Controls;

/// <summary>
/// One option of a radio group. The located element is the radio input.
/// Assert its state with <c>Expect().ToBeCheckedAsync()</c>.
/// </summary>
/// <param name="locator">Locator of the radio input.</param>
public sealed class RadioButton(ILocator locator) : Control(locator)
{
    /// <summary>
    /// Selects this option; does nothing if it is already selected.
    /// </summary>
    public Task SelectAsync() => Locator.CheckAsync();

    /// <summary>
    /// Returns true if this option is selected.
    /// </summary>
    public Task<bool> IsSelectedAsync() => Locator.IsCheckedAsync();
}
