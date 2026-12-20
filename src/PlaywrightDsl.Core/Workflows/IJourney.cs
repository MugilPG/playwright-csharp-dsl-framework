using System.Text.Json;
using Microsoft.Playwright;
using PlaywrightDsl.Core.Config;

namespace PlaywrightDsl.Core.Workflows;

/// <summary>
/// Everything a journey needs while it runs. State is shared between the steps of ONE workflow:
/// step N saves a value (for example orderId) and step N+1 reads it, or uses it as a {orderId} placeholder in its args.
/// </summary>
public sealed class JourneyContext(IPage page, Settings settings, IAPIRequestContext? api = null)
{
    private readonly Dictionary<string, string> _state = new(StringComparer.OrdinalIgnoreCase);

    public IPage Page { get; } = page;
    public Settings Settings { get; } = settings;
    public IAPIRequestContext Api => api ?? throw new InvalidOperationException("This workflow needs an API client, but none was given.");

    public JourneyContext Set(string key, string value) { _state[key] = value; return this; }
    public string Get(string key) =>
        _state.TryGetValue(key, out var v) ? v : throw new KeyNotFoundException($"Workflow state has no '{key}'. Did an earlier step save it?");

    /// <summary>Replaces {key} placeholders with saved state values.</summary>
    public string Resolve(string text)
    {
        foreach (var (k, v) in _state) text = text.Replace("{" + k + "}", v, StringComparison.OrdinalIgnoreCase);
        return text;
    }
}

/// <summary>A reusable business flow. Journeys are looked up by name from JSON specs.</summary>
public interface IJourney
{
    string Name { get; }
    Task RunAsync(JourneyContext ctx, JsonElement args);
}
