using PlaywrightDsl.Core.Fixtures;
using PlaywrightDsl.Core.Workflows;

namespace PlaywrightDsl.Tests.WorkflowTests;

/// <summary>One NUnit test per workflow spec in Specs/*.json. Add a JSON entry and you get a new test, no C# needed.</summary>
[Property("SuiteType", "regression")]
public class WorkflowTests : PlaywrightFixture
{
    public static IEnumerable<TestCaseData> Specs() =>
        WorkflowSpec.LoadAll(Path.Combine(AppContext.BaseDirectory, "Specs"))
            .Select(s => new TestCaseData(s).SetName("Workflow_" + s.Name.Replace(' ', '_')));

    [TestCaseSource(nameof(Specs))]
    public Task Run(WorkflowSpec spec) => WorkflowRunner.RunAsync(spec, new JourneyContext(Page, Settings, Api));
}
