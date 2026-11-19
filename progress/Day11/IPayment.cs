interface IPayment
{
	public void Pay(decimal amount)
	{
		Console.WriteLine($"You paid {amount}.");
	}
}


