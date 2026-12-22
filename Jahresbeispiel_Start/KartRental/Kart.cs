namespace KartRental;

// Step 1: a kart costs 4 coins per lap.
// Step 2: its charging station needs 3000 watts.
public class Kart : AVehicle
{
    public Kart(string number, string driver) : base(number, driver)
    {
    }

    public override int PriceFor(int laps)
    {
        throw new NotImplementedException(); // Step 1
    }
}
