using KartRental;

// Try your classes here: dotnet run --project KartRental
// Remove the // in front of the lines of a step once its tests are green.

var kart = new Kart("K-01", "Mario");
var bike = new Bike("B-02", "Peach");
var atv = new Atv("Q-03", "Bowser", 15);

var garage = new Garage();
garage.Add(kart);
garage.Add(bike);
garage.Add(atv);
Console.WriteLine("Vehicles: " + garage.Count);

// Step 1
// kart.Rent(10);
// bike.Rent(4);
// atv.Rent(2);
// Console.WriteLine("Coins: " + garage.TotalCoins() + " coins");

// Step 2
// Console.WriteLine("Watts: " + garage.TotalWatts() + ", ok: " + garage.PowerOk());

// Step 5
// Console.WriteLine(Track.Flags(5));

// Step 6
// foreach (AVehicle vehicle in garage.RankingByCoins())
// {
//     Console.WriteLine(vehicle);
// }

// Step 7
// Console.WriteLine(garage.Find("B-02"));
