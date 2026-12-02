class Movie
{
    public string Genre {  get; set; }
    public string Titles { get; set; }
    private int rating;
    public int Rating {
        get 
        {
            return rating;
        }
        set
        {
            if (value >= 0 && value <= 10)
                rating = value;
            else
            {
                rating = 0;
                throw new ArgumentException("Рейтинг должен быть от 0 до 10");
            }
        } }
    public Movie()
    {
        Genre = "Неизвестно";
        Titles = "Без названия";
        Rating = 0;
    }
    public Movie(string titles, string genre, int rating)
    {
        Genre = genre;
        Titles = titles;
        Rating = rating;
    }
    public Movie(string titles)
    {
        Genre = "Неизвестно";
        Titles = titles;
        Rating = 0;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Название: {Titles}, жанр: {Genre}, рейтинг: {Rating}");
    }
}