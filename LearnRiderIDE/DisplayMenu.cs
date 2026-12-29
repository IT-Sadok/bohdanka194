using LearnRiderIDE.Enums;
using LearnRiderIDE.Models;
using static System.Int32;

namespace LearnRiderIDE;

public class DisplayMenu
{
    public void MainMenu(CarMarket carMarket)
    {
        while (true)
        {
            DisplayOptions();
            var input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    ShowAllCarsInfo(carMarket);
                    break;
                case "2":
                    AddCar(carMarket);
                    break;
                case "3":
                    ChangeYear(carMarket);
                    break;
                case "4":
                    DeleteCar(carMarket);
                    break;
                case "5":
                    ShowCarsPerFuelType(carMarket);
                    break;
                case "6":
                    var isSaved = Storage.SaveToFile(Constants.CarsJsonFileName, carMarket);
                    if (!isSaved)
                    {
                        Console.WriteLine("Exit without saving.");
                    }

                    return;
                default:
                    Console.WriteLine("Invalid input");
                    break;
            }
        }
    }

    private void DisplayOptions()
    {
        Console.WriteLine("Choose an option");
        Console.WriteLine("1. Show all cars.");
        Console.WriteLine("2. Add car");
        Console.WriteLine("3. Change the year");
        Console.WriteLine("4. Delete car");
        Console.WriteLine("5. Show how many cars per fuel type");
        Console.WriteLine("6. Exit");
    }

    private void ShowAllCarsInfo(CarMarket carMarket)
    {
        var cars = carMarket.GetAll();
        foreach (var car in cars)
            Console.WriteLine(car);
    }

    private void AddCar(CarMarket carMarket)
    {
        var modelName = InputModelName();
        var year = InputYear();
        var carBodyType = InputCarBodyType();
        var fuelType = InputFuelType();
        var isAllWheelDrive = InputIsAllWheelDrive();
        Console.WriteLine("Choose a brand. Press 1 for Audi, another value for BMW");
        if (Console.ReadLine() == "1")
        {
            carMarket.Add(new Audi(modelName, year, carBodyType, fuelType, isAllWheelDrive));
        }
        else
        {
            carMarket.Add(new Bmw(modelName, year, carBodyType, fuelType, isAllWheelDrive));
        }
    }

    private void ChangeYear(CarMarket carMarket)
    {
        Console.WriteLine("Please input recordId to change the year.");
        var input = Console.ReadLine();
        if (!TryParse(input, out var recordId))
        {
            Console.WriteLine($"Invalid id {input}.");
            return;
        }

        var car = carMarket.Find(recordId);
        if (car is null)
        {
            Console.WriteLine($"Car {recordId} not found.");
            return;
        }

        var newYear = InputYear();
        car.Year = newYear;
    }

    private void DeleteCar(CarMarket carMarket)
    {
        Console.WriteLine("Please input car id to delete.");
        var input = Console.ReadLine();
        var isCorrectId = TryParse(input, out var recordId);
        if (!isCorrectId)
        {
            Console.WriteLine($"Invalid id {input}.");
            return;
        }

        var isRemoved = carMarket.Remove(recordId);
        Console.WriteLine($"{(isRemoved ? $"Car {recordId} removed successfully" : $"Car {recordId} not found.")}");
    }

    private void ShowCarsPerFuelType(CarMarket carMarket)
    {
        var cars = carMarket.GetAll();
        var countPerFuelType = cars
            .GroupBy(c => c.FuelType)
            .Select(c => new { FuelType = c.Key, Count = c.Count() })
            .OrderBy(c => c.FuelType)
            .ToList();

        foreach (var item in countPerFuelType)
        {
            Console.WriteLine($"{item.Count} cars with {item.FuelType} fuel type.");
        }
    }

    private string InputModelName()
    {
        Console.WriteLine("Please input model name");
        return Console.ReadLine() ?? string.Empty;
    }

    private CarBodyType InputCarBodyType()
    {
        return ReadEnum<CarBodyType>($"Please input car body type.");
    }

    private FuelType InputFuelType()
    {
        return ReadEnum<FuelType>($"Please input fuel type.");
    }

    private bool InputIsAllWheelDrive()
    {
        Console.WriteLine("Press 1 if car is all wheel drive.");
        return Console.ReadLine() == "1";
    }

    // Works with any enum whose underlying type is int (the default)
    private static TEnum ReadEnum<TEnum>(string prompt) where TEnum : struct, Enum
    {
        while (true)
        {
            Console.WriteLine(prompt);
            foreach (TEnum option in Enum.GetValues<TEnum>())
            {
                Console.WriteLine($"  {Convert.ToInt32(option)} - {option}");
            }

            Console.Write("Enter a number: ");
            var input = Console.ReadLine();

            if (input is null)
            {
                throw new InvalidOperationException("No input available.");
            }

            if (!TryParse(input, out int number))
            {
                Console.WriteLine("Invalid input: please enter a whole number.\n");
                continue;
            }

            if (!Enum.IsDefined(typeof(TEnum), number))
            {
                Console.WriteLine($"{number} is not one of the options.\n");
                continue;
            }

            return (TEnum)Enum.ToObject(typeof(TEnum), number);
        }
    }

    private int InputYear()
    {
        Console.WriteLine("Please input year. Better 1950 and current year.");

        while (true)
        {
            var input = Console.ReadLine();
            if (input is null)
            {
                throw new InvalidOperationException("No input available.");
            }

            if (!TryParse(input, out int number) || number < 1950 || number > DateTime.Now.Year)
            {
                Console.WriteLine($"Invalid input: please enter a valid year of car from 1950 to {DateTime.Now.Year}.");
                continue;
            }

            return number;
        }
    }
}