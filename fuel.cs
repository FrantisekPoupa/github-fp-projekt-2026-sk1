public class Fuel
{
    public void CalculateFuel()
{
    double distance;
    Console.Write("Zadejte počet ujetých kilometrů: ");
    while (!double.TryParse(Console.ReadLine(), out distance) || distance <= 0)
    {
        UI.colorText("To není platné číslo. Zadejte kilometry znovu: ", ConsoleColor.Red);
    }

    double fuelConsumption;
    Console.Write("Zadejte spotřebu paliva (l/100 km): ");
    while (!double.TryParse(Console.ReadLine(), out fuelConsumption) || fuelConsumption <= 0)
    {
        UI.colorText("To není platné číslo. Zadejte spotřebu znovu: ", ConsoleColor.Red);
    }

    double fuelPrice;
    Console.Write("Zadejte cenu paliva za litr: ");
    while (!double.TryParse(Console.ReadLine(), out fuelPrice) || fuelPrice <= 0)
    {
        UI.colorText("To není platné číslo. Zadejte cenu znovu: ", ConsoleColor.Red);
    }

    double totalFuelCost = (distance / 100) * fuelConsumption * fuelPrice;

    Console.WriteLine($"Celkové náklady na palivo: {totalFuelCost:F2} Kč");
}
}