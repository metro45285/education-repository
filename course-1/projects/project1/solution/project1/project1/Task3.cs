class Product
{
    private decimal _price;
    private int _stock;
    public string Name { get; private set; }
    public decimal Price
    {
        get => _price;
        set
        {
            if (value > 0)
            {
                _price = value;
            }
            else
            {
                Console.WriteLine("Цена должна быть больше нуля!!!");
            }
        }
    }
    public int Stock { get => _stock; }

    public Product(string name, decimal price, int stock)
    {
        Name = name;
        Price = price;
        _stock = stock;
    }
    public bool Sell(int amount)
    {
        if (amount > _stock)
        {
            Console.WriteLine("Недостаточно товара");
            return false;
        }
        else
        {
            Console.WriteLine("Успешная покупка");
            _stock -= amount;
            return true;
        }
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Товар: {Name}, цена: {Price}, количество: {_stock}");
    }
}
