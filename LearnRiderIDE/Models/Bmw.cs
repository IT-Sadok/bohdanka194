using LearnRiderIDE.Enums;

namespace LearnRiderIDE.Models;

public class Bmw(string modelName, int year, CarBodyType bodyType, FuelType fuelType, bool isXDrive) 
    : Car(modelName, year, bodyType, fuelType)
{
    public bool IsXDrive { get; set; } = isXDrive;

    public override string ToString()
    {
        return base.ToString() + ", IsXDrive: "+ IsXDrive;
    }
    
}