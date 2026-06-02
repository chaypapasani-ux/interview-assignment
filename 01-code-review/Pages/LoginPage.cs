
using Microsoft.Playwright;

namespace EcommerceTests.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;

        public LoginPage(IPage page)
        {
            _page = page;
        }

        private ILocator EmailInput => _page.Locator("#email");
        private ILocator PasswordInput => _page.Locator("#password");
        private ILocator LoginButton => _page.GetByRole(AriaRole.Button);
        private ILocator ErrorMessage => _page.Locator(".error-message");
        private ILocator UserName => _page.Locator(".user-name");

        public async Task NavigateAsync()
        {
            await _page.GotoAsync("https://example-shop.com/login");
        }

        public async Task LoginAsync(string email, string password)
        {
            await EmailInput.FillAsync(email);
            await PasswordInput.FillAsync(password);

            await LoginButton.ClickAsync();

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task<string?> GetErrorMessageAsync()
        {
            return await ErrorMessage.TextContentAsync();
        }

        public async Task<string?> GetUserNameAsync()
        {
            return await UserName.TextContentAsync();
        }
    }
}
