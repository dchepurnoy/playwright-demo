using Microsoft.Playwright.NUnit;
using PlaywrightDemo.Pages;
using System.Text.RegularExpressions;


namespace PlaywrightDemo.Tests
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class LoginTests : PageTest
    {
        private LoginPage _loginPage = null!;


        [SetUp]
        public async Task SetUp()
        {
            _loginPage = new LoginPage(Page);
            await _loginPage.GoToAsync();
        }

        [TestCase("standard_user", "secret_sauce", "", true, TestName = "SuccessfulLogin_OpenApp")]
        [TestCase("standard_user", "invalid_password", "Username and password do not match any user", false, TestName = "InvalidPassword_ShowsError")]
        [TestCase("locked_out_user", "secret_sauce", "Sorry, this user has been locked out.", false, TestName = "LockedOutUser_ShowsError")]
        [TestCase("", "secret_sauce", "Username is required", false, TestName = "EmptyUsername_ShowsError")]
        [TestCase("standard_user", "", "Password is required", false, TestName = "EmptyPassword_ShowsError")]
        public async Task LoginTest(string username, string password, string expectedError, bool shouldSucceed)
        {
            await _loginPage.LoginAsync(username, password);

            if (shouldSucceed)
            {
                await Expect(Page).ToHaveURLAsync(new Regex(".*inventory.*"));
            }
            else
            {
                var error = await _loginPage.GetErrorMessageAsync();
                Assert.That(error, Does.Contain(expectedError));
            }
        }
    }
}
