using System.Globalization;

namespace AlgLinkedList;

public class UserInterface
{
    private readonly LinkedList<DiaryRecord> _diaryRecords = new();
    private int _index = 0;
    
    public void Start()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("--------------------------------------------------------");
            ShowMenu();
            Console.WriteLine("--------------------------------------------------------");
            if (_diaryRecords.Count > 0)
                Show(_diaryRecords[_index]);
            Console.WriteLine("--------------------------------------------------------");
            Console.WriteLine("Pocet zaznamu: " + _diaryRecords.Count);
            Console.Write("Zadejte prikaz: ");
            
            var command = Console.ReadLine();
            switch (command)
            {
                case "novy":
                    CreateNewRecord();
                    break;
                case "predchozi":
                    if (_index - 1 >= 0)
                        _index--;
                    break;
                case "dalsi":
                    if (_index + 1 < _diaryRecords.Count)
                        _index++;
                    break;
                case "smaz":
                    DeleteRecord();
                    break;
                case "zavri":
                    goto exitCycle; // jenom zkouska
            }
        }
        
        exitCycle: 
        Console.WriteLine("Denik byl uzavren. Dekujeme za pouziti.");
    }

    private void Show(DiaryRecord record)
    {
        Console.WriteLine();
        Console.WriteLine("Datum: " + record.Date.ToString("dd.MM.yyyy", new CultureInfo("cs-CZ")));
        Console.WriteLine();
        foreach (var line in record.Content)
        {
            Console.WriteLine(line);
        }
        Console.WriteLine();
    }

    private void ShowMenu()
    {
        Console.WriteLine("Denik se ovlada nasledujicimi prikazy:");
        Console.WriteLine(" - predchozi: Presunuti na predchozi zaznam");
        Console.WriteLine(" - dalsi: Presunuti na dalsi zaznam");
        Console.WriteLine(" - novy: Vytvoreni noveho zaznamu");
        Console.WriteLine(" - uloz: Ulozeni vytvoreneho zaznamu");
        Console.WriteLine(" - smaz: Odstraneni zaznamu");
        Console.WriteLine(" - zavri: Zavreni deniku");
    }
    
    private void CreateNewRecord()
    {
        Console.Write("Datum: ");
        DateTime date;
        while (!TryParseDate(Console.ReadLine(), out date))
            Console.Write("Datum je v spatnym formatu! Zkuste to znovu: ");

        List<string> result = [];
        string line;
        while ((line = Console.ReadLine()!) != "uloz")
            result.Add(line);

        DiaryRecord record = new()
        {
            Content = result.ToArray(),
            Date = date
        };
        _diaryRecords.AddLast(record);
        _index = _diaryRecords.Count - 1;
    }

    private void DeleteRecord()
    {
        Console.Clear();
        Show(_diaryRecords[_index]);
        Console.WriteLine("--------------------------------------------------------");
        
        Console.Write("Pro odstraneni tohoto zaznamu stiskni \"a\", pro zruseni jiny znak.");
        
        if (Console.ReadKey(true).KeyChar == 'a')
        {
            _diaryRecords.RemoveAt(_index);
            if (_index - 1 >= 0)
                _index = _diaryRecords.Count - 1;
        }
    }
    
    private static bool TryParseDate(string? input, out DateTime date)
    {
        return DateTime.TryParse(input, new CultureInfo("cs-CZ"), out date);
    }
}