namespace KartRental;

public class Garage
{
    public const int PowerLimit = 10000;   // watts for the whole garage

    private readonly List<AVehicle> vehicles = new List<AVehicle>();

    public int Count => vehicles.Count;

    public void Add(AVehicle vehicle)
    {
        vehicles.Add(vehicle);
    }

    // Step 1: the coins of all vehicles together.
    public int TotalCoins()
    {
        throw new NotImplementedException(); // Step 1
    }

    // Step 2: the watts of all vehicles that need power.
    public int TotalWatts()
    {
        throw new NotImplementedException(); // Step 2
    }

    // Step 2: true if the garage stays within the power limit.
    public bool PowerOk()
    {
        throw new NotImplementedException(); // Step 2
    }

    // Step 5: the coins of the vehicle at index and of all vehicles after it. Recursive, no loop.
    public int CoinsFrom(int index)
    {
        throw new NotImplementedException(); // Step 5
    }

    // Given. Step 6: uses your MergeSort.
    public AVehicle[] RankingByCoins()
    {
        return Ranking.MergeSort(vehicles.ToArray());
    }

    // Given. Step 7: all vehicles sorted by number.
    public AVehicle[] ByNumber()
    {
        return vehicles.OrderBy(vehicle => vehicle.Number, StringComparer.Ordinal).ToArray();
    }

    // Step 7: the vehicle with this number, or null if there is none. Use Search.IndexOfNumber.
    public AVehicle? Find(string number)
    {
        throw new NotImplementedException(); // Step 7
    }

    // Given. The vehicle with the most coins.
    public AVehicle BestVehicle()
    {
        AVehicle best = vehicles[0];
        for (int i = 1; i < vehicles.Count - 1; i++)
        {
            if (vehicles[i].Coins > best.Coins)
            {
                best = vehicles[i];
            }
        }
        return best;
    }
}
