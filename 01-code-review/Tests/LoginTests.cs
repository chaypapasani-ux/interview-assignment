
using EcommerceTests.Pages;
using EcommerceTests.Utils;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Text.RegularExpressions;

namespace EcommerceTests.Tests
{
    [TestFixture]
    [Parallelizable(ParallelScope.Self)]
    public class LoginTests : PageTest
    {
        private LoginPage _loginPage;

        [SetUp]
        public async Task Setup()
        {
            _loginPage = new LoginPage(Page);
            await _loginPage.NavigateAsync();
        }

        [Test]
        [Category("Smoke")]
        public async Task Should_Login_With_Valid_Credentials()
        {
            await _loginPage.LoginAsync(
                TestData.ValidEmail,
                TestData.ValidPassword);

            await Expect(Page)
                .ToHaveURLAsync(new Regex(".*/dashboard"));

            var userName = await _loginPage.GetUserNameAsync();

            Assert.That(userName, Is.EqualTo("Test User"));
        }

        [Test]
        [Category("Negative")]
        public async Task Should_Display_Error_For_Invalid_Password()
        {
            await _loginPage.LoginAsync(
                TestData.ValidEmail,
                TestData.InvalidPassword);

            var errorMessage = await _loginPage.GetErrorMessageAsync();

            Assert.That(errorMessage, Does.Contain("Invalid"));
        }

        [Test]
        [Category("Validation")]
        public async Task Should_Show_Validation_Errors_When_Fields_Are_Empty()
        {
            await Page.GetByRole(AriaRole.Button).ClickAsync();

            await Expect(Page.Locator("#email-error"))
                .ToBeVisibleAsync();

            await Expect(Page.Locator("#password-error"))
                .ToBeVisibleAsync();
        }

        [Test]
        [Category("Security")]
        public async Task Should_Reject_Sql_Injection_Attempt()
        {
            await _loginPage.LoginAsync(
                "admin' OR '1'='1",
                "admin' OR '1'='1");

            await Expect(Page)
                .ToHaveURLAsync(new Regex(".*/login"));

            var errorMessage = await _loginPage.GetErrorMessageAsync();

            Assert.That(errorMessage, Is.Not.Null);
        }

        [Test]
        [Category("UX")]
        public async Task Password_Field_Should_Be_Masked()
        {
            var passwordType = await Page
                .Locator("#password")
                .GetAttributeAsync("type");

            Assert.That(passwordType, Is.EqualTo("password"));
        }

        [TearDown]
        public async Task Cleanup()
        {
            await Page.CloseAsync();
        }
    }
}
