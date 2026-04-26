using AventStack.ExtentReports.Model;
using BookStoreWebAutomation.Core;
using BookStoreWebAutomation.Utils;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStoreWebAutomation.PageMethods
{
    public class LoginPage : BasePage
    {
        //private IWebDriver driver;
        public LoginPage(IWebDriver driver) : base(driver) { }

        private SmartElement bookstore_app => new SmartElement
        {
            Name = "Book Store App",
            PrimaryLocator = By.XPath("//a[@href='/books']//h5"),
            FallbackLocators = new List<By>
    {
        By.XPath("//h5[text()='Book Store Application']"),
        By.CssSelector("a[href='/books'] h5")
    },
            ExpectedText = "Book Store",
            TagName = "h5"
        };
        private SmartElement userName => new SmartElement
        {
            Name = "Username Field",
            PrimaryLocator = By.Id("wrong-id"),//enter wrong userName to verify fallback logic
            TagName = "input"
        };
        private SmartElement password => new SmartElement
        {
            Name = "Password Field",
            PrimaryLocator = By.Id("password"),
            TagName = "input"
        };
        private SmartElement loginBtn => new SmartElement
        {
            Name = "Login Button",
            PrimaryLocator = By.Id("login"),
            FallbackLocators = new List<By>
            {
                By.XPath("//button[text()='Login']"),
                By.CssSelector("button[type='submit']")
            },
            ExpectedText = "Login",
            TagName = "button"
        };
        private SmartElement menuDashboard => new SmartElement
        {
            Name = "User Dashboard Label",
            PrimaryLocator = By.Id("userName-value"),
            FallbackLocators = new List<By>
    {
        By.XPath("//label[contains(@id,'userName')]"),
        By.XPath("//label[contains(text(),'pooja')]")
    },
            ExpectedText = "pooja",
            TagName = "label"
        };



        public void goToPage()
        {
            String url = ConfigManager.Instance.Get("url");
            driver.RawDriver.Navigate().GoToUrl(url);
            Report.ExtentTestManager.logger("Launch Web Application");
        }
        public void scrollUntillBookStoreAppClickable()
        {
            //GenericHelper.ScrollIntoView(driver, bookstore_app);
            GenericHelper.ScrollToBottom(driver);
            Report.ExtentTestManager.logger("Scroll untill Book Store App is Clickable");
        }
        public void goToBookStoreApp()
        {
            // GenericHelper.WaitForElementClickable(driver, bookstore_app, 20);
            GenericHelper.Click(driver, bookstore_app);
            Report.ExtentTestManager.logger("Clicked on Book Store App");
        }
        public void scrollUntillLoginBtnClickable()
        {
            //GenericHelper.ScrollIntoView(driver, loginBtn);
            GenericHelper.ScrollToTop(driver);
            Report.ExtentTestManager.logger("Scroll untill Login Button is Clickable");
        }
        public void goToLoginMenu()
        {
            GenericHelper.Click(driver, loginBtn);
            Report.ExtentTestManager.logger("Clicked on Login Option");
        }
        public void enterUserName(string text)
        {
            GenericHelper.EnterText(driver, userName, text);
            Report.ExtentTestManager.logger("Enter UserName");
        }
        public void enterPassword(string text)
        {
            GenericHelper.EnterText(driver, password, text);
            Report.ExtentTestManager.logger("Enter Password");
        }
        public void clickLoginBtn()
        {
            GenericHelper.Click(driver, loginBtn);
            Report.ExtentTestManager.logger("Clicked on Login Button");
        }
        public Boolean verifyDashboard()
        {
            Boolean res = GenericHelper.IsElementPresent(driver,menuDashboard);
            return res;
        }
        public void closeBrowser()
        {
            driver.RawDriver.Quit();
        }
    }
}
