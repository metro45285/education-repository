class Transport
{
    public string Model { get; set; }
    public Transport(string model)
    {
        Model = model;
    }

    public virtual void Move()
    {

        Console.WriteLine($"{Model}: транспорт движется.");
    }
}

class Car : Transport
{
   public Car(string model) : base(model)
    {
    }
    public override void Move()
    {
        Console.WriteLine("Машина движется");
    }
}
class Boat : Transport
{
   public Boat(string model) : base(model)
    {
    }
    public override void Move()
    {
        Console.WriteLine("Лодка плывет");
    }
}
class Plane : Transport
{
   public Plane(string model) : base(model)
    {
    }
    public override void Move()
    {
        base.Move();
        Console.WriteLine("Самолет летит");
    }
}