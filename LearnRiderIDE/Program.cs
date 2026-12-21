using LearnRiderIDE;
using LearnRiderIDE.Models;

var audi = new Audi(2017, "A4", true);
var bmw = new Bmw(2019, "X3", true);
var i4 = new Bmw(2025, "i4", false);
var cars = new List<Car>
{
    audi,
    bmw,
    i4
};

foreach (var car in cars)
{
    Console.WriteLine( car.ToString());
}

