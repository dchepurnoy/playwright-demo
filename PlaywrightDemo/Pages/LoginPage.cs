using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace PlaywrightDemo.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;

        private ILocator UsernameInput => _page.Locator("#username");
        private ILocator PasswordInput => _page.Locator("#password");
        private ILocator LoginButton => _page.Locator("button[type='submit']");
        private ILocator ErrorMessage => _page.Locator("*[id='flash']");

        public LoginPage(IPage page)
        {
            _page = page;
        }

        public async Task GoToAsync ()
        {
            await _page.GotoAsync("https://the-internet.herokuapp.com/login");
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
