using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStoreWebAutomation.Core
{
    public class SmartElement
    {
        public string Name { get; set; }
        public By PrimaryLocator { get; set; }
        public List<By> FallbackLocators { get; set; } = new List<By>();
        public string ExpectedText { get; set; }
        public string TagName { get; set; }
    }
}
