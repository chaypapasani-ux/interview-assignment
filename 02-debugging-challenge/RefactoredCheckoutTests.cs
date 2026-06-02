
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace EcommerceTests.Integration
{
    [TestFixture]
    public class CheckoutTests : PageTest
    {
        [Test]
        public async Task TestCheckoutProcessWithDiscount()
        {
            await Page.GotoAsync(
                "https://staging.example-shop.com/products/laptop-pro");

            await Page.Locator("#add-to-cart").ClickAsync();

            await Expect(Page.Locator(".cart-count"))
                .ToContainTextAsync("1");

            await Page.GotoAsync(
                "https://staging.example-shop.com/cart");

            decimal originalPrice = decimal.Parse(
                (await Page.Locator(".cart-total").TextContentAsync())!
                    .Replace("$", "")
                    .Replace(",", "")
                    .Trim());

            await Page.Locator("#checkout-button").ClickAsync();

            await Page.Locator("#first-name").FillAsync("John");
            await Page.Locator("#last-name").FillAsync("Smith");
            await Page.Locator("#email")
                .FillAsync("john.smith@example.com");

            await Page.Locator("#address")
                .FillAsync("123 Main Street");

            await Page.Locator("#city")
                .FillAsync("New York");

            await Page.Locator("#postal-code")
                .FillAsync("10001");

            var discountInput = Page.Locator("#discount-code");

            await discountInput.FillAsync("SAVE20");

            var applyBtn = Page.Locator("#apply-discount");

            await Page.RunAndWaitForResponseAsync(
                async () =>
                {
                    await applyBtn.ClickAsync();
                },
                response =>
                    response.Url.Contains("/pricing/calculate")
                    && response.Status == 200
            );

            await Expect(Page.Locator(".discount-applied"))
                .ToBeVisibleAsync(new()
                {
                    Timeout = 10000
                });

            decimal finalPrice = decimal.Parse(
                (await Page.Locator(".final-price").TextContentAsync())!
                    .Replace("$", "")
                    .Replace(",", "")
                    .Trim());

            decimal expectedPrice =
                Math.Round(originalPrice * 0.8m, 0);

            Assert.That(
                finalPrice,
                Is.EqualTo(expectedPrice).Within(1));

            await Page.Locator("#payment-method-card")
                .ClickAsync();

            await Page.Locator("#card-number")
                .FillAsync("4111111111111111");

            await Page.Locator("#card-expiry")
                .FillAsync("12/25");

            await Page.Locator("#card-cvc")
                .FillAsync("123");

            await Page.Locator("#place-order")
                .ClickAsync();

            await Page.WaitForURLAsync(
                "**/order-confirmation");

            await Expect(Page.Locator(".success-message"))
                .ToContainTextAsync(
                    "Thank you for your order");
        }
    }
}
