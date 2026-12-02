Movie m1 = new Movie();
Movie m2 = new Movie("Титаник");
Movie m3 = new Movie("Гадкий утенок", "Приключения", 3);
m1.PrintInfo();
m2.PrintInfo();
m3.PrintInfo();

Thread.Sleep(1000);
Console.Clear();

Kettle kettle = new Kettle("Чайник");
kettle.TurnOn();
kettle.Process();
kettle.Beep();

Toaster toaster = new Toaster("Тостер");
toaster.TurnOn();
toaster.Process();
toaster.Beep();

