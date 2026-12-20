using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace PlaywrightDsl.Core.Dsl;

/// <summary>Fluent UI steps. Steps are queued and run in order by ExecuteAsync; a failure names the step.</summary>
public sealed class UiDsl
{
    private readonly IPage _page;
    private readonly List<(string Name, Func<Task> Run)> _steps = new();
    private UiDsl(IPage page) => _page = page;

    public static UiDsl On(IPage page) => new(page);
    private UiDsl Add(string name, Func<Task> run) { _steps.Add((name, run)); return this; }

    public UiDsl NavigateTo(string url) => Add($"navigate {url}", () => _page.GotoAsync(url));
    public UiDsl Fill(string selector, string text) => Add($"fill {selector}", () => _page.Locator(selector).FillAsync(text));
    public UiDsl Click(string selector) => Add($"click {selector}", () => _page.Locator(selector).ClickAsync());
    public UiDsl Select(string selector, string value) => Add($"select {selector}={value}", () => _page.Locator(selector).SelectOptionAsync(value));
    public UiDsl InFrame(string frameSelector, Action<FrameDsl> configure)
    {
        var frame = new FrameDsl(_page.FrameLocator(frameSelector));
        configure(frame);
        foreach (var s in frame.Steps) _steps.Add(s);
        return this;
    }
    public UiDsl ShouldBeVisible(string selector) => Add($"expect visible {selector}", () => Assertions.Expect(_page.Locator(selector)).ToBeVisibleAsync());
    public UiDsl ShouldSeeText(string selector, string text) => Add($"expect text {selector}", () => Assertions.Expect(_page.Locator(selector)).ToContainTextAsync(text));
    public UiDsl ShouldHaveCount(string selector, int count) => Add($"expect count {selector}={count}", () => Assertions.Expect(_page.Locator(selector)).ToHaveCountAsync(count));
    public UiDsl ShouldHaveUrl(string part) => Add($"expect url ~ {part}", () => Assertions.Expect(_page).ToHaveURLAsync(new Regex(Regex.Escape(part))));
    public UiDsl Wait(string selector) => Add($"wait {selector}", () => _page.Locator(selector).WaitForAsync());

    public async Task ExecuteAsync()
    {
        foreach (var (name, run) in _steps)
        {
            try { await run(); }
            catch (Exception e) { throw new StepFailedException($"UI step failed: {name}\n{e.Message}", e); }
        }
    }
}

/// <summary>Steps that run inside an iframe (for example an embedded form).</summary>
public sealed class FrameDsl
{
    private readonly IFrameLocator _frame;
    internal List<(string Name, Func<Task> Run)> Steps { get; } = new();
    internal FrameDsl(IFrameLocator frame) => _frame = frame;

    public FrameDsl Fill(string selector, string text) { Steps.Add(($"frame fill {selector}", () => _frame.Locator(selector).FillAsync(text))); return this; }
    public FrameDsl Click(string selector) { Steps.Add(($"frame click {selector}", () => _frame.Locator(selector).ClickAsync())); return this; }
    public FrameDsl ShouldSeeText(string selector, string text) { Steps.Add(($"frame text {selector}", () => Assertions.Expect(_frame.Locator(selector)).ToContainTextAsync(text))); return this; }
}

public sealed class StepFailedException(string message, Exception inner) : Exception(message, inner);
