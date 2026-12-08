abstract class Animal
{
    public string Name { get; set; }
    public Animal(string name)
    {
        Name = name;
        Console.WriteLine($"Создано животное {Name}");
    }
    public void Eat()
    {
        Console.WriteLine($"{Name} ест");
    }
    public abstract void MakeSound();
}
class Dog : Animal
{
    public Dog(string name) : base(name) { }
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} гав-гав");
    }
}
class Cat : Animal
{
    public Cat(string name) : base(name) { }
    public override void MakeSound()
    {
        Console.WriteLine($"{Name} мяу-мяу");
    }
}