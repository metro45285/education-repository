//Задание 1
BankAccount account1 = new BankAccount("Володя", 1800);
BankAccount account2 = new BankAccount("Антонио", 2500);
account1.Withdraw(2000);
account1.Withdraw(200);
account2.Deposit(2500);
account1.PrintInfo();
account2.PrintInfo();

Console.ReadKey();
Console.Clear();

//Задание 2
Employee[] employees = [
    new Manager("Антон", 100),
    new Employee("Артем", 100),
    new Developer("Парниша", 100)
    ];
foreach (var employee in employees)
{
    employee.PrintInfo();
}

Console.ReadKey();
Console.Clear();

//Задание 3
Product product = new Product("Молоко", 100, 8);
product.Price = -50;
Console.WriteLine(product.Price);
product.Sell(3);
product.Sell(20);
product.PrintInfo();
//product.Stock = 100;

Console.ReadKey();
Console.Clear();

// Задание 4

Character[] characters = [
    new Mage("Володька", 100),
    new Warrior("Игорь", 250),
    new Archer("Ростислав", 150)
    ];
Character Boss = new Character("MEGALADON", 100);
int Rounds = 0;

while (Boss.Health > 0)
{
    Rounds += 1;
    foreach (var character in characters)
    {
        Boss.Health -= character.Attack();
        Console.WriteLine($"Удар нанес: {character.Name}, здоровье босса: {Math.Max(0,Boss.Health)}");
        if (Boss.Health < 0)
        {
            Console.WriteLine($"Босс повержен, потребовалось: {Rounds} раундов, решающий удар нанес: {character.Name}");
            break;
        }
    }
}

Console.ReadKey();
Console.Clear();

// Задание 5

decimal sum = 0;
IOrderItem[] order =
[
    new Drink("Кофе", 200),
    new Drink("Чай", 300),
    new Food("Сэндвич", 250)
];

foreach(var item in order)
{
    item.PrintInfo();
    sum += item.GetPrice();
}
Console.WriteLine(sum);