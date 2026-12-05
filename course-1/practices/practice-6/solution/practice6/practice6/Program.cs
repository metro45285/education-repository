Animal[] animals = [
    new Cow(),
    new Cat(),
    new Dog()
    ];

Transport[] transports = [
    new Car("Tesla"),
    new Plane("AirBoat"),
    new Boat("MotorBoat")
    ];

Shape[] shapes = [
    new Triangle(5, 8),
    new Square(4),
    new Circle(2)
    ];

foreach ( var animal in animals )
{
    animal.Speak();
}
foreach ( var transport in transports)
{
    transport.Move();
}
foreach ( var shape in shapes)
{
    Console.WriteLine(shape.GetArea());
}