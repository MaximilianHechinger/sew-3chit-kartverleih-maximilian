using System.Text.RegularExpressions;

namespace KartRental;

// Step 3: a vehicle number is K, B or Q, a hyphen and exactly two digits: "K-07", "B-12", "Q-40".
public static class VehicleNumber
{
    public static bool IsValid(string number)
    {
        throw new NotImplementedException(); // Step 3: Regex.IsMatch(...)
    }
}
