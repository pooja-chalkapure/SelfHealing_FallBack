using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using BookStoreWebAutomation.PageMethods;
using BookStoreWebAutomation.Report;
using NUnit.Framework.Legacy;
using BookStoreWebAutomation.Utils;
using BookStoreWebAutomation.Models;

namespace BookStoreWebAutomation.TestCases
{
    [TestFixture]
    class LoginTest : ReportListener
    {
        LoginPage loginPage;

    [Test]
    [Category("Login")]
    public void LoginTest_validLogin()
    {
            var testData = JsonHelper.ReadJson<LoginTestData>("loginData.json");

            loginPage = new LoginPage(GetDriver());
            loginPage.goToPage();
            GenericHelper.Wait(4);
            loginPage.scrollUntillBookStoreAppClickable();
            loginPage.goToBookStoreApp();
            GenericHelper.Wait(3);
            loginPage.scrollUntillLoginBtnClickable();
            GenericHelper.Wait(3);
            loginPage.goToLoginMenu();
            GenericHelper.Wait(3);
            loginPage.enterUserName(testData.validLogin.username);
            loginPage.enterPassword(testData.validLogin.password);

            loginPage.clickLoginBtn();
            GenericHelper.Wait(3);
            ClassicAssert.IsTrue(loginPage.verifyDashboard());
            loginPage.closeBrowser();
        }
    [Test]
        [Category("Smoke")]
        public void LoginTest_invalidLogin()
        {
            var testData = JsonHelper.ReadJson<LoginTestData>("loginData.json");

            loginPage = new LoginPage(GetDriver());
            loginPage.goToPage();
            GenericHelper.Wait(3);
            loginPage.scrollUntillBookStoreAppClickable();
            loginPage.goToBookStoreApp();
            GenericHelper.Wait(3);
            loginPage.scrollUntillLoginBtnClickable();
            loginPage.goToLoginMenu();
            GenericHelper.Wait(3);
            loginPage.enterUserName(testData.invalidLogin.username);
            loginPage.enterPassword(testData.invalidLogin.password);

            loginPage.clickLoginBtn();
            GenericHelper.Wait(3);
            ClassicAssert.IsFalse(loginPage.verifyDashboard());
            loginPage.closeBrowser();

        }
    }
}
