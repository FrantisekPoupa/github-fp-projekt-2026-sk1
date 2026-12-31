using System.Text.Json;
Record.Load(); // Načtení záznamů při spuštění programu
FuelRecord.Load();
string again = "a";

while (again.ToLower() == "a")
{
    Console.Clear();
        UI.colorText("Kalkulačka pro náklady vozidla", ConsoleColor.Cyan);
            UI.colorText("""
                Vyberte si možnost:
                    1. Náklady na palivo
                    2. Informace o vozidle
                    3. Statistiky
                    4. Historie
                    5. Zapsat údaje auta
                    6. Upravit údaje auta
                    7. Ukončit program
            """, ConsoleColor.DarkCyan);
        Console.Write("Zadejte číslo volby: ");
    string option = Console.ReadLine();
    
    
    switch (option)
    {
        case "1": /*PALIVO*/
            UI.colorText("Zvolili jste možnost 1: Náklady na palivo", ConsoleColor.Blue);
            Fuel fuelCalculator = new Fuel();
            fuelCalculator.CalculateFuel();
            again = UI.restart(again);
            break;

        case "2": /*INFORMACE O VOZIDLE*/
            UI.colorText("Zvolili jste možnost 2: Zobrazit informace o vozidle", ConsoleColor.Blue);
            if (Record.Records.Count == 0)
            {
                UI.colorText("Žádné záznamy o vozidlech nebyly nalezeny.", ConsoleColor.Red);
            }
            else
            {
                UI.colorText("Záznamy o vozidlech:", ConsoleColor.Yellow);
                foreach (var record in Record.Records)
                {
                    UI.colorText($"""
                        Značka: {record.Brand} {record.Model}
                        Rok výroby: {record.Year} 
                        Výkon: {record.Power} kW / {record.Horsepower} HP
                        Druh paliva: {record.FuelType}
                        Počet najetých kilometrů: {record.Mileage} km
                    """, ConsoleColor.Cyan);
                    Console.WriteLine();
                }
            }
            again = UI.restart(again);
            break;

        case "3": /*STATISTIKY*/
            UI.colorText("Zvolili jste možnost 3: Zobrazit statistiky", ConsoleColor.Blue);
            if (FuelRecord.History.Count == 0)
            {
                UI.colorText("Zatím nemáte žádná data pro statistiky.", ConsoleColor.Yellow);
            }
            else
            {
                var groups = FuelRecord.History.GroupBy(entry => entry.CarName);

                foreach (var group in groups)
                {
                    double carDistance = group.Sum(e => e.Distance);
                    double carFuel = group.Sum(e => (e.Distance / 100) * e.Consumption);
                    double carCost = group.Sum(e => e.TotalCost);

                    UI.colorText($"=== {group.Key} ===", ConsoleColor.Yellow);
                    Console.WriteLine($"  Ujeto: {carDistance} km");
                    Console.WriteLine($"  Spotřebováno paliva: {carFuel:F2} l");
                    Console.WriteLine($"  Utraceno: {carCost:F2} Kč\n");
                }

                double totalDistance = FuelRecord.History.Sum(e => e.Distance);
                double totalFuel = FuelRecord.History.Sum(e => (e.Distance / 100) * e.Consumption);
                double totalCost = FuelRecord.History.Sum(e => e.TotalCost);

                UI.colorText("=== CELKEM ZA VŠECHNA AUTA ===", ConsoleColor.Green);
                Console.WriteLine($"  Celkem ujeto: {totalDistance} km");
                Console.WriteLine($"  Celkem paliva: {totalFuel:F2} l");
                Console.WriteLine($"  Celkem utraceno: {totalCost:F2} Kč\n");
            }
            again = UI.restart(again);
            break;

        case "4": /*HISTORIE*/
            UI.colorText("Zvolili jste možnost 4: Vypsat historii", ConsoleColor.Blue);
            if (FuelRecord.History.Count == 0)
            {
                UI.colorText("Zatím tu nemáte žádné výpočty paliva.", ConsoleColor.Yellow);
            }
            else
            {
                var groups = FuelRecord.History.GroupBy(entry => entry.CarName);

                foreach (var group in groups)
                {
                    UI.colorText($"=== {group.Key} ===", ConsoleColor.Yellow);

                    int count = 1;
                    foreach (var entry in group.OrderBy(e => e.Date))
                    {
                        UI.colorText($"  #{count++} | {entry.Date:dd.MM.yyyy}", ConsoleColor.Cyan);
                        Console.WriteLine($"       Trasa: {entry.Distance} km | Spotřeba: {entry.Consumption} l/100 km | Cena: {entry.TotalCost:F2} Kč");
                    }
                    Console.WriteLine();
                }
            }
            again = UI.restart(again);
            break;

        case "5": /*VYTVOŘIT NOVÉ AUTO*/
            UI.colorText("Zvolili jste možnost 5: Zapsat údaje auta", ConsoleColor.Blue);
            Car car = new Car();
            car.DisplayCarInfo();
            again = UI.restart(again);
            break;

        case "6": /*UPRAVIT ÚDAJE AUTA*/
            UI.colorText("Zvolili jste možnost 6: Upravit údaje auta", ConsoleColor.Blue);
            Record.Edit();
            again = UI.restart(again);
            break;

        case "7": /*UKONČIT PROGRAM*/
            UI.colorText("Ukončuji program... Stiskněte libovolnou klávesu", ConsoleColor.Red);
            again = "n";
            break;

        default:
            UI.colorText("Neplatná volba. Zkuste to znovu.", ConsoleColor.DarkRed);
            Console.ReadKey();
            break;
    }
}
Console.ReadKey();


// UI třída pro barevné výpisy, ošetření vstupu a restartování programu
public static class UI /*Třída pro správu uživatelského rozhraní*/
{
        /*Metoda pro barevný výpis textu do konzole*/
        public static void colorText(string text, ConsoleColor color) 
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    /*Metoda pro čtení desetinného čísla z konzole a ošetření vstupu*/
    public static double ReadDouble(string alert)
    {
        double number;
        while (true)
        {
            Console.Write(alert);
            if (double.TryParse(Console.ReadLine(), out number) && number > 0)
            {
                return number;
            }

            colorText("Zadej platné kladné číslo.", ConsoleColor.DarkRed);
        }
    }

    public static int ReadInt(string alert, int min, int max)
    {
        int number;
        while (true)
        {
            Console.Write(alert);
            if (int.TryParse(Console.ReadLine(), out number) && number >= min && number <= max)
            {
                return number;
            }

            colorText($"Zadej číslo od {min} až {max}.", ConsoleColor.DarkRed);
        }
    }

    public static string restart(string again)
{
    if (ReadYesNo("Zpět do hlavního menu? (a/n): "))
    {
        return "a";
    }

    UI.colorText("Ukončuji program... Stiskněte libovolnou klávesu", ConsoleColor.Red);
    return "n";
}

    public static DateTime ReadDate(string alert)
    //Metoda pro čtení data z konzole a ošetření vstupu datumu
    {
        while (true)
        {
            Console.Write(alert);
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return DateTime.Now;

            if (DateTime.TryParse(input, out DateTime date) && date <= DateTime.Now)
                return date;

            colorText("Zadej platné datum (např. 24.12.2026) a ne z budoucnosti.", ConsoleColor.DarkRed);
        }
    }

    public static bool ReadYesNo(string alert)
    {
        while (true)
        {
            Console.Write(alert);
            string input = Console.ReadLine()?.Trim().ToLower();

            if (input == "a") return true;
            if (input == "n") return false;

            colorText("Zadej pouze 'a' nebo 'n'.", ConsoleColor.DarkRed);
        }
    }
}

