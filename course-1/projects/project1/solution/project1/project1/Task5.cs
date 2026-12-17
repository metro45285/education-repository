abstract class MenuItem
{
    public MenuItem(string name)
    {
        Name = name;
    }

    public string Name { get; set; }
    abstract public decimal GetPrice();

}

interface IOrderItem
{
    decimal GetPrice();
    void PrintInfo();
}

class Drink : MenuItem, IOrderItem
{
    public decimal Volume { get; set; }

    public Drink(string name, decimal volume) : base(name) 
    {
        Volume = volume;
    }
    public override decimal GetPrice()
    {
            return Volume*0.05m;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Блюдо: {Name}, цена: {GetPrice():F2}");
    }
}
class Food : MenuItem, IOrderItem
{
    public decimal Weight { get; set; }

    public Food(string name, decimal weight) : base(name) 
    {
        Weight = weight;
    }
    public override decimal GetPrice()
    {
            return Weight*0.02m;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Блюдо: {Name}, цена: {GetPrice():F2}");
    }
}