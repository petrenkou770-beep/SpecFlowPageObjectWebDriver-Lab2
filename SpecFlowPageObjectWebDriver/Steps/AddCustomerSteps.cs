using NUnit.Framework;
using PageObject;
using TechTalk.SpecFlow;

namespace SpecFlowPageObjectWebDriver.Steps
{
    [Binding]
    public class AddCustomerSteps : BaseSteps
    {
        private LoginPage loginPage;
        private BankManagerPage bankManagerPage;
        private string actualAlertText;

        [Given(@"I open the Banking Project login page")]
        public void GivenIOpenTheBankingProjectLoginPage()
        {
            driver.Navigate().GoToUrl("https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login");
            loginPage = new LoginPage(driver);
        }

        [When(@"I log in as Bank Manager")]
        public void WhenILogInAsBankManager()
        {
            bankManagerPage = loginPage.ClickBankManagerLogin();
        }

        [When(@"I open the Add Customer tab")]
        public void WhenIOpenTheAddCustomerTab()
        {
            bankManagerPage.OpenAddCustomerTab();
        }

        [When(@"I enter customer details ""(.*)"", ""(.*)"", ""(.*)""")]
        public void WhenIEnterCustomerDetails(string firstName, string lastName, string postCode)
        {
            bankManagerPage.FillCustomerForm(firstName, lastName, postCode);
        }

        [When(@"I submit the Add Customer form")]
        public void WhenISubmitTheAddCustomerForm()
        {
            bankManagerPage.SubmitAddCustomer();
            actualAlertText = bankManagerPage.GetAlertTextAndAccept();
        }

        [Then(@"a confirmation alert with text ""(.*)"" should appear")]
        public void ThenAConfirmationAlertWithTextShouldAppear(string expectedText)
        {
            Assert.That(actualAlertText, Does.Contain(expectedText));
        }

        [Then(@"the customer ""(.*)"" ""(.*)"" with post code ""(.*)"" should be listed in Customers")]
        public void ThenTheCustomerWithPostCodeShouldBeListedInCustomers(string firstName, string lastName, string postCode)
        {
            bool isPresent = bankManagerPage.IsCustomerPresentInList(firstName, lastName, postCode);
            Assert.That(isPresent, Is.True, $"Customer {firstName} {lastName} ({postCode}) was not found in the table.");
        }
    }
}