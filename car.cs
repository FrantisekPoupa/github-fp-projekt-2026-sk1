public class Car
{
    public void DisplayCarInfo()
    {
        Console.WriteLine("Zadejte značku auta: ");
        string brand = Console.ReadLine();

        Console.WriteLine("Zadejte model auta: ");
        string model = Console.ReadLine();

        Console.WriteLine("Zadejte rok výroby auta: ");
        int year = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Zadejte výkon auta: ");
        int power = Convert.ToInt32(Console.ReadLine());
        int horsepower = (int)(power * 1.3596212); // Převod výkonu z kW na HP

        UI.colorText($"""
        Informace o autě: {brand} {model}
        Rok výroby: {year} 
        Výkon: {power} kW / {horsepower} HP
        """, ConsoleColor.Green);
    }
}