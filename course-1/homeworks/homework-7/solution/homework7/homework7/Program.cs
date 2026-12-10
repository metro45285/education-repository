Worker[] workers = [
    new Developer("Олег"),
    new Manager("Михаил")
    ];
foreach (var worker in workers)
{
    worker.ShowInfo();
    worker.Work();
}
Thread.Sleep(2000);
Console.Clear();

CookingProcess[] Meals = [
    new Soup(),
    new Steak()
    ];
foreach(var meal in Meals)
{
    meal.Cook();
    Thread.Sleep(2000);
    Console.Clear();
}