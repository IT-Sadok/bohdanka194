using LearnRiderIDE.Enums;

namespace LearnRiderIDE;

public abstract class Car
{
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