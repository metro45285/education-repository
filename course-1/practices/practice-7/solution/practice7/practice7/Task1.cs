abstract class Shape
{
    public string Name { get; set; }
    public Shape(string name)
    {
        Name = name;
    }

    public abstract double GetArea();
    public void Print()
    {
        Console.WriteLine($"Фигура: {Name}, площадь: {GetArea()}");
    }
}

class Circle : Shape
{
    public int R {  get; set; }
    public Circle(string name, int r) : base(name) 
    {
        R = r;
    }
    public override double GetArea()
    {
        return Math.PI * R * R;
    }
}

class Rectangle : Shape
{
    public int Height { get; set; }
    public int Lenght { get; set; }
    public Rectangle(string name, int lenght, int height) : base(name)
    {
        Lenght = lenght;
        Height = height;
    }
    public override double GetArea()
    {
        return Height*Lenght*0.5;
           
    }
}