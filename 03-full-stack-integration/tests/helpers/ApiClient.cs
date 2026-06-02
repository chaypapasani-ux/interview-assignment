
using System.Net.Http.Json;
using System.Text.Json;

namespace EcommerceTests.Helpers
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;

        public ApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<JsonElement> CreatePromotionAsync(object payload)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/admin/promotions",
                payload);

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<JsonElement>();
        }

        public async Task<JsonElement> GetPromotionAsync(string promotionId)
        {
            var response = await _httpClient.GetAsync(
                $"/admin/promotions/{promotionId}");

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<JsonElement>();
        }

        public async Task DeletePromotionAsync(string promotionId)
        {
            var response = await _httpClient.DeleteAsync(
                $"/admin/promotions/{promotionId}");

            response.EnsureSuccessStatusCode();
        }

        public async Task ResetAsync()
        {
            await _httpClient.PostAsync("/admin/reset", null);
        }
    }
}
