namespace KartRental;

// Given. Step 2: only vehicles that need electricity have this.
public interface IElectric
{
    int Watts { get; }
}
