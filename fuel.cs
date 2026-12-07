public class Fuel
{
    public void CalculateFuel()
    {
        Console.WriteLine("Zadejte počet ujetých kilometrů: ");
        double distance = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("Zadejte spotřebu paliva (l/100 km): ");
    double fuelConsumption = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("Zadejte cenu paliva za litr: ");
    double fuelPrice = Convert.ToDouble(Console.ReadLine());

    double totalFuelCost = (distance / 100) * fuelConsumption * fuelPrice;

    Console.WriteLine($"Celkové náklady na palivo: {totalFuelCost:C}");
    }
}