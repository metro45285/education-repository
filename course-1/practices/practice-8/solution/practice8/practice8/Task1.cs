interface IPlayeble
{
    void Play();
}

class Guitar : IPlayeble
{
    public void Play()
    {
        Console.WriteLine("Гитара играет аккорды");
    }
}
class Piano : IPlayeble
{
    public void Play()
    {
        Console.WriteLine("Пианино играет мелодию");
    }
}
class Drum : IPlayeble
{
    public void Play()
    {
        Console.WriteLine("Барабан отбивает ритм");
    }
}
