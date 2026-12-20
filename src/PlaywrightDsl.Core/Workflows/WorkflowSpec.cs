using System.Text.Json;

namespace PlaywrightDsl.Core.Workflows;

public sealed class WorkflowSpec
{
    public string Name { get; set; } = "";
    public List<StepSpec> Steps { get; set; } = new();
    public ExpectSpec? Expect { get; set; }

    public sealed class StepSpec
    {
        public string Journey { get; set; } = "";
        public JsonElement Args { get; set; }
    }
    public sealed class ExpectSpec
    {
        public string? Selector { get; set; }
        public string? Text { get; set; }
        public string? UrlContains { get; set; }
        public int? Count { get; set; }
    }

    private static readonly JsonSerializerOptions Opts = new() { PropertyNameCaseInsensitive = true };

    public static IEnumerable<WorkflowSpec> LoadAll(string folder) =>
        Directory.GetFiles(folder, "*.json").OrderBy(f => f)
            .SelectMany(f => JsonSerializer.Deserialize<List<WorkflowSpec>>(File.ReadAllText(f), Opts) ?? new());

    public override string ToString() => Name;
}
