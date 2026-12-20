using PlaywrightDsl.Core.Dsl;
using PlaywrightDsl.Core.Fixtures;
using PlaywrightDsl.Core.Pages;

namespace PlaywrightDsl.Tests.UiTests;

[Property("SuiteType", "smoke")]
public class LoginTests : PlaywrightFixture
{
    [Test]
    public Task Login_Valid_ShowsProducts() =>
        UiDsl.On(Page).NavigateTo(Settings.BaseUrl)
            .Fill(LoginPage.User, Settings.Users.Valid).Fill(LoginPage.Password, Settings.Users.DemoPassword).Click(LoginPage.LoginButton)
            .ShouldHaveUrl("inventory").ShouldHaveCount(InventoryPage.Items, 6).ExecuteAsync();

    [Test]
    public Task Login_Negative_LockedUser_ShowsError() =>
        UiDsl.On(Page).NavigateTo(Settings.BaseUrl)
            .Fill(LoginPage.User, Settings.Users.Locked).Fill(LoginPage.Password, Settings.Users.DemoPassword).Click(LoginPage.LoginButton)
            .ShouldSeeText(LoginPage.Error, "locked out").ExecuteAsync();

    [Test]
    public Task Login_Negative_WrongPassword_ShowsError() =>
        UiDsl.On(Page).NavigateTo(Settings.BaseUrl)
            .Fill(LoginPage.User, Settings.Users.Valid).Fill(LoginPage.Password, "wrong").Click(LoginPage.LoginButton)
            .ShouldSeeText(LoginPage.Error, "do not match").ExecuteAsync();
}
