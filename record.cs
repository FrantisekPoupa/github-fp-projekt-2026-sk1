using System.Text.Json;
public class Record
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public double Power { get; set; }
    public int Horsepower => (int)(Power * 1.35962); // Převod výkonu z kW na HP
    public string FuelType { get; set; }
    public double Mileage { get; set; }

    public static List<Record> Records = new List<Record>();
    private static string filePath = "records.json";

    public static void Load()
{
    if (!File.Exists(filePath)) return;
    string json = File.ReadAllText(filePath);
    if (string.IsNullOrWhiteSpace(json)) return; // Ochrana proti prázdnému souboru
    Records = JsonSerializer.Deserialize<List<Record>>(json) ?? new List<Record>();
}

    public static void Save()
{
    var options = new JsonSerializerOptions { WriteIndented = true };
    File.WriteAllText(filePath, JsonSerializer.Serialize(Records, options));
}

public static void Edit()
{
    if (Records.Count == 0)
    {
        UI.colorText("Zatím tu nemáte žádné auta k úpravě.", ConsoleColor.Yellow);
        return;
    }

    for (int i = 0; i < Records.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {Records[i].Brand} {Records[i].Model} ({Records[i].Year})");
    }

    int volba = UI.ReadInt("Vyber číslo auta (0 pro návrat): ", 0, Records.Count);
    if (volba == 0) return;

    int index = volba - 1;
    Record auto = Records[index];

    UI.colorText("""
        Co chceš upravit?
        1. Značku
        2. Model
        3. Rok výroby
        4. Výkon
        5. Druh paliva
        6. Nájezd
        7. Smazat celé auto
        """, ConsoleColor.Cyan);

    string select = Console.ReadLine();

    switch (select)
    {
        case "1":
            Console.Write("Nová značka: ");
            auto.Brand = Console.ReadLine();
            break;
        case "2":
            Console.Write("Nový model: ");
            auto.Model = Console.ReadLine();
            break;
        case "3":
            auto.Year = UI.ReadInt("Nový rok výroby: ", 1900, DateTime.Now.Year);
            break;
        case "4":
            auto.Power = UI.ReadDouble("Nový výkon (kW): ");
            break;
        case "5":
            Console.Write("Nový druh paliva: ");
            auto.FuelType = Console.ReadLine();
            break;
        case "6":
            Console.Write($"Současný nájezd: {auto.Mileage} km. ");
            double newMileage = UI.ReadDouble("Nový nájezd (km): ");
            if (newMileage < auto.Mileage)
            {
                double stoceno = auto.Mileage - newMileage;
                UI.colorText($"Stočeno o {stoceno} km!", ConsoleColor.Red);
                if (!UI.ReadYesNo("Opravdu to chcete uložit? (a/n): "))
                {
                    UI.colorText("Změna zrušena.", ConsoleColor.Green);
                    return;
                }
            }
        auto.Mileage = newMileage;
        break;
        case "7":
            if (UI.ReadYesNo($"Opravdu smazat {auto.Brand} {auto.Model}? (a/n): "))
            {
                Records.RemoveAt(index);
                Save();
                UI.colorText("Auto bylo smazáno.", ConsoleColor.Red);
            }
            else
            {
                UI.colorText("Mazání zrušeno.", ConsoleColor.Green);
            }
            return;

        default:
            UI.colorText("Neplatná volba.", ConsoleColor.Red);
            return;
        }
        
        Save();
        UI.colorText("Změna uložena.", ConsoleColor.Green);
    
        return;
    }
}