using OpenQA.Selenium;
using System;

    namespace BookStoreWebAutomation.Core
    {
        public class SelfHealingDriver
        {
            private readonly IWebDriver driver;
            private readonly HealingEngine healingEngine;

            public SelfHealingDriver(IWebDriver driver)
            {
                this.driver = driver;
                this.healingEngine = new HealingEngine(driver);
            }

            public IWebElement FindElement(SmartElement element)
            {
                try
                {
                    return driver.FindElement(element.PrimaryLocator);
                }
                catch (NoSuchElementException)
                {
                    return healingEngine.Recover(element);
                }
            }

            public IWebDriver RawDriver => driver;
        }
    }

