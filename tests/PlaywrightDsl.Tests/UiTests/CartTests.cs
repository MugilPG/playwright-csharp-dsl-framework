using PlaywrightDsl.Core.Dsl;
using PlaywrightDsl.Core.Fixtures;
using PlaywrightDsl.Core.Pages;

namespace PlaywrightDsl.Tests.UiTests;

[Property("SuiteType", "regression")]
public class CartTests : PlaywrightFixture
{
    [Test]
    public Task Cart_AddItem_ShowsBadgeAndRow() =>
        UiDsl.On(Page).NavigateTo(Settings.BaseUrl)
            .Fill(LoginPage.User, Settings.Users.Valid).Fill(LoginPage.Password, Settings.Users.DemoPassword).Click(LoginPage.LoginButton)
            .Click(InventoryPage.AddToCart("sauce-labs-backpack"))
            .ShouldSeeText(InventoryPage.CartBadge, "1")
            .Click(InventoryPage.CartLink).ShouldHaveCount(CartPage.Items, 1).ExecuteAsync();

    [Test]
    public Task Checkout_Missing_FirstName_ShowsError() =>
        UiDsl.On(Page).NavigateTo(Settings.BaseUrl)
            .Fill(LoginPage.User, Settings.Users.Valid).Fill(LoginPage.Password, Settings.Users.DemoPassword).Click(LoginPage.LoginButton)
            .Click(InventoryPage.AddToCart("sauce-labs-backpack")).Click(InventoryPage.CartLink)
            .Click(CartPage.Checkout).Click(CheckoutPage.Continue)
            .ShouldSeeText(CheckoutPage.Error, "First Name is required").ExecuteAsync();
}
