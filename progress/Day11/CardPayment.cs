class cardPayment : IPayment
{
	public void Pay(decimal amount)
	{
		Console.WriteLine($"You paid {amount:F2} with card");
	}
}
