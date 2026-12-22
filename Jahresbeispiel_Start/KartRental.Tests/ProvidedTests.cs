using KartRental;

namespace KartRental.Tests;

// Given tests. Do not change them. Your own tests go into MyTests.cs.
public class ProvidedTests
{
    // Kart 10 laps = 40 coins, bike 8 laps in one ride = 18 coins, ATV 2 laps at 15 coins = 30 coins. Together 88 coins.
    private static Garage SampleGarage()
    {
        var kart = new Kart("K-07", "Mario");
        var bike = new Bike("B-12", "Peach");
        var atv = new Atv("Q-03", "Bowser", 15);
        kart.Rent(10);
        bike.Rent(8);
        atv.Rent(2);
        var garage = new Garage();
        garage.Add(kart);
        garage.Add(bike);
        garage.Add(atv);
        return garage;
    }

    private static Garage GarageWith(int karts, int bikes, int atvs)
    {
        var garage = new Garage();
        for (int i = 1; i <= karts; i++)
        {
            garage.Add(new Kart("K-0" + i, "Driver"));
        }
        for (int i = 1; i <= bikes; i++)
        {
            garage.Add(new Bike("B-0" + i, "Driver"));
        }
        for (int i = 1; i <= atvs; i++)
        {
            garage.Add(new Atv("Q-0" + i, "Driver"));
        }
        return garage;
    }

    private static Atv LapsFor(string number, int coins)
    {
        var vehicle = new Atv(number, "Driver", coins);
        vehicle.Rent(1);
        return vehicle;
    }

    private static string Numbers(AVehicle[] vehicles) => string.Join(" ", vehicles.Select(s => s.Number));

    // ---------- Step 1: three kinds of vehicles ----------

    [Test]
    public void Step1_Kart_ThreeLaps_12Coins()
    {
        var kart = new Kart("K-07", "Mario");

        Assert.That(kart.PriceFor(3), Is.EqualTo(12));
    }

    [Test]
    public void Step1_Bike_FourLaps_9Coins()
    {
        var bike = new Bike("B-12", "Peach");

        Assert.That(bike.PriceFor(4), Is.EqualTo(9));
    }

    [Test]
    public void Step1_Bike_FreeLapOnlyInOneRide()
    {
        var twoRides = new Bike("B-12", "Peach");
        twoRides.Rent(3);
        twoRides.Rent(3);
        var oneRide = new Bike("B-13", "Peach");
        oneRide.Rent(6);

        Assert.That(twoRides.Coins, Is.EqualTo(18));
        Assert.That(oneRide.Coins, Is.EqualTo(15));
    }

    [Test]
    public void Step1_Atv_OwnPrice()
    {
        var atv = new Atv("Q-03", "Bowser", 15);

        Assert.That(atv.PriceFor(2), Is.EqualTo(30));
    }

    [Test]
    public void Step1_Atv_WithoutPrice_12Coins()
    {
        var atv = new Atv("Q-04", "Toad");

        Assert.That(atv.LapPrice, Is.EqualTo(12));
        Assert.That(atv.PriceFor(1), Is.EqualTo(12));
    }

    [Test]
    public void Step1_Sell_AddsUp()
    {
        var kart = new Kart("K-07", "Mario");
        kart.Rent(2);
        kart.Rent(3);

        Assert.That(kart.Laps, Is.EqualTo(5));
        Assert.That(kart.Coins, Is.EqualTo(20));
    }

    [Test]
    public void Step1_Garage_TotalCoins_88()
    {
        Assert.That(SampleGarage().TotalCoins(), Is.EqualTo(88));
    }

    // ---------- Step 2: interface IElectric ----------

    [Test]
    public void Step2_Kart_Needs3000Watts()
    {
        AVehicle kart = new Kart("K-07", "Mario");

        Assert.That(kart, Is.InstanceOf<IElectric>());
        Assert.That(((IElectric)kart).Watts, Is.EqualTo(3000));
    }

    [Test]
    public void Step2_Bike_Needs2000Watts()
    {
        AVehicle bike = new Bike("B-12", "Peach");

        Assert.That(bike, Is.InstanceOf<IElectric>());
        Assert.That(((IElectric)bike).Watts, Is.EqualTo(2000));
    }

    [Test]
    public void Step2_Atv_NeedsNoPower()
    {
        AVehicle atv = new Atv("Q-03", "Bowser");

        Assert.That(atv, Is.Not.InstanceOf<IElectric>());
    }

    [Test]
    public void Step2_TotalWatts_SampleGarage_5000()
    {
        Assert.That(SampleGarage().TotalWatts(), Is.EqualTo(5000));
    }

    [TestCase(2, 2, 0, true)]    // exactly 10000 watts
    [TestCase(0, 5, 3, true)]    // 10000 watts, ATVs need nothing
    [TestCase(3, 1, 0, false)]   // 11000 watts
    [TestCase(0, 0, 9, true)]
    public void Step2_PowerOk(int karts, int bikes, int atvs, bool expected)
    {
        Garage garage = GarageWith(karts, bikes, atvs);

        Assert.That(garage.PowerOk(), Is.EqualTo(expected));
    }

    // ---------- Step 3: vehicle number with Regex ----------

    [TestCase("K-07")]
    [TestCase("B-12")]
    [TestCase("Q-40")]
    public void Step3_IsValid_Fits(string number)
    {
        Assert.That(VehicleNumber.IsValid(number), Is.True);
    }

    [TestCase("K7")]
    [TestCase("k-07")]
    [TestCase("X-07")]
    [TestCase("K-007")]
    [TestCase("KB-07")]
    [TestCase("K-07 ")]
    [TestCase("")]
    public void Step3_IsValid_DoesNotFit(string number)
    {
        Assert.That(VehicleNumber.IsValid(number), Is.False);
    }

    [Test]
    public void Step3_NewVehicle_WrongNumber_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Kart("K7", "Mario"));
    }

    // ---------- Step 4: generic class ItemBox<T> ----------

    [Test]
    public void Step4_NewItemBox_IsEmpty()
    {
        var box = new ItemBox<string>(3);

        Assert.That(box.Count, Is.EqualTo(0));
        Assert.That(box.IsFull, Is.False);
    }

    [Test]
    public void Step4_Take_GivesTheLastOne()
    {
        var box = new ItemBox<string>(3);
        box.Put("banana");
        box.Put("green shell");

        Assert.That(box.Take(), Is.EqualTo("green shell"));
        Assert.That(box.Count, Is.EqualTo(1));
    }

    [Test]
    public void Step4_TwoOfTwo_IsFull()
    {
        var box = new ItemBox<string>(2);
        box.Put("banana");
        box.Put("mushroom");

        Assert.That(box.IsFull, Is.True);
    }

    [Test]
    public void Step4_PutIntoFullItemBox_Throws()
    {
        var box = new ItemBox<string>(1);
        box.Put("banana");

        Assert.Throws<InvalidOperationException>(() => box.Put("mushroom"));
    }

    [Test]
    public void Step4_ItemBoxOfInt_TakePlusOne()
    {
        var box = new ItemBox<int>(5);
        box.Put(41);

        Assert.That(box.Take() + 1, Is.EqualTo(42));
    }

    [Test]
    public void Step4_CapacityZero_Throws()
    {
        Assert.Throws<ArgumentException>(() => new ItemBox<int>(0));
    }

    // ---------- Step 5: recursion ----------

    [TestCase(1, "#")]
    [TestCase(3, "#-#-#")]
    public void Step5_Flags(int flags, string expected)
    {
        Assert.That(Track.Flags(flags), Is.EqualTo(expected));
    }

    [Test]
    public void Step5_Flags_NoFlags_Throws()
    {
        Assert.Throws<ArgumentException>(() => Track.Flags(0));
    }

    [Test]
    public void Step5_CoinsFrom0_IsTheTotal()
    {
        Assert.That(SampleGarage().CoinsFrom(0), Is.EqualTo(88));
    }

    [Test]
    public void Step5_CoinsFromLastVehicle()
    {
        Assert.That(SampleGarage().CoinsFrom(2), Is.EqualTo(30));
    }

    [Test]
    public void Step5_CoinsFrom_BehindTheLastVehicle_0()
    {
        Assert.That(SampleGarage().CoinsFrom(3), Is.EqualTo(0));
    }

    // ---------- Step 6 (after 12.01.): Merge-Sort by coins, highest first ----------

    [Ignore("Schritt 6 erst nach Nr. 12 Merge-Sort (12.01.)")]
    [Test]
    public void Step6_Merge_TwoRankings()
    {
        AVehicle[] left = [LapsFor("Q-01", 40), LapsFor("Q-02", 30)];
        AVehicle[] right = [LapsFor("Q-03", 35), LapsFor("Q-04", 10)];

        Assert.That(Numbers(Ranking.Merge(left, right)), Is.EqualTo("Q-01 Q-03 Q-02 Q-04"));
    }

    [Ignore("Schritt 6 erst nach Nr. 12 Merge-Sort (12.01.)")]
    [Test]
    public void Step6_Merge_LeftEmpty()
    {
        AVehicle[] right = [LapsFor("Q-03", 35), LapsFor("Q-04", 10)];

        Assert.That(Numbers(Ranking.Merge([], right)), Is.EqualTo("Q-03 Q-04"));
    }

    [Ignore("Schritt 6 erst nach Nr. 12 Merge-Sort (12.01.)")]
    [Test]
    public void Step6_Merge_SameCoins_LeftStaysFirst()
    {
        AVehicle[] left = [LapsFor("Q-01", 30)];
        AVehicle[] right = [LapsFor("Q-02", 30)];

        Assert.That(Numbers(Ranking.Merge(left, right)), Is.EqualTo("Q-01 Q-02"));
    }

    [Ignore("Schritt 6 erst nach Nr. 12 Merge-Sort (12.01.)")]
    [Test]
    public void Step6_MergeSort_SampleGarage()
    {
        Assert.That(Numbers(SampleGarage().RankingByCoins()), Is.EqualTo("K-07 Q-03 B-12"));
    }

    [Ignore("Schritt 6 erst nach Nr. 12 Merge-Sort (12.01.)")]
    [Test]
    public void Step6_MergeSort_SameCoins_KeepsOrder()
    {
        // Q-01 came first, then Q-02 ... Same coins: the one that came first stays first.
        AVehicle[] vehicles =
        [
            LapsFor("Q-01", 20), LapsFor("Q-02", 50), LapsFor("Q-03", 20), LapsFor("Q-04", 35),
            LapsFor("Q-05", 50), LapsFor("Q-06", 20), LapsFor("Q-07", 35)
        ];

        Assert.That(Numbers(Ranking.MergeSort(vehicles)), Is.EqualTo("Q-02 Q-05 Q-04 Q-07 Q-01 Q-03 Q-06"));
    }

    [Ignore("Schritt 6 erst nach Nr. 12 Merge-Sort (12.01.)")]
    [Test]
    public void Step6_MergeSort_Empty()
    {
        Assert.That(Ranking.MergeSort([]), Is.Empty);
    }

    // ---------- Step 7: Binary Search by vehicle number ----------

    private static AVehicle[] Directory()
    {
        var garage = new Garage();
        string[] numbers = ["B-12", "K-01", "Q-11", "B-30", "K-07", "Q-03", "B-02"];
        foreach (string number in numbers)
        {
            garage.Add(new Atv(number, "Driver " + number));
        }
        return garage.ByNumber(); // B-02 B-12 B-30 K-01 K-07 Q-03 Q-11
    }

    [TestCase("B-02", 0)]
    [TestCase("B-30", 2)]
    [TestCase("K-07", 4)]
    [TestCase("Q-11", 6)]
    public void Step7_IndexOfNumber_Found(string number, int expected)
    {
        AVehicle[] sorted = Directory();

        Assert.That(Search.IndexOfNumber(sorted, number, 0, sorted.Length - 1), Is.EqualTo(expected));
    }

    [TestCase("B-01")]
    [TestCase("K-05")]
    [TestCase("Q-99")]
    public void Step7_IndexOfNumber_Missing(string number)
    {
        AVehicle[] sorted = Directory();

        Assert.That(Search.IndexOfNumber(sorted, number, 0, sorted.Length - 1), Is.EqualTo(-1));
    }

    [Test]
    public void Step7_Find_GivesTheVehicle()
    {
        AVehicle? found = SampleGarage().Find("B-12");

        Assert.That(found, Is.Not.Null);
        Assert.That(found!.Driver, Is.EqualTo("Peach"));
    }

    [Test]
    public void Step7_Find_Missing_IsNull()
    {
        Assert.That(SampleGarage().Find("Q-13"), Is.Null);
    }

    // ---------- Step 8: find the bug with a breakpoint ----------

    [Test]
    public void Step8_BestVehicle_InTheMiddle()
    {
        var garage = new Garage();
        garage.Add(LapsFor("Q-01", 20));
        garage.Add(LapsFor("Q-02", 50));
        garage.Add(LapsFor("Q-03", 30));

        Assert.That(garage.BestVehicle().Number, Is.EqualTo("Q-02"));
    }

    [Test]
    public void Step8_BestVehicle_AtTheEnd()
    {
        var garage = new Garage();
        garage.Add(LapsFor("Q-01", 20));
        garage.Add(LapsFor("Q-02", 30));
        garage.Add(LapsFor("Q-03", 50));

        Assert.That(garage.BestVehicle().Number, Is.EqualTo("Q-03"));
    }
}
