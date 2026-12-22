namespace KartRental;

// Given. A vehicle at the kart rental. Every kind of vehicle has its own prices.
public abstract class AVehicle
{
    public string Number { get; }   // e.g. "K-07"
    public string Driver { get; }
    public int Laps { get; private set; }      // laps rented so far
    public int Coins { get; private set; }   // coins earned so far

    protected AVehicle(string number, string driver)
    {
        // Step 3: throw an ArgumentException if the number is not valid (VehicleNumber.IsValid).
        if (string.IsNullOrWhiteSpace(driver))
        {
            throw new ArgumentException("Every vehicle needs a driver.");
        }
        Number = number;
        Driver = driver;
    }

    // What the given number of laps costs on this vehicle, in coins.
    public abstract int PriceFor(int laps);

    public void Rent(int laps)
    {
        if (laps <= 0)
        {
            throw new ArgumentException("You can only rent 1 lap or more.");
        }
        Laps += laps;
        Coins += PriceFor(laps);
    }

    public override string ToString() => $"{Number} {Driver} {Coins} coins";
}
