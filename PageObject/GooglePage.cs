using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace PageObject
{
    public class GooglePage : BasePage
    {
        private static WebDriverWait wait;
        public GooglePage(IWebDriver webDriver) : base(webDriver)
        {
            wait = new WebDriverWait(webDriver, TimeSpan.FromSeconds(5));
        }


        private IWebElement txtGoogleSearch => driver.FindElement(By.Name("q"));
        public void ClickSearch(string text) => txtGoogleSearch.SendKeys(text + Keys.Enter);

        public IWebElement SearchText(string text) => wait.Until(ExpectedConditions.ElementExists(By.XPath($"//h3[contains(text(), '{text}')]")));

    }
}
