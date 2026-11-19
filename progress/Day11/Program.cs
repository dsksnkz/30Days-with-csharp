IPayment[] payments = { new CardPayment(), new CashPayment() };

foreach (IPayment payment in payments)
{
	payment.Pay(10);
}
