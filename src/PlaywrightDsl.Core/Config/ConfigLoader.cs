using Microsoft.Extensions.Configuration;

namespace PlaywrightDsl.Core.Config;

/// <summary>Layered settings: appsettings.json, then appsettings.{ENV}.json, then environment variables (last wins).</summary>
public static class ConfigLoader
{
    private static readonly Lazy<Settings> Cached = new(Load);
    public static Settings Settings => Cached.Value;
    public static string EnvName => Environment.GetEnvironmentVariable("ENV")?.ToLowerInvariant() ?? "dev";

    private static Settings Load()
    {
        var dir = Path.Combine(AppContext.BaseDirectory, "config");
        var cfg = new ConfigurationBuilder()
            .SetBasePath(dir)
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile($"appsettings.{EnvName}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();
        return cfg.Get<Settings>() ?? new Settings();
    }
}
