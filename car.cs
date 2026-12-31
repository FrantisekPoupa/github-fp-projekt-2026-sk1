public class Car
{
    public void DisplayCarInfo()
    {
        string fuelType = "";
        
        // Získání značky auta
            UI.colorText("Zadejte značku auta: ", ConsoleColor.Yellow);
            string brand = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(brand))
            {
                UI.colorText("Značka auta nemůže být prázdná. Zadejte značku znovu: ", ConsoleColor.Red);
                brand = Console.ReadLine();
            }
        // Získání modelu auta
            UI.colorText("Zadejte model auta: ", ConsoleColor.Yellow);
            string model = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(model))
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
            int horsepower = (int)(power * 1.35962); // Převod výkonu z kW na HP

        // Získání druhu paliva a dalších informací o pohonu

            while (true)
            {
                UI.colorText("Zadejte druh paliva (benzín, nafta, elektro): ", ConsoleColor.Yellow);
                string input = Console.ReadLine()?.Trim().ToLower();

                if (input == "benzin" || input == "benzín")
                {
                    UI.colorText("Má vozidlo pohon na LPG nebo CNG? Pokud ne, stiskněte Enter.", ConsoleColor.DarkGreen);
                    string hasLpgCng = Console.ReadLine()?.Trim().ToLower();
                    if (hasLpgCng == "lpg")
                        fuelType = "Benzín (LPG)";
                    else if (hasLpgCng == "cng")
                        fuelType = "Benzín (CNG)";
                    else
                        fuelType = "Benzín";
                    break;
                }
                else if (input == "elektro")
                {
                    fuelType = UI.ReadYesNo("Je vozidlo hybridní? (a/n): ")
                        ? "Elektro (hybridní)"
                        : "Elektro (plně elektrické)";
                    break;
                }
                else if (input == "nafta")
                {
                    fuelType = "Nafta";
                    break;
                }
                else
                {
                    UI.colorText("Neplatná volba. Zvolte 'benzín', 'nafta' nebo 'elektro'.", ConsoleColor.Red);
                }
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
