namespace LearnRiderIDE;

public class CarMarket
{
    public int LatestId { get; private set; }
    private IList<Car> Cars { get; set; }

    public CarMarket()
    {
        Cars = new List<Car>();
    }
    
    public CarMarket(int latestId, IList<Car> cars)
    {
        LatestId = latestId;
        Cars = cars;
    }

    public void Add(Car car)
    {
        car.Id = ++LatestId;
        Cars.Add(car);
    }

    public IReadOnlyList<Car> GetAll()
    {
        return Cars.AsReadOnly();
    }

    public Car? Find(int id)
    {
        return Cars.FirstOrDefault(c => c.Id == id);
    }

    public bool Remove(int id)
    {
        var car = Find(id);
        return car != null && Cars.Remove(car);
    }
}