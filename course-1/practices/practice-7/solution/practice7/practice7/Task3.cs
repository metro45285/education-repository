using System.Diagnostics;

abstract class Transport
{
    
    public void Move()
    {
        Start();
        MoveCore();
        Stop();
    }
    protected void Stop()
    {
        Console.WriteLine("Stop");
    }
    protected void Start()
    {
        Console.WriteLine("Start");
    }
    protected abstract void MoveCore();
}

class Car : Transport
{
    
    
    protected override void MoveCore()
    {
        Console.WriteLine("Машина едет по дороге");
    }
}

class Boat : Transport
{
    protected override void MoveCore()
    {
        Console.WriteLine("Лодка плывет");
    }
}