using PlaywrightDsl.Core.Dsl;
using PlaywrightDsl.Core.Fixtures;
using PlaywrightDsl.Core.Pages;

namespace PlaywrightDsl.Tests.Generated;

[Property("SuiteType", "regression")]
public class CheckoutGeneratedTests : PlaywrightFixture
{
    private UiDsl LoginAndOpenCart() =>
        UiDsl.On(Page).NavigateTo(Settings.BaseUrl)
            .Fill(LoginPage.User, Settings.Users.Valid).Fill(LoginPage.Password, Settings.Users.DemoPassword).Click(LoginPage.LoginButton)
            .Click(InventoryPage.AddToCart("sauce-labs-backpack")).Click(InventoryPage.CartLink)
            .ShouldHaveCount(CartPage.Items, 1);

    // TC-1 (AC-2)
    [Test]
    public Task Checkout_Complete_ShowsThankYou() =>
        LoginAndOpenCart().Click(CartPage.Checkout)
            .Fill(CheckoutPage.First, "Asha").Fill(CheckoutPage.Last, "K").Fill(CheckoutPage.Zip, "641001").Click(CheckoutPage.Continue)
            .Click(CheckoutPage.Finish)
            .ShouldSeeText(CheckoutPage.Complete, "Thank you for your order").ExecuteAsync();

    // TC-2 (AC-4)
    [Test]
    public Task Checkout_Summary_ShowsItemSubtotal() =>
        LoginAndOpenCart().Click(CartPage.Checkout)
            .Fill(CheckoutPage.First, "Asha").Fill(CheckoutPage.Last, "K").Fill(CheckoutPage.Zip, "641001").Click(CheckoutPage.Continue)
            .ShouldSeeText(CheckoutPage.Subtotal, "29.99").ExecuteAsync();

    // TC-3 (AC-2)
    [Test]
    public Task Checkout_Negative_MissingLastName_ShowsError() =>
        LoginAndOpenCart().Click(CartPage.Checkout)
            .Fill(CheckoutPage.First, "Asha").Fill(CheckoutPage.Zip, "641001").Click(CheckoutPage.Continue)
            .ShouldSeeText(CheckoutPage.Error, "Last Name is required").ExecuteAsync();

    // TC-4 (AC-2)
    [Test]
    public Task Checkout_Negative_MissingPostalCode_ShowsError() =>
        LoginAndOpenCart().Click(CartPage.Checkout)
            .Fill(CheckoutPage.First, "Asha").Fill(CheckoutPage.Last, "K").Click(CheckoutPage.Continue)
            .ShouldSeeText(CheckoutPage.Error, "Postal Code is required").ExecuteAsync();
}
