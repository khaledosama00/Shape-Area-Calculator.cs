
//Khaled Osama Abdalaziz Khalifa
//Grade 3
//Task 4
sing System;
abstract class Shape
{
    protected double width;
    protected double height;
    public Shape(double width, double height)
    {
        this.width = width;
        this.height = height;
    }
    public abstract double CalculateArea();
}
class Triangle : Shape
{
    public Triangle(double width, double height): base(width, height)
    {
    }
    public override double CalculateArea()
    {
        return (width * height) / 2;
    }
}
class Rectangle : Shape
{
    public Rectangle(double width, double height): base(width, height)
    {
    }
    public override double CalculateArea()
    {
        return width * height;
    }
}
class Circle : Shape
{
    public Circle(double radius): base(radius, radius)
    {
    }

    public override double CalculateArea()
    {
        return Math.PI * width * height;
    }
}
class Program
{
    static void Main(string[] args)
    {
        Shape[] shapes = new Shape[]
        {
            new Triangle(10, 5),
            new Rectangle(10, 5),
            new Circle(5),
            new Triangle(6, 4),
            new Rectangle(8, 3)
        };
        double[] areas = new double[shapes.Length];
        for (int i = 0; i < shapes.Length; i++)
        {
            areas[i] = shapes[i].CalculateArea();
        }
        Console.WriteLine("== Shapes Areas ==");

        for (int i = 0; i < areas.Length; i++)
        {
            Console.WriteLine("Shape" + (i + 1) +"Area" + areas[i].ToString("F2"));
        }
    }
}
