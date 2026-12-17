class Character
{
    public Character(string name, int health)
    {
        Name = name;
        Health = health;
    }
    public string Name { get; set; }
    public int Health { get; set; }

    public virtual int Attack()
    {
        return 10;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Имя: {Name}, здоровье: {Health}");
    }
}
class Warrior : Character
{
    public Warrior(string name, int health) : base(name, health ) { }
    public override int Attack()
    {
        return 15;
    }
}
class Archer : Character
{
    public Archer(string name, int health) : base(name, health ) { }
    public override int Attack()
    {
        return 12;
    }
}
class Mage : Character
{
    public Mage(string name, int health) : base(name, health ) { }
    public override int Attack()
    {
        return 20;
    }
}
