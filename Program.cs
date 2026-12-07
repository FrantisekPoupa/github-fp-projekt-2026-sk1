string again = "a";

while (again.ToLower() == "a")
{
    Console.Clear();
    colorText("Kalkulačka pro náklady vozidla", ConsoleColor.Cyan);
        colorText("""
        Vyberte si možnost:
            1. Náklady na palivo
            2. Zobrazit statistiky
            3. Vypsat historii
            4. Uložené údaje auta
            5. Upravit údaje auta
            6. Ukončit program
        """, ConsoleColor.DarkCyan);
    Console.Write("Zadejte číslo volby: ");
    string volba = Console.ReadLine();
    
    
    switch (volba)
    {
        case "1":
            colorText("Zvolili jste možnost 1: Náklady na palivo", ConsoleColor.Blue);

            Console.WriteLine("Chcete pokračovat? (a/n): ");
            again = Console.ReadLine();
            break;
        case "2":
            colorText("Zvolili jste možnost 2: Zobrazit statistiky", ConsoleColor.Blue);

            Console.WriteLine("Chcete pokračovat? (a/n): ");
            again = Console.ReadLine();
            break;
        case "3":
            colorText("Zvolili jste možnost 3: Vypsat historii", ConsoleColor.Blue);

            Console.WriteLine("Chcete pokračovat? (a/n): ");
            again = Console.ReadLine();
            break;
        case "4":
            colorText("Zvolili jste možnost 4: Uložené údaje auta", ConsoleColor.Blue);

            Console.WriteLine("Chcete pokračovat? (a/n): ");
            again = Console.ReadLine();
            break;
        case "5":
            colorText("Zvolili jste možnost 5: Upravit údaje auta", ConsoleColor.Blue);

            Console.WriteLine("Chcete pokračovat? (a/n): ");
            again = Console.ReadLine();
            break;
        case "6":
            colorText("Ukončuji program... Stiskněte libovolnou klávesu", ConsoleColor.Red);
            again = "n";
            break;
        case "a":
            colorText("Zvolili jste možnost a: Zpět do hlavního menu", ConsoleColor.Blue);
            again = Console.ReadLine();
            break;
        default:
            colorText("Neplatná volba. Zkuste to znovu.", ConsoleColor.DarkRed);
            break;
    }
}


Console.ReadKey();

static void colorText(string text, ConsoleColor color)
{
    Console.ForegroundColor = color;
    Console.WriteLine(text);
    Console.ResetColor();
}