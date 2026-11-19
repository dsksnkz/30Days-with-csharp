// Day12, abstract classes, static and enums

//Abstract: Halfway between 'class' and 'interface' but you cant `new` it.


abstract class Shape // declares an abstract class called 'shape'
{
	public Colour Colour { get; }
	
	public static int Count { get; private set; } //creates int Count that tracks the total number of shapes

	protected Shape(Colour colour) //constructor that runs whenever a 'new' shape is created. protected makes it only for shape
	{
		Colour = colour;
		Count++;
	}

	public abstract double Area(); //creates an abstract method that returns a decimal at method Area()

	public void Print() //method create Print() that prints name of shape and area
	{
		Console.WriteLine($"{(Colour)} {(GetType().Name)} {Area():F2}");
	}

}

