abstract class Worker
{
    public Worker(string name)
    {
        Name = name;
    }

    public string Name { get; set; }

    abstract public void Work();
    public void ShowInfo()
    {
        Console.WriteLine($"Работник: {Name}");
    }
}

class Manager : Worker
{
    public Manager(string name) : base(name) { }
    public override void Work()
    {
        Console.WriteLine("Планирует задачи");
    }
}
class Developer : Worker
{
    public Developer(string name) : base(name) { }
    public override void Work()
    {
        Console.WriteLine("Пишет код");
    }
}