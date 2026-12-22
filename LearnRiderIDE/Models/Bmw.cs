namespace LearnRiderIDE.Models;

public class Bmw(int year, string modelName, bool isXDrive) : Car(year, modelName)
{
    public bool IsXDrive { get; set; } = isXDrive;

    public override string ToString()
    {
        return base.ToString() + ", IsXDrive: "+ IsXDrive;
    }
    
}