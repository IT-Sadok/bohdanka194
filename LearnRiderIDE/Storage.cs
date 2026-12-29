using System.Text.Json;

namespace LearnRiderIDE;

public static class Storage
{
    private static readonly JsonSerializerOptions Options = new(){WriteIndented = true};
    
    public static CarMarket GetFromFile(string fileName)
    {
        CarMarketData? carsData = null;
        if (File.Exists(fileName))
        {
            try
            {
                var json = File.ReadAllText(fileName);
                carsData = JsonSerializer.Deserialize<CarMarketData>(json);
            }
            catch (Exception ex) when (ex is JsonException
                                           or NotSupportedException
                                           or IOException
                                           or UnauthorizedAccessException)
            {
                var reason = ex switch
                {
                    JsonException => "the JSON is invalid",
                    NotSupportedException => "a type can't be deserialized (maybe a car without $type)",
                    _ => ex.Message
                };

                Console.WriteLine($"Starting with an empty list of cars. Could not load '{fileName}'. ({reason})");
            }
        }
        
        if (carsData?.Cars == null)
        {
            return new CarMarket();
        }

        var carList = carsData.Cars.Where(c => c != null).ToList();
        var maxId = carList.Any()? carList.Max(c => c.Id): default;
        var latestId = carsData.LatestId > maxId? carsData.LatestId : maxId;
        
        return new CarMarket(latestId, carList);
    }
    
    public static bool SaveToFile(string fileName, CarMarket carMarket)
    {
        var data = new CarMarketData(carMarket.LatestId, carMarket.GetAll().ToList());
        try
        {
            var json = JsonSerializer.Serialize(data, Options);
            File.WriteAllText(fileName, json);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Could not save '{fileName}': {ex.Message}");
            return false;
        }
    }
}