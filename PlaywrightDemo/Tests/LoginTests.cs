using Microsoft.Playwright.NUnit;
using PlaywrightDemo.Pages;
using System.Text.RegularExpressions;


namespace PlaywrightDemo.Tests
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class LoginTests : PageTest
    {
        private LoginPage _loginPage = null;


        [SetUp]
        public async Task SetUp()
        {
            _loginPage = new LoginPage(Page);
            await _loginPage.GoToAsync();
        }

        [Test]
        public async Task SuccessfulLogin()
        {
            var username = "tomsmith";
            var password = "SuperSecretPassword!";
            await _loginPage.LoginAsync(username, password);
            await Expect(Page).ToHaveURLAsync(new Regex(".*secure.*"));
        }

        [Test]
        public async Task InvalidPassword_ShowsError()
        {
            var username = "tomsmith";
            var password = "wrongPassword";
            await _loginPage.LoginAsync(username, password);
            var error = await _loginPage.GetErrorMessageAsync();
            Assert.That(error, Does.Contain("Your password is invalid!"));
            
        }
    }
}
