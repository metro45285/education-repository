IPlayeble[] instruments = [
    new Guitar(),
    new Piano(),
    new Drum(),

    ];
foreach ( var instr in instruments )
{
    instr.Play();
}

TextDocument doc = new TextDocument();
doc.Read("data.txt");
doc.Write("data.txt", "Hello world");
doc.Save();

IDocumentExporter[] exporters = [
    new TxtExporter(),
    new PdfExporter()
];

foreach (var e in exporters)
{
    e.ShowInfo("Hello World!");
    e.Export();
}

interface IDocumentExporter
{
    string FormatName { get; }
    void Export();
    void ShowInfo(string content)
    {
        Console.WriteLine($"Экспорт в формат {FormatName}: {content}");
    }

}
class TxtExporter : IDocumentExporter
{
    public string FormatName => "TXT";

    public void Export()
    {
        Console.WriteLine("Сохраняем текстовый файл ...");
    }
}
class PdfExporter : IDocumentExporter
{
    public string FormatName =>  "PDF";
    public void Export()
    {

        Console.WriteLine("Создаём PDF-документ ... ");
    }
}

