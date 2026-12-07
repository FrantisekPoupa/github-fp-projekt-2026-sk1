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
    string volba = Console.ReadLine();
    
    
    switch (volba)
    {
        case "1":
            UI.colorText("Zvolili jste možnost 1: Náklady na palivo", ConsoleColor.Blue);
            Fuel fuelCalculator = new Fuel();
            fuelCalculator.CalculateFuel();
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
            
            break;
        case "2":
            UI.colorText("Zvolili jste možnost 2: Zobrazit statistiky", ConsoleColor.Blue);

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
            break;
        case "3":
            UI.colorText("Zvolili jste možnost 3: Vypsat historii", ConsoleColor.Blue);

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
            break;
        case "4":
            UI.colorText("Zvolili jste možnost 4: Zapsat údaje auta", ConsoleColor.Blue);
            Car car = new Car();
            car.DisplayCarInfo();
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
            break;
        case "5":
            UI.colorText("Zvolili jste možnost 5: Upravit údaje auta", ConsoleColor.Blue);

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
            break;
        case "6":
            UI.colorText("Ukončuji program... Stiskněte libovolnou klávesu", ConsoleColor.Red);
            again = "n";
            break;
        default:
            UI.colorText("Neplatná volba. Zkuste to znovu.", ConsoleColor.DarkRed);
            break;
    }
}


Console.ReadKey();


public static class UI
{
    public static void colorText(string text, ConsoleColor color)
{
    Console.ForegroundColor = color;
    Console.WriteLine(text);
    Console.ResetColor();
}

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

}

