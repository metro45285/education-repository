class Animal
{ 
    public virtual void Speak()
    {
        Console.WriteLine("Животное издает звук");
    }
}

class Dog : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Гав-гав");
    }
}
class Cat : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Мяу-мяу");
    }
}
class Cow : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Мууу");
    }
}