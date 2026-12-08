using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace PageObject
{
    public class LoginPage : BasePage
    {
        private WebDriverWait wait;

        public LoginPage(IWebDriver webDriver) : base(webDriver)
        {
            wait = new WebDriverWait(webDriver, TimeSpan.FromSeconds(10));
        }

        private IWebElement BtnBankManagerLogin =>
            wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[contains(text(),'Bank Manager Login')]")));

        public BankManagerPage ClickBankManagerLogin()
        {
            BtnBankManagerLogin.Click();
            return new BankManagerPage(driver);
        }
    }
}