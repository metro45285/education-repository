interface IReadable
{
    void Read(string Filename);
}
interface IWrittable
{
    void Write(string Filename, string content);
}
interface ISavable
{
    void Save();
}

class TextDocument : ISavable, IReadable, IWrittable
{
    private string content;


    public void Read(string Filename)
    {
        Console.WriteLine($"Чтение из файла {Filename}");
        content = "Текст из файла";
    }
    public void Write(string Filename, string content)
    {
        Console.WriteLine($"Запись в файл {Filename}: {content}");
        this.content = content;
    }
    public void Save()
    {
        Console.WriteLine($"Файл сохранен содержимое: {content}");
    }
}