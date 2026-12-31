using System.Text.Json;

public class FuelRecord
{
    public string CarName { get; set; }
    public DateTime Date { get; set; }
    public double Distance { get; set; }
    public double Consumption { get; set; }
    public double TotalCost { get; set; }

    public static List<FuelRecord> History = new List<FuelRecord>();
    private static string cesta = "fuel_history.json";

    public static void Load()
    {
        if (!File.Exists(cesta)) return;
        string json = File.ReadAllText(cesta);
        if (string.IsNullOrWhiteSpace(json)) return; // Ochrana proti prázdnému souboru
        History = JsonSerializer.Deserialize<List<FuelRecord>>(json) ?? new List<FuelRecord>();
    }

    public static void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(cesta, JsonSerializer.Serialize(History, options));
    }
}