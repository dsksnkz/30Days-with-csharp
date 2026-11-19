class Circle : Shape
{
	public double Radius { get; }

	public Circle(double radius)
	{
		Radius = radius;
	}

	public override double Area()
	{
		return Math.PI * Radius * Radius;
	}
}
