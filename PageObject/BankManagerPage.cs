using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace PageObject
{
    public class BankManagerPage : BasePage
    {
        private WebDriverWait wait;

        public BankManagerPage(IWebDriver webDriver) : base(webDriver)
        {
            wait = new WebDriverWait(webDriver, TimeSpan.FromSeconds(10));
        }

        // Вкладки верхнього меню менеджера
        private IWebElement TabAddCustomer =>
            wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[@ng-click='addCust()']")));

        private IWebElement TabCustomers =>
            wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//button[@ng-click='showCust()']")));

        // Поля форми Add Customer
        private IWebElement InputFirstName =>
            wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@ng-model='fName']")));

        private IWebElement InputLastName =>
            wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@ng-model='lName']")));

        private IWebElement InputPostCode =>
            wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@ng-model='postCd']")));

        private IWebElement BtnSubmitAddCustomer =>
            wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//form[@ng-submit='addCustomer()']//button[@type='submit']")));

        // Поле пошуку у вкладці Customers
        private IWebElement InputSearchCustomer =>
            wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@ng-model='searchCustomer']")));

        public void OpenAddCustomerTab()
        {
            TabAddCustomer.Click();
        }

        public void FillCustomerForm(string firstName, string lastName, string postCode)
        {
            InputFirstName.Clear();
            InputFirstName.SendKeys(firstName);

            InputLastName.Clear();
            InputLastName.SendKeys(lastName);

            InputPostCode.Clear();
            InputPostCode.SendKeys(postCode);
        }

        public void SubmitAddCustomer()
        {
            BtnSubmitAddCustomer.Click();
        }

        public string GetAlertTextAndAccept()
        {
            IAlert alert = wait.Until(ExpectedConditions.AlertIsPresent());
            string alertText = alert.Text;
            alert.Accept();
            return alertText;
        }

        public bool IsCustomerPresentInList(string firstName, string lastName, string postCode)
        {
            TabCustomers.Click();
            InputSearchCustomer.Clear();
            InputSearchCustomer.SendKeys(firstName);

            var rows = driver.FindElements(By.XPath("//table//tbody//tr"));
            foreach (var row in rows)
            {
                string rowText = row.Text;
                if (rowText.Contains(firstName) && rowText.Contains(lastName) && rowText.Contains(postCode))
                {
                    return true;
                }
            }
            return false;
        }
    }
}