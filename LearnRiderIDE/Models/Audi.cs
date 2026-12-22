namespace LearnRiderIDE.Models;

public class Audi(int year, string modelName, bool isQuattro) : Car(year, modelName)
{
    public bool IsQuattro { get; set; } = isQuattro;

    public override string ToString()
    {
        return base.ToString()  + ", IsQuattro: "+ IsQuattro;
    }
}