namespace LearnRiderIDE;

public class CarMarket
{
    private int LatestId { get; set; }
    private readonly List<Car> _cars  = new();

    public void Add(Car car)
    {
        car.Id =  ++LatestId;
        _cars.Add(car);
    }

    public IReadOnlyList<Car> GetAll()
    {
        return _cars.AsReadOnly();
    }

    public Car? Find(int id)
    {
        return _cars.FirstOrDefault(c => c.Id == id);
    }
    
    public bool Remove(int id)
    {
        var car = Find(id);
        return car != null && _cars.Remove(car);
    }
}