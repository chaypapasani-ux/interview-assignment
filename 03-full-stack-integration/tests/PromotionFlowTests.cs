
using System.Text.Json;
using EcommerceTests.Helpers;
using EcommerceTests.PageObjects;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace EcommerceTests.Tests
{
    [TestFixture]
    public class PromotionFlowTests : PageTest
    {
        private ApiClient _apiClient;
        private DatabaseHelper _databaseHelper;
        private CheckoutPage _checkoutPage;
        private HttpClient _httpClient;

        [SetUp]
        public async Task Setup()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:3000")
            };

            _apiClient = new ApiClient(_httpClient);
            _databaseHelper = new DatabaseHelper();
            _checkoutPage = new CheckoutPage(Page);

            await _apiClient.ResetAsync();
        }

        [Test]
        public async Task TestFullPromotionFlowHappyPath()
        {
            var promoCode = $"SPRING25_{Guid.NewGuid():N}";

            var promotion = new
            {
                code = promoCode,
                discountType = "PERCENTAGE",
                discountValue = 25,
                category = "ELECTRONICS",
                maxUses = 10,
                validFrom = DateTime.UtcNow.AddMinutes(-5),
                validUntil = DateTime.UtcNow.AddDays(1)
            };

            JsonElement response =
                await _apiClient.CreatePromotionAsync(promotion);

            string promotionId =
                response.GetProperty("promotionId").GetString()!;

            await _checkoutPage.NavigateAsync();

            decimal originalPrice =
                await _checkoutPage.GetOriginalPriceAsync();

            await _checkoutPage.ApplyPromoCodeAsync(promoCode);

            decimal discountAmount =
                await _checkoutPage.GetDiscountAmountAsync();

            decimal finalPrice =
                await _checkoutPage.GetFinalPriceAsync();

            Assert.That(finalPrice,
                Is.EqualTo(originalPrice - discountAmount).Within(1));

            await _checkoutPage.PlaceOrderAsync();

            var order =
                await _databaseHelper.GetOrderById("latest");

            Assert.IsNotNull(order);

            await _apiClient.DeletePromotionAsync(promotionId);
        }

        [Test]
        public async Task TestInvalidPromoCode()
        {
            await _checkoutPage.NavigateAsync();

            await _checkoutPage.ApplyPromoCodeAsync("INVALIDCODE");

            Assert.IsTrue(
                await _checkoutPage.IsErrorDisplayedAsync());

            var error =
                await _checkoutPage.GetErrorMessageAsync();

            Assert.That(error,
                Does.Contain("Invalid"));
        }

        [Test]
        public async Task TestExpiredPromoCode()
        {
            var promoCode = $"EXPIRED_{Guid.NewGuid():N}";

            var promotion = new
            {
                code = promoCode,
                discountType = "PERCENTAGE",
                discountValue = 20,
                category = "ELECTRONICS",
                maxUses = 1,
                validFrom = DateTime.UtcNow.AddDays(-2),
                validUntil = DateTime.UtcNow.AddDays(-1)
            };

            await _apiClient.CreatePromotionAsync(promotion);

            await _checkoutPage.NavigateAsync();

            await _checkoutPage.ApplyPromoCodeAsync(promoCode);

            var error =
                await _checkoutPage.GetErrorMessageAsync();

            Assert.That(error,
                Does.Contain("expired"));
        }

        [Test]
        public async Task TestWrongCategoryPromo()
        {
            var promoCode = $"BOOKS10_{Guid.NewGuid():N}";

            var promotion = new
            {
                code = promoCode,
                discountType = "PERCENTAGE",
                discountValue = 10,
                category = "BOOKS",
                maxUses = 5,
                validFrom = DateTime.UtcNow.AddMinutes(-5),
                validUntil = DateTime.UtcNow.AddDays(1)
            };

            await _apiClient.CreatePromotionAsync(promotion);

            await _checkoutPage.NavigateAsync();

            await _checkoutPage.ApplyPromoCodeAsync(promoCode);

            var error =
                await _checkoutPage.GetErrorMessageAsync();

            Assert.That(error,
                Does.Contain("not applicable"));
        }

        [TearDown]
        public async Task Cleanup()
        {
            await _apiClient.ResetAsync();

            _httpClient.Dispose();
        }
    }
}
