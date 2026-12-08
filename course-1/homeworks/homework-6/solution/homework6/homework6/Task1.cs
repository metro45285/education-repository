class Transport
{
    public string Model { get; set; }
    protected int Speed = 0;
    public Transport(string model, int speed)
    {
        Model = model;
        Speed = speed;
    }
    public void ShowInfo()
    {
        Console.WriteLine($"Модель: {Model}, Скорость: {Speed} км/ч");
    }
    public virtual void Move()
    {
        Console.WriteLine("Транспорт движется");
    }
}

class Car : Transport
{
    public Car(string model, int speed) : base(model, speed)
    {
    }
    public override void Move()
    {
        Console.WriteLine("Машина едет по дороге");
    }
    public void Accelerate(int speed)
    {
        Console.WriteLine("Машина разгоняется");
        Speed += speed;
    }
}

class Bicycle : Transport
{
    public Bicycle(string Model, int speed) : base(Model, speed) { }
    public override void Move()
    {
        Console.WriteLine("Велосипедист крутит педали");
    }
    public void Pedal()
    {
        Console.WriteLine("Велосипед разгоняется");
        Speed += 5;
    }
}