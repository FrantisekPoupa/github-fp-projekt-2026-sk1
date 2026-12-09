public class Car
{
    public void DisplayCarInfo()
    {
        string fuelType = "";
        
        // Získání značky auta
            UI.colorText("Zadejte značku auta: ", ConsoleColor.Yellow);
            string brand = Console.ReadLine();
            if (brand.ToLower() == "")
        {
            UI.colorText("Značka auta nemůže být prázdná. Zadejte značku znovu: ", ConsoleColor.Red);
            brand = Console.ReadLine();
        }
        // Získání modelu auta
            UI.colorText("Zadejte model auta: ", ConsoleColor.Yellow);
            string model = Console.ReadLine();
            if (model.ToLower() == "")
        {
            UI.colorText("Model auta nemůže být prázdný. Zadejte model znovu: ", ConsoleColor.Red);
            model = Console.ReadLine();
        }
        // Získání roku výroby auta
            UI.colorText("Zadejte rok výroby auta: ", ConsoleColor.Yellow);
            int year;
            while (!int.TryParse(Console.ReadLine(), out year) || year <= 1900 || year > DateTime.Now.Year)
                {
                    UI.colorText($"To není platné číslo. Zadejte rok výroby znovu (od 1900 do {DateTime.Now.Year}): ", ConsoleColor.Red);
                }

        // Získání výkonu auta a převod na koně

            UI.colorText("Zadejte výkon auta: ", ConsoleColor.Yellow);
            double power;
            while (!double.TryParse(Console.ReadLine(), out power) || power <= 0)
                {
            UI.colorText("To není platné číslo. Zadejte výkon znovu: ", ConsoleColor.Red);
                }
            int horsepower = (int)(power * 1.3596212); // Převod výkonu z kW na HP

        // Získání druhu paliva a dalších informací o pohonu

            UI.colorText("Zadejte druh paliva (např. benzín, nafta, elektro): ", ConsoleColor.Yellow);
            fuelType = Console.ReadLine();
            if (fuelType.ToLower() == "benzin")
                {
                    UI.colorText("Má vozidlo pohon na lpg nebo cng? Pokud ne, stiskněte Enter.", ConsoleColor.DarkGreen);
                    string hasLpgCng = Console.ReadLine();
                    if (hasLpgCng.ToLower() == "lpg")
                    {
                        fuelType = "Benzín (LPG)";
                    }
                    else if (hasLpgCng.ToLower() == "cng")
                    {
                        fuelType = "Benzín (CNG)";
                    }
                } 
            else if (fuelType.ToLower() == "elektro")
            {
                UI.colorText("Je vozidlo hybridní? ano/ne", ConsoleColor.DarkGreen);
                string isHybrid = Console.ReadLine();
                if (isHybrid.ToLower() == "ano")
                {
                    fuelType = "Elektro (hybridní)";
                } 
                else if (isHybrid.ToLower() == "ne")
                {
                    fuelType = "Elektro (plně elektrické)";
                }
                else
                {
                    UI.colorText("Neplatná volba. Zvolte 'ano' nebo 'ne'.", ConsoleColor.Red);
                }
            } else if (fuelType.ToLower() == "nafta")
            {
                fuelType = "Nafta";
            } 
            else
            {
                UI.colorText("Neplatná volba. Zvolte 'benzin', 'nafta' nebo 'elektro'.", ConsoleColor.Red);
            }

        // Získání počtu najetých kilometrů

            UI.colorText("Zadejte počet najetých kilometrů: ", ConsoleColor.Yellow);
            double mileage;
            while (!double.TryParse(Console.ReadLine(), out mileage) || mileage < 0)
                {
                    UI.colorText("To není platné číslo. Zadejte počet najetých kilometrů znovu: ", ConsoleColor.Red);
                }
        
Console.WriteLine();

        // Výpis informací o vozidle

            UI.colorText("Informace o vozidle:", ConsoleColor.Yellow);
            UI.colorText($"""
                Značka: {brand} {model}
                Rok výroby: {year} 
                Výkon: {power} kW / {horsepower:F0} HP
                Druh paliva: {fuelType}
                Počet najetých kilometrů: {mileage} km
            """, ConsoleColor.Cyan);
            Record.Records.Add(new Record { 
                Brand = brand, 
                Model = model, 
                Year = year, 
                Power = power, 
                FuelType = fuelType, 
                Mileage = mileage });
            Record.Save();
        }
}
