using System.Security.Cryptography;

abstract class Shape(string name)
{
    public string Name {get;} = name;
    public abstract double CalculateArea();
    public virtual void DisplayInfo()
    {
        System.Console.WriteLine($"Shape: {Name}");
    }
}

class Circle(string name, double radius) : Shape(name)
{
    public double Radius{get;} = radius;
    public override double CalculateArea()
    {
        return (Math.PI * Radius*Radius);
    }
}

class Rectangle(string name, double width, double height) : Shape(name)
{
    public double Width {get;} = width;
    public double Height {get;} = height;
    public override double CalculateArea()
    {
        return Width*Height;
    }

}

class Program
{
    static void Main()
    {
        Shape[] shapes =
        [
            new Circle("Circle", 2.5),
            new Rectangle("Rectangle", 2, 2.3),
        ];

        foreach(Shape shape in shapes)
        {
            shape.DisplayInfo();
            Console.WriteLine($"Area: {shape.CalculateArea():N2}");
        }
    }
}