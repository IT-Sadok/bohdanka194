using LearnRiderIDE.Enums;

namespace LearnRiderIDE.Models;

public class Audi(string modelName, int year,CarBodyType bodyType, FuelType fuelType, bool isQuattro) 
    : Car(modelName, year, bodyType, fuelType)
{
    public bool IsQuattro { get; set; } = isQuattro;
    
    public override string ToString()
    {
        return base.ToString()  + ", IsQuattro: "+ IsQuattro;
    }
}