class cashPayment : IPayment
{
	public void Pay(decimal amount)
	{
		Console.WriteLine($"You paid {amount} with cash");
	}
}
