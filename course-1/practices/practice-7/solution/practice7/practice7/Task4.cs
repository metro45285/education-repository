abstract class DocumentExporter
{
    abstract public string FormatName { get; set; }

    public DocumentExporter(string formatName)
    {
        FormatName = formatName;
    }

    abstract public void Export(string content);
    public void ShowInfo(string content)
    {
        Console.WriteLine($"Экспорт в формат {FormatName}: {content}");
    }
}

class TxTExporter : DocumentExporter
{
    public override string FormatName { get; set; }
    public TxTExporter(string formatName) : base(formatName) { }
    public override void Export(string content)
    {
        Console.WriteLine("Сохраняем текстовый файл");
    }
}
class PDFExporter : DocumentExporter
{
    public override string FormatName { get; set; }
    public PDFExporter(string formatName) : base(formatName) { }
    public override void Export(string content)
    {
        Console.WriteLine("Создаем PDF-документ");
    }
}