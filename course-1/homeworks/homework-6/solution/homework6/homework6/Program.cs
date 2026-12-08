var car = new Car("Audi", 100);
car.ShowInfo();
car.Accelerate(30);
car.Move();
var bicycle = new Bicycle("Bike", 5);
bicycle.Pedal();
bicycle.ShowInfo();
bicycle.Move();

Thread.Sleep(1000);
Console.Clear();

Character[] characters = [
    new Archer("Вова"),
    new Warrior("Сергей"),
    new Mage("Игорь")
    ];

foreach (Character character in characters)
{
    Console.Write($"{character.Name}: ");
    character.Attack();
}
