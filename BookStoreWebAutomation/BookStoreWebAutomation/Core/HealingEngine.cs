using BookStoreWebAutomation.Utils;
using OpenQA.Selenium;
using System;

namespace BookStoreWebAutomation.Core
{
    public class HealingEngine
    {
        private readonly IWebDriver driver;

        public HealingEngine(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement Recover(SmartElement element)
        {
            // 1. Try JSON locator
            var storedLocator = LocatorStore.Get(element.Name);

            if (storedLocator != null)
            {
                try
                {
                    By by = GetByFromStoredLocator(storedLocator);
                    var el = driver.FindElement(by);

                    if (IsValid(el))
                    {
                        element.PrimaryLocator = by;
                        return el;
                    }
                }
                catch { }
            }

            // 2. Try fallback
            foreach (var locator in element.FallbackLocators)
            {
                try
                {
                    var el = driver.FindElement(locator);

                    if (IsMatch(el, element))
                    {
                        SaveIfValid(el, element, locator);
                        element.PrimaryLocator = locator;
                        return el;
                    }
                }
                catch { }
            }

            // 3. Semantic search
            return FindBySimilarity(element);
        }

        private IWebElement FindBySimilarity(SmartElement element)
        {
            var elements = driver.FindElements(By.XPath($"//{element.TagName}"));

            foreach (var el in elements)
            {
                try
                {
                    if (IsMatch(el, element))
                    {
                        var locator = By.XPath(GetXPath(el));
                        SaveIfValid(el, element, locator);
                        element.PrimaryLocator = locator;
                        return el;
                    }
                }
                catch { }
            }

            throw new NoSuchElementException($"Element not found: {element.Name}");
        }

        private void SaveIfValid(IWebElement element, SmartElement smartElement, By locator)
        {
            // 🔍 DEBUG LINE (ADD HERE)
            Console.WriteLine($"Displayed: {element.Displayed}, Enabled: {element.Enabled}");

            if (element.Displayed && element.Enabled)
            {
                string locatorType = "XPath"; // default
                string locatorValue = "";

                // 🔹 Extract type + value
                if (locator.ToString().StartsWith("By.XPath"))
                {
                    locatorType = "XPath";
                    locatorValue = locator.ToString().Replace("By.XPath: ", "");
                }
                else if (locator.ToString().StartsWith("By.Id"))
                {
                    locatorType = "Id";
                    locatorValue = locator.ToString().Replace("By.Id: ", "");
                }
                else if (locator.ToString().StartsWith("By.CssSelector"))
                {
                    locatorType = "Css";
                    locatorValue = locator.ToString().Replace("By.CssSelector: ", "");
                }

                // 🔹 Save with 3 params
                LocatorStore.Save(smartElement.Name, locatorType, locatorValue);

                Console.WriteLine("✅ Locator saved to JSON");
            }
            else
            {
                Console.WriteLine("❌ Element not valid, not saving locator");
            }
        }

        private bool IsValid(IWebElement element)
        {
            return element.Displayed && element.Enabled;
        }

        private bool IsMatch(IWebElement el, SmartElement expected)
        {
            int score = 0;

            if (!string.IsNullOrEmpty(expected.ExpectedText) &&
                el.Text.Contains(expected.ExpectedText))
                score++;

            if (!string.IsNullOrEmpty(expected.TagName) &&
                el.TagName.Equals(expected.TagName, StringComparison.OrdinalIgnoreCase))
                score++;

            if (el.Displayed)
                score++;

            return score >= 2 && el.Enabled;
        }

        private By GetByFromStoredLocator(LocatorInfo locator)
        {
            switch (locator.Type)
            {
                case "XPath":
                    return By.XPath(locator.Value);

                case "Css":
                    return By.CssSelector(locator.Value);

                case "Id":
                    return By.Id(locator.Value);

                default:
                    return By.XPath(locator.Value);
            }
        }

        private string GetLocatorType(By locator)
        {
            var str = locator.ToString();

            if (str.Contains("By.XPath")) return "XPath";
            if (str.Contains("By.CssSelector")) return "Css";
            if (str.Contains("By.Id")) return "Id";

            return "XPath";
        }

        private string GetLocatorValue(By locator)
        {
            return locator.ToString().Split(':')[1].Trim();
        }

        private string GetXPath(IWebElement element)
        {
            return ((IJavaScriptExecutor)driver).ExecuteScript(
                "function absoluteXPath(element) {" +
                "var comp, comps = [];" +
                "var parent = null;" +
                "var xpath = '';" +
                "var getPos = function(element) {" +
                "var position = 1, curNode;" +
                "for (curNode = element.previousSibling; curNode; curNode = curNode.previousSibling) {" +
                "if (curNode.nodeName == element.nodeName) ++position;" +
                "}" +
                "return position;" +
                "};" +
                "for (; element && element.nodeType == 1; element = element.parentNode) {" +
                "comp = comps[comps.length] = {};" +
                "comp.name = element.nodeName;" +
                "comp.position = getPos(element);" +
                "}" +
                "for (var i = comps.length - 1; i >= 0; i--) {" +
                "comp = comps[i];" +
                "xpath += '/' + comp.name.toLowerCase() + '[' + comp.position + ']';" +
                "}" +
                "return xpath;" +
                "}" +
                "return absoluteXPath(arguments[0]);", element).ToString();
        }
    }
}