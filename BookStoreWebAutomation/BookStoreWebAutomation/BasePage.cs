using BookStoreWebAutomation.Core;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStoreWebAutomation
{
    public class BasePage
    {
        protected readonly SelfHealingDriver driver;

        public BasePage(IWebDriver webDriver)
        {
            driver = new SelfHealingDriver(webDriver);
        }
    }
}
