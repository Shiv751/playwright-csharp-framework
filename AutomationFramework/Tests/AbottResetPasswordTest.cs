using Allure.Xunit.Attributes;
using AutomationFramework.Helpers;
using AutomationFramework.Utils;
using AutomationFramework.Base;

namespace AutomationFramework.Tests
{
    [AllureOwner("Hashim")]
    public class AbottResetPasswordTest : BaseTest
    {
        [AllureTag("Regression")]
        [AllureFeature("Reset Password")]
        [Fact(DisplayName = "TC-01: Reset Password Test")]
        
        public async Task ResetPasswordTest()
        {
            var resetPasswordPage = new Pages.AbottResetPasswordPage(_page);
            try
            {
                var _user = TestData.GetTestData("resetPassword.username");
                var _password = TestData.GetTestData("resetPassword.password");

                // Navigate to the reset password page
                await resetPasswordPage.NavigateToResetPassword();
                await resetPasswordPage.FillUsernameAndPasswordField(_user, _password);
            }
            catch
            {
                await AllureHelper.AttachScreenshotAndVideo(_page, _browserContext);
                throw;
            }
        }
    }
}