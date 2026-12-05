abstract class Shape()
{
    public abstract double GetArea();
}

class Circle : Shape
{
    public int Radius { set; get; }
    public Circle(int radius)
    {
        Radius = radius;
    }
    public override double GetArea()
    {
        return Radius * Radius * Math.PI;
    }
}
class Square : Shape
{
    public int Length { set; get; }
    public Square(int length)
    {
        Length = length;
    }
    public override double GetArea()
    {
        return Length * Length;
    }
}
class Triangle : Shape
{
    public int Length { set; get; }
    public int Height { set; get; }
    public Triangle(int length, int height)
    {
        Length = length;
        Height = height;
    }
    public override double GetArea()
    {
        return 0.5*Height*Length;
    }
}
