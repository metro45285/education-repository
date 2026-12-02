class Device
{
    public string Name { get; set; }

    public Device(string name)
    {
        Name = name;
    }

    public void TurnOn()
    {
        Console.WriteLine("Устройство включено");
    }
    public virtual void Beep()
    {
        Console.WriteLine("Устройство подает сигнал");
    }

}

class Kettle : Device
{
    public Kettle(string name) : base(name) { }
    public void Process()
    {
        Console.WriteLine($"{Name} кипятит воду");
    }
    public override void Beep()
    {
        Console.WriteLine($"{Name} пикнул: пи-пи!");
    }
}

class Toaster : Device
{
    public Toaster(string name) : base(name) { }
    public void Process()
    {
        Console.WriteLine($"{Name} поджаривает хлеб");
    }
    public override void Beep()
    {
        Console.WriteLine($"{Name} пикнул: динь!");
    }
}