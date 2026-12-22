namespace KartRental;

// Step 1: a bike costs 3 coins per lap, every 4th lap of one ride is free.
// Step 2: its charging station needs 2000 watts.
public class Bike : AVehicle
{
    public Bike(string number, string driver) : base(number, driver)
    {
    }

    public override int PriceFor(int laps)
    {
        throw new NotImplementedException(); // Step 1
    }
}
