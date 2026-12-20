using PlaywrightDsl.Core.Config;
using PlaywrightDsl.Core.Fixtures;
using PlaywrightDsl.Tests.Support;

[SetUpFixture]
public class GlobalHooks
{
    private MockPaymentsApi? _payments;

    [OneTimeSetUp]
    public void BeforeAll()
    {
        // No PaymentsApiBaseUrl configured: run the payment workflows against the built-in mock.
        if (string.IsNullOrEmpty(ConfigLoader.Settings.PaymentsApiBaseUrl))
        {
            _payments = new MockPaymentsApi();
            ConfigLoader.Settings.PaymentsApiBaseUrl = _payments.Url;
        }
    }

    [OneTimeTearDown]
    public async Task AfterAll()
    {
        await PlaywrightFixture.DisposeSharedAsync();
        _payments?.Dispose();
    }
}
