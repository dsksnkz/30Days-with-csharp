Shape[] shapes =
{
	new Circle(5),
	new Rectangle(2,8),
	new Circle(2.5) 
};

foreach (Shape s in shapes)
{
	s.Print();
}

Size size = Size.Medium;

string label = size switch
{
	Size.Small => "S",
	Size.Medium => "M",
	Size.Large => "L",
	_ => "?"
};

Console.WriteLine($"Number of shapes calculated: {Shape.Count}"); // called the class name not an object
