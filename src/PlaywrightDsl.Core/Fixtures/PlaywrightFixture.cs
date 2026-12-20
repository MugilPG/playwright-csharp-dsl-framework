using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using PlaywrightDsl.Core.Config;

namespace PlaywrightDsl.Core.Fixtures;

/// <summary>
/// Base class for tests. The Playwright driver and browser start once and are shared; every test case gets its OWN
/// context, page and API client (instance per test case), so tests can run in parallel without affecting each other.
/// </summary>
[Parallelizable(ParallelScope.All)]
[FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
public abstract class PlaywrightFixture
{
    private static IPlaywright? _pw;
    private static IBrowser? _browser;
    private static readonly SemaphoreSlim Gate = new(1, 1);

    protected IBrowserContext Context { get; private set; } = default!;
    protected IPage Page { get; private set; } = default!;
    protected IAPIRequestContext Api { get; private set; } = default!;
    protected Settings Settings => ConfigLoader.Settings;

    [SetUp]
    public async Task BaseSetUp()
    {
        await EnsureBrowserAsync();
        Context = await _browser!.NewContextAsync(new() { IgnoreHTTPSErrors = Settings.IgnoreHttpsErrors });
        Context.SetDefaultTimeout(Settings.TimeoutMs);
        Page = await Context.NewPageAsync();
        Api = await _pw!.APIRequest.NewContextAsync(new() { BaseURL = Settings.ApiBaseUrl, IgnoreHTTPSErrors = Settings.IgnoreHttpsErrors });
    }

    [TearDown]
    public async Task BaseTearDown()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
        {
            Directory.CreateDirectory("screenshots");
            var name = string.Concat(TestContext.CurrentContext.Test.Name.Select(c => char.IsLetterOrDigit(c) ? c : '_'));
            var path = Path.Combine("screenshots", $"{name}.png");
            try
            {
                await Page.ScreenshotAsync(new() { Path = path, FullPage = true });
                TestContext.AddTestAttachment(Path.GetFullPath(path), "Screenshot on failure");
            }
            catch { /* page may already be closed */ }
        }
        await Api.DisposeAsync();
        await Context.CloseAsync();
    }

    private async Task EnsureBrowserAsync()
    {
        if (_browser is not null) return;
        await Gate.WaitAsync();
        try
        {
            if (_browser is not null) return;
            _pw = await Playwright.CreateAsync();
            var type = Settings.Browser.ToLowerInvariant() switch { "firefox" => _pw.Firefox, "webkit" => _pw.Webkit, _ => _pw.Chromium };
            _browser = await type.LaunchAsync(new() { Headless = Settings.Headless });
        }
        finally { Gate.Release(); }
    }

    /// <summary>Called once after the whole run (see GlobalHooks in the test project).</summary>
    public static async Task DisposeSharedAsync()
    {
        if (_browser is not null) { await _browser.CloseAsync(); _browser = null; }
        _pw?.Dispose(); _pw = null;
    }
}
