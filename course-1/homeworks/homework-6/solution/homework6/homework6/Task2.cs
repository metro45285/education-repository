abstract class Character
{
    public string Name {  get; set; }
    public Character(string name)
    {
        Name = name;
    }
    public abstract void Attack();
}

class Warrior : Character
{
    public Warrior(string name) : base(name) { }
    public override void Attack()
    {
        Console.WriteLine("Воин атакует мечом!");
    }
}

class Mage : Character
{
    public Mage(string name) : base(name) { }
    public override void Attack()
    {
        Console.WriteLine("Маг выпускает огненный шар!");
    }
}

class Archer : Character
{
    public Archer(string name) : base(name) { }
    public override void Attack()
    {
        Console.WriteLine("Лучник стреляет из лука!");
    }
}