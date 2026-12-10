abstract class CookingProcess
{
    public void Cook()
    {
        FirstStep();
        SecondStep();
        ThirdStep();
    }
    public void FirstStep()
    {
        Console.WriteLine("Подготовка ингридиентов");
    }
    abstract public void SecondStep();
    public void ThirdStep()
    {
        Console.WriteLine("Подача готового блюда");
    }

}

class Soup : CookingProcess
{
    public override void SecondStep()
    {
        Console.WriteLine("Суп варится");
    }
}

class Steak : CookingProcess
{
    public override void SecondStep()
    {
        Console.WriteLine("Стейк жарится");
    }
}