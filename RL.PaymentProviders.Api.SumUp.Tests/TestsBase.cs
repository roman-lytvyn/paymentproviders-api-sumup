namespace RL.PaymentProviders.Api.SumUp.Tests;

public abstract class TestsBase
{
	protected string ApiKey => File.ReadAllText("key.txt");
}