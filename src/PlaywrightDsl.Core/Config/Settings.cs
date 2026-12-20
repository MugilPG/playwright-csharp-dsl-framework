namespace PlaywrightDsl.Core.Config;

public sealed class Settings
{
    public string BaseUrl { get; set; } = "";
    public string ApiBaseUrl { get; set; } = "";
    /// <summary>Payments demo API. Empty = the tests start the built-in mock server and fill this in.</summary>
    public string PaymentsApiBaseUrl { get; set; } = "";
    public string Browser { get; set; } = "chromium";
    public bool Headless { get; set; } = true;
    public int TimeoutMs { get; set; } = 30000;
    public bool IgnoreHttpsErrors { get; set; }
    public UsersSection Users { get; set; } = new();

    public sealed class UsersSection
    {
        public string Valid { get; set; } = "";
        public string Locked { get; set; } = "";
        public string DemoPassword { get; set; } = "";
    }
}
