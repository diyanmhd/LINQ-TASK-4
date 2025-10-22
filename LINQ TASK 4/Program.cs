using System;

interface IShape
{
    double GetArea(); 
}

class Circle : IShape
{
    public double Radius;

    public Circle(double radius)
    {
        Radius = radius;
    }

    public double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
}

class Rectangle : IShape
{
    public double Length;
    public double Width;

    public Rectangle(double length, double width)
    {
        Length = length;
        Width = width;
    }

    public double GetArea()
    {
        return Length * Width;
    }
}

class Square : IShape
{
    public double Side;

    public Square(double side)
    {
        Side = side;
    }

    public double GetArea()
    {
        return Side * Side;
    }
}

class Program
{
    static void Main()
    {
        IShape circle = new Circle(5);
        IShape rectangle = new Rectangle(4, 6);
        IShape square = new Square(3);

        Console.WriteLine($"Area of Circle: {circle.GetArea():F2}");
        Console.WriteLine($"Area of Rectangle: {rectangle.GetArea():F2}");
        Console.WriteLine($"Area of Square: {square.GetArea():F2}");
    }
}
