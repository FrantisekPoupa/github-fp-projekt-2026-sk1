public class Fuel
{
    public void CalculateFuel()
    {
        string carName = "Bez auta";

        if (Record.Records.Count > 0)
        {
            UI.colorText("Vyberte auto pro tento výpočet:", ConsoleColor.Yellow);
            for (int i = 0; i < Record.Records.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Record.Records[i].Brand} {Record.Records[i].Model} ({Record.Records[i].Year})");
            }

            int volba = UI.ReadInt("Číslo auta (0 = bez auta): ", 0, Record.Records.Count);
            if (volba > 0)
            {
                var vybrane = Record.Records[volba - 1];
                carName = $"{vybrane.Brand} {vybrane.Model}";
            }
        }
        DateTime tripDate = UI.ReadDate("Datum jízdy (dd.MM.rrrr, Enter = dnes): ");
        double distance = UI.ReadDouble("Zadejte počet ujetých kilometrů: ");
        double fuelConsumption = UI.ReadDouble("Zadejte spotřebu paliva (l/100 km): ");
        double fuelPrice = UI.ReadDouble("Zadejte cenu paliva za litr: ");

        double totalFuelCost = (distance / 100) * fuelConsumption * fuelPrice;

        UI.colorText($"Celkové náklady na palivo ({carName}): {totalFuelCost:F2} Kč", ConsoleColor.Green);

        FuelRecord.History.Add(new FuelRecord
        {
            CarName = carName,
            Date = tripDate,
            Distance = distance,
            Consumption = fuelConsumption,
            TotalCost = totalFuelCost
        });
        FuelRecord.Save();
        UI.colorText("Výpočet byl uložen do historie.", ConsoleColor.DarkGreen);
    }
}