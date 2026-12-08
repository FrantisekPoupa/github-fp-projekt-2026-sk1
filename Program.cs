using System.Text.Json;

string again = "a";

while (again.ToLower() == "a")
{
    Console.Clear();
        UI.colorText("Kalkulačka pro náklady vozidla", ConsoleColor.Cyan);
            UI.colorText("""
                Vyberte si možnost:
                    1. Náklady na palivo
                    2. Zobrazit statistiky
                    3. Vypsat historii
                    4. Zapsat údaje auta
                    5. Upravit údaje auta
                    6. Ukončit program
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
            again = UI.restart(again);
            break;

        case "3": /*STATISTIKY*/
            UI.colorText("Zvolili jste možnost 3: Zobrazit statistiky", ConsoleColor.Blue);
            again = UI.restart(again);
            break;

        case "4": /*HISTORIE*/
            UI.colorText("Zvolili jste možnost 4: Vypsat historii", ConsoleColor.Blue);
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
            again = UI.restart(again);
            break;

        case "7": /*UKONČIT PROGRAM*/
            UI.colorText("Ukončuji program... Stiskněte libovolnou klávesu", ConsoleColor.Red);
            again = "n";
            break;

        default:
            UI.colorText("Neplatná volba. Zkuste to znovu.", ConsoleColor.DarkRed);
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

    public static string restart(string again)
    /*Metoda pro restartování programu nebo ukončení*/
    {
        Console.WriteLine("Zpět do hlavního menu? (a/n): ");
        if (Console.ReadLine().ToLower() == "a")
        {
            again = "a";
        }
        else
        {
            again = "n";
            UI.colorText("Ukončuji program... Stiskněte libovolnou klávesu", ConsoleColor.Red);
        }

        return again;       
    }

}

