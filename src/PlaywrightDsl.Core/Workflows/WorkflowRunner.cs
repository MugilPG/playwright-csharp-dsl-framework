using PlaywrightDsl.Core.Dsl;

namespace PlaywrightDsl.Core.Workflows;

/// <summary>Runs a spec: each step's journey in order, then the final expectation.</summary>
public static class WorkflowRunner
{
    public static async Task RunAsync(WorkflowSpec spec, JourneyContext ctx)
    {
        foreach (var step in spec.Steps)
        {
            try
            {
                // Placeholders such as {orderId} are filled from what earlier steps saved.
                var args = step.Args.ValueKind == System.Text.Json.JsonValueKind.Object
                    ? System.Text.Json.JsonDocument.Parse(ctx.Resolve(step.Args.GetRawText())).RootElement : step.Args;
                await JourneyRegistry.Get(step.Journey).RunAsync(ctx, args);
            }
            catch (Exception e) { throw new Exception($"Journey '{step.Journey}' failed in workflow '{spec.Name}': {e.Message}", e); }
        }
        if (spec.Expect is { } x)
        {
            var ui = UiDsl.On(ctx.Page);
            if (x.UrlContains is not null) ui.ShouldHaveUrl(x.UrlContains);
            if (x.Selector is not null && x.Text is not null) ui.ShouldSeeText(x.Selector, x.Text);
            if (x.Selector is not null && x.Count is not null) ui.ShouldHaveCount(x.Selector, x.Count.Value);
            await ui.ExecuteAsync();
        }
    }
}
