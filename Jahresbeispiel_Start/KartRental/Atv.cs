namespace KartRental;

// Step 1: every ATV has its own price per lap. Without a price it is 12 coins.
// Runs on petrol, needs no charging.
public class Atv : AVehicle
{
    public int LapPrice { get; }

    public Atv(string number, string driver, int lapPrice) : base(number, driver)
    {
        // Step 1: ArgumentException if lapPrice is 0 or less, otherwise store it in LapPrice
    }

    // Step 1: this constructor must call the other one with the price 12. Use : this(...) instead of : base(...)
    public Atv(string number, string driver) : base(number, driver)
    {
    }

    public override int PriceFor(int laps)
    {
        throw new NotImplementedException(); // Step 1
    }
}
