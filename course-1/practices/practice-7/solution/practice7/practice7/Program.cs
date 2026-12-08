Shape[] shapes = [
    new Rectangle("треугольник", 3,4),
    new Circle("Круг",4)
    ];
foreach (Shape shape in shapes)
{
    shape.Print();
    
}

Animal[] animals = [
    new Dog("Арчи"),
    new Cat("Лола"),
    ];
foreach(var animal in animals)
{
    animal.MakeSound();
    animal.Eat();
}

Transport[] transports = [ 
    new Car(), 
    new Boat()
    ];

foreach (var transport in transports)
{
    transport.Move();
}

DocumentExporter[] exporters =
{
    new TxTExporter("TxT"),
    new PDFExporter("PDF")
};

foreach (var e in exporters)
{
    e.ShowInfo("Hello world!");
    e.Export("Hello world!");
}