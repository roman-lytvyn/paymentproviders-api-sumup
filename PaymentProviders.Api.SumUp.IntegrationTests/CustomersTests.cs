namespace PaymentProviders.Api.SumUp.IntegrationTests;

using System.Threading.Tasks;
using DeepEqual.Syntax;
using NUnit.Framework;
using SumUp;
using Dto;

[TestFixture]
public class CustomersTests: TestsBase
{
	private ISumUpApiClient _api;
	private Customer _customer;

	[SetUp]
	public void SetUp()
	{
		_api = SumUpApiClient.Create(ApiKey);
		_customer = new Customer
		{
			CustomerId = "test_customer",
			PersonalDetails = new PersonalDetails
			{
				FirstName = "John",
				LastName = "Doe",
				Email = "john.doe@example.com",
				Phone = "+491635559723",
				Birthdate = "1993-12-31",
				Address = new CustomerAddress
				{
					City = "Berlin",
					Country = "DE",
					Line1 = "Sample street",
					Line2 = "ap. 5",
					PostalCode = "10115",
					State = "Berlin"
				}
			}
		};
	}

	/// <summary>Creates the customer the test works with, under a new id.</summary>
	private async Task CreateOwnCustomerAsync()
	{
		_customer.CustomerId = Guid.NewGuid().ToString("N");
		var created = await _api.Customers.CreateAsync(_customer);
		Assert.That(created.IsSuccessStatusCode, Is.True, Describe(created));
	}

	[Test]
	public async Task CreateCustomerAsync_ShouldReturnCreatedCustomer()
	{
		// Arrange
		_customer.CustomerId = Guid.NewGuid().ToString("N");
		
		// Act
		var createdCustomerResponse = await _api.Customers.CreateAsync(_customer);

		// Assert
		Assert.That(createdCustomerResponse.IsSuccessStatusCode, Is.True);
		Assert.That(createdCustomerResponse.Content, Is.Not.Null);
		Assert.That(createdCustomerResponse.Content.PersonalDetails, Is.Not.Null);
		
		_customer.WithDeepEqual(createdCustomerResponse.Content).IgnoreProperty(x => x.Name == "Birthdate").Assert();
	}
	
	[Test]
	public async Task CreateCustomerAsync_And_Customer_Exists_ShouldReturnErrorResponse()
	{
		// Arrange
		await CreateOwnCustomerAsync();
		
		// Act
		var createdCustomerResponse = await _api.Customers.CreateAsync(_customer);

		// Assert
		Assert.That(createdCustomerResponse.IsSuccessStatusCode, Is.False);
		Assert.That(createdCustomerResponse.Content, Is.Null);
		Assert.That(createdCustomerResponse.Errors, Is.Not.Null);
		Assert.That(createdCustomerResponse.Errors, Has.One.Items);
		Assert.That(createdCustomerResponse.Errors[0].ErrorCode, Is.EqualTo("CUSTOMER_ALREADY_EXISTS"));
		Assert.That(createdCustomerResponse.Errors[0].Message, Is.EqualTo("Customer already exists"));
	}
	
	[Test]
	public async Task RetrieveCustomerAsync_ShouldReturnCustomerDetails()
	{
		// Arrange
		await CreateOwnCustomerAsync();
		
		// Act
		var customerResponse = await _api.Customers.GetAsync(_customer.CustomerId);
	
		// Assert
		Assert.That(customerResponse.IsSuccessStatusCode, Is.True);
		Assert.That(customerResponse.Content, Is.Not.Null);
		Assert.That(customerResponse.Content.PersonalDetails, Is.Not.Null);
		
		_customer.WithDeepEqual(customerResponse.Content).IgnoreProperty(x => x.Name == "Birthdate").Assert();
	}
	
	[Test]
	public async Task UpdateCustomerAsync_ShouldUpdateCustomerDetails()
	{
		// Arrange
		_customer.CustomerId = Guid.NewGuid().ToString("N");
		var customerToUpdate = (await _api.Customers.CreateAsync(_customer)).Content;
		customerToUpdate.PersonalDetails = new PersonalDetails
		{
			FirstName = "Jam",
			LastName = "Han",
			Email = "jam.han@example.com",
			Phone = "+491635559111",
			Birthdate = "2000-12-12",
			Address = new CustomerAddress
			{
				City = "Forest Hill",
				Country = "US",
				Line1 = "2230 Rock Spring Rd",
				Line2 = "ap. 321",
				PostalCode = "21050",
				State = "Maryland"
			}
		};
	
		// Act
		var updatedCustomerResponse = await _api.Customers.UpdateAsync(customerToUpdate);
	
		// Assert
		Assert.That(updatedCustomerResponse.IsSuccessStatusCode, Is.True);
		Assert.That(updatedCustomerResponse.Content, Is.Not.Null);
		Assert.That(updatedCustomerResponse.Content.PersonalDetails, Is.Not.Null);
		
		customerToUpdate.WithDeepEqual(updatedCustomerResponse.Content).IgnoreProperty(x => x.Name == "Birthdate").Assert();
	}
	
	[Test]
	public async Task ListPaymentInstrumentsAsync_ShouldReturnPaymentInstruments()
	{
		// Arrange
		await CreateOwnCustomerAsync();
		
		// Act
		var instrumentsResponse = await _api.Customers.ListPaymentInstrumentsAsync(_customer.CustomerId);
	
		// Assert
		Assert.That(instrumentsResponse.IsSuccessStatusCode, Is.True);
		// SumUp answers "null" instead of an empty list for a customer with no saved cards.
		Assert.That(instrumentsResponse.Content ?? [], Is.Empty);
	}
	
	[Test]
	public async Task DeactivatePaymentInstrumentAsync_And_Token_is_invalid_ShouldReturnErrorResponse()
	{
		// Arrange
		await CreateOwnCustomerAsync();
		
		// Act
		var instrumentResponse = await _api.Customers.DeactivatePaymentInstrumentAsync(_customer.CustomerId, "token");
	
		// Assert
		Assert.That(instrumentResponse.IsSuccessStatusCode, Is.False);
		Assert.That(instrumentResponse.Errors, Is.Not.Null);
		Assert.That(instrumentResponse.Errors, Has.One.Items);
		Assert.That(instrumentResponse.Errors[0].ErrorCode, Is.EqualTo("NOT_FOUND"));
	}
}