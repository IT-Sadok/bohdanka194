using System.Text.Json.Serialization;
using LearnRiderIDE.Enums;
using LearnRiderIDE.Models;

namespace LearnRiderIDE;

[JsonDerivedType(typeof(Audi),"audi")]
[JsonDerivedType(typeof(Bmw),"bmw")]
public abstract class Car
{
    [JsonInclude]
    public int Id { get; internal set; }
    public string ModelName { get; set; }
    public int Year { get; set; }
    public CarBodyType BodyType { get; set; }
    public FuelType FuelType { get; set; }

    protected Car(string modelName, int year, CarBodyType bodyType, FuelType fuelType)
    {
        ModelName = modelName;
        Year = year;
        BodyType = bodyType;
        FuelType = fuelType;
    }

    public override string ToString()
    {
        return "Id: " + Id + ", Brand: " + GetType().Name + ", ModelName: " + ModelName + ", Year: " + Year 
               + ", BodyType: " + BodyType 
               + ", FuelType: " + FuelType;
    }
}