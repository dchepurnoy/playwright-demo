using Microsoft.Playwright;

namespace PlaywrightDemo.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;
        private const string _loginPageUrl = "https://www.saucedemo.com/";

        private ILocator UsernameInput => _page.Locator("[data-test='username']");
        private ILocator PasswordInput => _page.Locator("[data-test='password']");
        private ILocator LoginButton => _page.Locator("[data-test='login-button']");
        private ILocator ErrorMessage => _page.Locator("[data-test='error']");

        public LoginPage(IPage page)
        {
            _page = page;
        }

        public async Task GoToAsync ()
        {
            await _page.GotoAsync(_loginPageUrl);
        }

        public async Task LoginAsync (string username, string password)
        {
            await UsernameInput.FillAsync(username);
            await PasswordInput.FillAsync(password);
            await LoginButton.ClickAsync();
        }

        public async Task<string> GetErrorMessageAsync()
        {
            return await ErrorMessage.InnerTextAsync();
        }
    }
}
