using BookStoreWebAutomation.Core;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace BookStoreWebAutomation.Utils
{
    public static class GenericHelper
    {
        // 🔹 Generate Random String
        public static string GetRandomString(int length = 8)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        // 🔹 Generate Random Number
        public static int GetRandomNumber(int min = 1000, int max = 9999)
        {
            Random random = new Random();
            return random.Next(min, max);
        }

        // 🔹 Wait for Element Visible
        public static IWebElement WaitForElementVisible(IWebDriver driver, By locator, int timeout = 10)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeout));
            return wait.Until(d =>
            {
                var element = d.FindElement(locator);
                return element.Displayed ? element : null;
            });
        }

        // 🔹 Wait for Element Clickable
        public static IWebElement WaitForElementClickable(IWebDriver driver, By locator, int timeout = 10)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeout));

            return wait.Until(d =>
            {
                try
                {
                    var element = d.FindElement(locator);
                    return (element.Displayed && element.Enabled) ? element : null;
                }
                catch
                {
                    return null;
                }
            });
        }

        // 🔹 Click Element
        public static void Click(IWebDriver driver, By locator)
        {
            WaitForElementClickable(driver, locator).Click();
        }
        public static void Click(SelfHealingDriver driver, SmartElement element)
        {
            var el = driver.FindElement(element);
            WebDriverWait wait = new WebDriverWait(driver.RawDriver, TimeSpan.FromSeconds(10));
            wait.Until(d => el.Displayed && el.Enabled);
            el.Click();
        }

        public static void EnterText(SelfHealingDriver driver, SmartElement element, string text)
        {

            var el = driver.FindElement(element);
            el.Clear();
            el.SendKeys(text);
        }

        public static bool IsElementPresent(SelfHealingDriver driver, SmartElement element)
        {
            try
            {
                return driver.FindElement(element).Displayed;
            }
            catch
            {
                return false;
            }
        }

        public static void ScrollIntoView(SelfHealingDriver driver, SmartElement element)
        {
            var el = driver.FindElement(element);
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver.RawDriver;
            js.ExecuteScript("arguments[0].scrollIntoView({block: 'end'});", el);
        }
        // 🔹 Enter Text
        public static void EnterText(IWebDriver driver, By locator, string text)
        {
            var element = WaitForElementVisible(driver, locator);
            element.Clear();
            element.SendKeys(text);
        }

        // 🔹 Get Text
        public static string GetText(IWebDriver driver, By locator)
        {
            return WaitForElementVisible(driver, locator).Text;
        }

        // 🔹 Is Element Present
        public static bool IsElementPresent(IWebDriver driver, By locator)
        {
            try
            {
                return driver.FindElements(locator).Count > 0;
            }
            catch
            {
                return false;
            }
        }

        // 🔹 Dropdown Select by Text
        public static void SelectDropdownByText(IWebDriver driver, By locator, string text)
        {
            SelectElement dropdown = new SelectElement(WaitForElementVisible(driver, locator));
            dropdown.SelectByText(text);
        }

        // 🔹 File Upload
        public static void UploadFile(IWebDriver driver, By locator, string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found: " + filePath);

            driver.FindElement(locator).SendKeys(filePath);
        }

        // 🔹 Scroll to Element
        public static void ScrollToElement(IWebDriver driver, IWebElement element)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].scrollIntoView(true);", element);
        }

        // 🔹 Scroll to Bottom
        public static void ScrollToBottom(SelfHealingDriver driver)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver.RawDriver;
            js.ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
        }
        // 🔹 Scroll to Top
        public static void ScrollToTop(SelfHealingDriver driver)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver.RawDriver;
            js.ExecuteScript("window.scrollTo(0, 0);");
        }

        // 🔹 Take Screenshot
        public static string TakeScreenshot(IWebDriver driver, string fileName)
        {
            ITakesScreenshot ts = (ITakesScreenshot)driver;
            Screenshot screenshot = ts.GetScreenshot();

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string folderPath = Path.Combine(baseDir, "Reports", "Screenshots");

            Directory.CreateDirectory(folderPath);

            string fullPath = Path.Combine(folderPath, fileName + ".png");
            screenshot.SaveAsFile(fullPath);

            return fullPath;
        }

        // 🔹 Hard Wait (Avoid if possible)
        public static void Wait(int seconds)
        {
            Thread.Sleep(seconds * 1000);
        }

        // 🔹 Switch to Frame
        public static void SwitchToFrame(IWebDriver driver, By locator)
        {
            driver.SwitchTo().Frame(driver.FindElement(locator));
        }

        // 🔹 Switch to Default Content
        public static void SwitchToDefault(IWebDriver driver)
        {
            driver.SwitchTo().DefaultContent();
        }

        // 🔹 Handle Alert Accept
        public static void AcceptAlert(IWebDriver driver)
        {
            driver.SwitchTo().Alert().Accept();
        }

        // 🔹 Handle Alert Dismiss
        public static void DismissAlert(IWebDriver driver)
        {
            driver.SwitchTo().Alert().Dismiss();
        }

        // 🔹 Vertical Scroll (Up / Down)
        public static void ScrollVertical(IWebDriver driver, int pixels)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript($"window.scrollBy(0, {pixels});");
        }

        // 🔹 Horizontal Scroll (Left / Right)
        public static void ScrollHorizontal(IWebDriver driver, int pixels)
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript($"window.scrollBy({pixels}, 0);");
        }

        //🔹 Scroll Element Into View
        public static void ScrollIntoView(IWebDriver driver, By locator)
        {
            IWebElement element = driver.FindElement(locator);
            IJavaScriptExecutor js = (IJavaScriptExecutor)driver;
            js.ExecuteScript("arguments[0].scrollIntoView(true);", element);
            System.Threading.Thread.Sleep(500);
        }
    }
}