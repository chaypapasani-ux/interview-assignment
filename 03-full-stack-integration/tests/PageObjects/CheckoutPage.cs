
using Microsoft.Playwright;
using NUnit.Framework;

namespace EcommerceTests.PageObjects
{
    public class CheckoutPage
    {
        private readonly IPage _page;

        public CheckoutPage(IPage page)
        {
            _page = page;
        }

        public async Task NavigateAsync()
        {
            await _page.GotoAsync("http://localhost:8080");
        }

        public async Task ApplyPromoCodeAsync(string code)
        {
            await _page.Locator("#promo-code").FillAsync(code);

            await _page.Locator("#apply-promo").ClickAsync();

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task<decimal> GetOriginalPriceAsync()
        {
            var value = await _page.Locator("#original-price")
                .TextContentAsync();

            return ParsePrice(value!);
        }

        public async Task<decimal> GetDiscountAmountAsync()
        {
            var value = await _page.Locator("#discount-amount")
                .TextContentAsync();

            return ParsePrice(value!);
        }

        public async Task<decimal> GetFinalPriceAsync()
        {
            var value = await _page.Locator("#final-price")
                .TextContentAsync();

            return ParsePrice(value!);
        }

        public async Task VerifyDiscountApplied(decimal expectedDiscount)
        {
            var actualDiscount = await GetDiscountAmountAsync();

            Assert.That(actualDiscount,
                Is.EqualTo(expectedDiscount).Within(1));
        }

        public async Task PlaceOrderAsync()
        {
            await _page.Locator("#place-order").ClickAsync();

            await _page.WaitForURLAsync("**/confirmation");
        }

        public async Task<bool> IsErrorDisplayedAsync()
        {
            return await _page.Locator(".error-message")
                .IsVisibleAsync();
        }

        public async Task<string> GetErrorMessageAsync()
        {
            return await _page.Locator(".error-message")
                .TextContentAsync() ?? string.Empty;
        }

        private decimal ParsePrice(string value)
        {
            return decimal.Parse(
                value.Replace("$", "")
                     .Replace(",", "")
                     .Trim());
        }
    }
}
