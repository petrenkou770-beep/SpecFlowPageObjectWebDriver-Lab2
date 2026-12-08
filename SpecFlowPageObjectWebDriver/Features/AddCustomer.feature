Feature: Add Customer as Bank Manager
	In order to manage bank clients
	As a Bank Manager
	I want to add a new customer to the banking system

Scenario Outline: Add a new customer successfully
	Given I open the Banking Project login page
	When I log in as Bank Manager
	And I open the Add Customer tab
	And I enter customer details "<FirstName>", "<LastName>", "<PostCode>"
	And I submit the Add Customer form
	Then a confirmation alert with text "Customer added successfully" should appear
	And the customer "<FirstName>" "<LastName>" with post code "<PostCode>" should be listed in Customers

Examples:
	| FirstName | LastName | PostCode |
	| Marta     | Yarema   | 79000    |
	| Ivan      | Petrenko | 01001    |