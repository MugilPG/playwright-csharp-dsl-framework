using System.Text.Json;
using PlaywrightDsl.Core.Dsl;
using PlaywrightDsl.Core.Pages;

namespace PlaywrightDsl.Core.Workflows.Journeys;

internal static class Args
{
    public static string Str(JsonElement a, string key, string fallback) =>
        a.ValueKind == JsonValueKind.Object && a.TryGetProperty(key, out var v) ? v.GetString() ?? fallback : fallback;
    public static string[] List(JsonElement a, string key) =>
        a.ValueKind == JsonValueKind.Object && a.TryGetProperty(key, out var v) ? v.EnumerateArray().Select(x => x.GetString()!).ToArray() : Array.Empty<string>();
}

public sealed class LoginJourney : IJourney
{
    public string Name => "Login";
    public Task RunAsync(JourneyContext ctx, JsonElement args)
    {
        var user = Args.Str(args, "user", ctx.Settings.Users.Valid);
        var pass = Args.Str(args, "password", ctx.Settings.Users.DemoPassword);
        return UiDsl.On(ctx.Page).NavigateTo(ctx.Settings.BaseUrl)
            .Fill(LoginPage.User, user).Fill(LoginPage.Password, pass).Click(LoginPage.LoginButton).ExecuteAsync();
    }
}

public sealed class AddToCartJourney : IJourney
{
    public string Name => "AddToCart";
    public Task RunAsync(JourneyContext ctx, JsonElement args)
    {
        var ui = UiDsl.On(ctx.Page);
        foreach (var slug in Args.List(args, "items")) ui.Click(InventoryPage.AddToCart(slug));
        return ui.ExecuteAsync();
    }
}

public sealed class OpenCartJourney : IJourney
{
    public string Name => "OpenCart";
    public Task RunAsync(JourneyContext ctx, JsonElement args) =>
        UiDsl.On(ctx.Page).Click(InventoryPage.CartLink).ShouldHaveUrl("cart").ExecuteAsync();
}

public sealed class CheckoutJourney : IJourney
{
    public string Name => "Checkout";
    public Task RunAsync(JourneyContext ctx, JsonElement args) =>
        UiDsl.On(ctx.Page).Click(CartPage.Checkout)
            .Fill(CheckoutPage.First, Args.Str(args, "first", "Test"))
            .Fill(CheckoutPage.Last, Args.Str(args, "last", "User"))
            .Fill(CheckoutPage.Zip, Args.Str(args, "zip", "641001"))
            .Click(CheckoutPage.Continue)
            .Click(CheckoutPage.Finish)
            .ExecuteAsync();
}

public sealed class RemoveFromCartJourney : IJourney
{
    public string Name => "RemoveFromCart";
    public Task RunAsync(JourneyContext ctx, JsonElement args)
    {
        var ui = UiDsl.On(ctx.Page);
        foreach (var slug in Args.List(args, "items")) ui.Click(InventoryPage.Remove(slug));
        return ui.ExecuteAsync();
    }
}

public sealed class SortProductsJourney : IJourney
{
    public string Name => "SortProducts";
    /// <summary>args.by: az, za, lohi, hilo (the dropdown option values).</summary>
    public Task RunAsync(JourneyContext ctx, JsonElement args) =>
        UiDsl.On(ctx.Page).Select(InventoryPage.SortDropdown, Args.Str(args, "by", "az")).ExecuteAsync();
}

public sealed class LogoutJourney : IJourney
{
    public string Name => "Logout";
    public Task RunAsync(JourneyContext ctx, JsonElement args) =>
        UiDsl.On(ctx.Page).Click(InventoryPage.MenuButton).Click(InventoryPage.LogoutLink)
            .ShouldBeVisible(LoginPage.LoginButton).ExecuteAsync();
}
