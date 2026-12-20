namespace PlaywrightDsl.Core.Pages;

/// <summary>Page objects: selectors only, no logic. Journeys and tests use them through the DSL.</summary>
public static class LoginPage
{
    public const string User = "#user-name";
    public const string Password = "#password";
    public const string LoginButton = "#login-button";
    public const string Error = "[data-test=error]";
}

public static class InventoryPage
{
    public const string Items = ".inventory_item";
    public const string Title = ".title";
    public const string CartLink = ".shopping_cart_link";
    public const string CartBadge = ".shopping_cart_badge";
    public const string SortDropdown = "[data-test=product-sort-container]";
    public const string FirstPrice = ".inventory_item:first-child .inventory_item_price";
    public const string MenuButton = "#react-burger-menu-btn";
    public const string LogoutLink = "#logout_sidebar_link";
    public static string AddToCart(string slug) => $"#add-to-cart-{slug}";
    public static string Remove(string slug) => $"#remove-{slug}";
}

public static class CartPage
{
    public const string Items = ".cart_item";
    public const string Checkout = "#checkout";
}

public static class CheckoutPage
{
    public const string First = "#first-name";
    public const string Last = "#last-name";
    public const string Zip = "#postal-code";
    public const string Continue = "#continue";
    public const string Finish = "#finish";
    public const string Subtotal = ".summary_subtotal_label";
    public const string Complete = ".complete-header";
    public const string Error = "[data-test=error]";
}
