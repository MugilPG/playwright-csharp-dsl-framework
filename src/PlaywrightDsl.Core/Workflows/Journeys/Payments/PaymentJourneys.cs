using System.Text.Json;
using PlaywrightDsl.Core.Dsl;

namespace PlaywrightDsl.Core.Workflows.Journeys.Payments;

/// <summary>
/// API journeys for an order payment lifecycle: create -> authorize -> capture -> refund.
/// Each journey saves what the next one needs (orderId) in the workflow state.
/// Every journey accepts "expectStatus" so the same step can be used for a negative case.
/// </summary>
internal static class Pay
{
    public static string Url(JourneyContext c, string path) => c.Settings.PaymentsApiBaseUrl.TrimEnd('/') + path;
    public static int Status(JsonElement a, int fallback) =>
        a.ValueKind == JsonValueKind.Object && a.TryGetProperty("expectStatus", out var v) ? v.GetInt32() : fallback;
    public static decimal Amount(JsonElement a, decimal fallback) =>
        a.ValueKind == JsonValueKind.Object && a.TryGetProperty("amount", out var v) ? v.GetDecimal() : fallback;
}

public sealed class CreateOrderJourney : IJourney
{
    public string Name => "CreateOrder";
    public async Task RunAsync(JourneyContext ctx, JsonElement args)
    {
        var body = new { amount = Pay.Amount(args, 100m), currency = Args.Str(args, "currency", "INR") };
        var res = await ApiDsl.Request(ctx.Api).Post(Pay.Url(ctx, "/orders"), body).ShouldHaveStatus(Pay.Status(args, 201)).ExecuteAsync();
        if (res.ValueKind == JsonValueKind.Object && res.TryGetProperty("id", out var id)) ctx.Set("orderId", id.GetString()!);
    }
}

public sealed class AuthorizeJourney : IJourney
{
    public string Name => "Authorize";
    public Task RunAsync(JourneyContext ctx, JsonElement args) =>
        ApiDsl.Request(ctx.Api).Post(Pay.Url(ctx, $"/orders/{ctx.Get("orderId")}/authorize"), new { })
            .ShouldHaveStatus(Pay.Status(args, 200)).ExecuteAsync();
}

public sealed class CaptureJourney : IJourney
{
    public string Name => "Capture";
    public Task RunAsync(JourneyContext ctx, JsonElement args) =>
        ApiDsl.Request(ctx.Api).Post(Pay.Url(ctx, $"/orders/{ctx.Get("orderId")}/capture"), new { })
            .ShouldHaveStatus(Pay.Status(args, 200)).ExecuteAsync();
}

public sealed class RefundJourney : IJourney
{
    public string Name => "Refund";
    /// <summary>args.amount omitted = refund everything captured.</summary>
    public async Task RunAsync(JourneyContext ctx, JsonElement args)
    {
        object body = args.ValueKind == JsonValueKind.Object && args.TryGetProperty("amount", out var a) ? new { amount = a.GetDecimal() } : new { };
        await ApiDsl.Request(ctx.Api).Post(Pay.Url(ctx, $"/orders/{ctx.Get("orderId")}/refund"), body)
            .ShouldHaveStatus(Pay.Status(args, 200)).ExecuteAsync();
    }
}

/// <summary>Composite journey: three steps as one reusable block, like a shared business flow.</summary>
public sealed class CreateAndCaptureJourney : IJourney
{
    public string Name => "CreateAndCapture";
    public async Task RunAsync(JourneyContext ctx, JsonElement args)
    {
        await new CreateOrderJourney().RunAsync(ctx, args);
        await new AuthorizeJourney().RunAsync(ctx, default);
        await new CaptureJourney().RunAsync(ctx, default);
    }
}

/// <summary>Reads the order and checks its status. Polls, because real payment systems settle asynchronously.</summary>
public sealed class VerifyOrderStatusJourney : IJourney
{
    public string Name => "VerifyOrderStatus";
    public async Task RunAsync(JourneyContext ctx, JsonElement args)
    {
        var expected = Args.Str(args, "status", "captured");
        var deadline = DateTime.UtcNow.AddSeconds(10);
        string actual = "";
        while (true)
        {
            var res = await ApiDsl.Request(ctx.Api).Get(Pay.Url(ctx, $"/orders/{ctx.Get("orderId")}")).ShouldHaveStatus(200).ExecuteAsync();
            actual = res.GetProperty("status").GetString() ?? "";
            if (actual == expected) return;
            if (DateTime.UtcNow > deadline) throw new Exception($"Order {ctx.Get("orderId")}: expected status '{expected}' but it stayed '{actual}'");
            await Task.Delay(500);
        }
    }
}
