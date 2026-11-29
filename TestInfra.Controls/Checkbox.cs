using Microsoft.Playwright;
using TestInfra.Controls.Base;

namespace TestInfra.Controls;

/// <summary>
/// A checkbox or on/off switch. The located element is the checkbox input.
/// Assert its state with <c>Expect().ToBeCheckedAsync()</c> / <c>Expect().Not.ToBeCheckedAsync()</c>.
/// </summary>
/// <param name="locator">Locator of the checkbox input.</param>
public sealed class Checkbox(ILocator locator) : Control(locator)
{
    /// <summary>
    /// Checks the box (switches it on); does nothing if it is already checked.
    /// </summary>
    public Task CheckAsync() => Locator.CheckAsync();

    /// <summary>
    /// Unchecks the box (switches it off); does nothing if it is already unchecked.
    /// </summary>
    public Task UncheckAsync() => Locator.UncheckAsync();

    /// <summary>
    /// Returns true if the box is checked.
    /// </summary>
    public Task<bool> IsCheckedAsync() => Locator.IsCheckedAsync();
}
