using TestInfra.Core;
using TestInfra.Pom.PageObjects;

namespace TestInfra.Pom;

/// <summary>
/// Base class for tests that start on one page. Before each test it opens <see cref="PageUrl"/> and creates the
/// page object <typeparamref name="TPage"/> for it, so the test starts with a ready <see cref="Model"/>.
/// Lives in TestInfra.Pom (not Core) because it needs the page-object factory.
/// </summary>
/// <typeparam name="TPage">Page object of the start page; needs a public constructor taking an IPage.</typeparam>
public abstract class PageTestBase<TPage> : TestBase where TPage : PageObject
{
    private TPage? _model;

    /// <summary>
    /// URL of the start page, relative to the configured <c>BaseUrl</c> (e.g. <c>"/"</c> or <c>"/login"</c>).
    /// </summary>
    protected abstract string PageUrl { get; }

    /// <summary>
    /// Page object of the start page, created before the test runs.
    /// </summary>
    protected TPage Model => _model
        ?? throw new InvalidOperationException("Model is only available after InitializeAsync.");

    /// <summary>
    /// Starts the browser session (see <see cref="TestBase"/>), opens <see cref="PageUrl"/> and creates <see cref="Model"/>.
    /// </summary>
    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        await Page.GotoAsync(PageUrl);
        _model = await PageObjectFactory.CreateAsync<TPage>(Page);
    }
}
