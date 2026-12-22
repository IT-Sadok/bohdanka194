namespace LearnRiderIDE;

public abstract class Car
{
    public string ModelName { get; init; }
    public int Year { get; set; }

    public override string ToString()
    {
        return "ModelName: " + ModelName + ", Year: " + Year;
    }

    protected Car(int year, string modelName)
    {
        Year = year;
        ModelName = modelName;
    }
}