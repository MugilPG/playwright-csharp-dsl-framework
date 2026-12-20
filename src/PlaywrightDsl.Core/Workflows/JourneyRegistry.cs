namespace PlaywrightDsl.Core.Workflows;

/// <summary>Finds every IJourney in this assembly and returns it by name.</summary>
public static class JourneyRegistry
{
    private static readonly Dictionary<string, IJourney> Map = typeof(IJourney).Assembly.GetTypes()
        .Where(t => typeof(IJourney).IsAssignableFrom(t) && t is { IsAbstract: false, IsInterface: false })
        .Select(t => (IJourney)Activator.CreateInstance(t)!)
        .ToDictionary(j => j.Name, StringComparer.OrdinalIgnoreCase);

    public static IJourney Get(string name) =>
        Map.TryGetValue(name, out var j) ? j : throw new KeyNotFoundException($"No journey named '{name}'. Known: {string.Join(", ", Map.Keys)}");

    public static IEnumerable<string> Names => Map.Keys;
}
