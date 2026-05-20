using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShipLibrary;

namespace ShipLibraryTest;

[TestClass]
public class UnitTest1
{
    [TestMethod]
    public void ShipConstructor_ShouldInitializeProperties()
    {
        Ship ship = new Ship(
            "Test Ship",
            "Корабель",
            "Одеса",
            10000,
            "Іваненко Іван Іванович",
            20,
            new DateTime(2020, 1, 1),
            5000,
            15
        );

        Assert.AreEqual("Test Ship", ship.Name);
        Assert.AreEqual("Корабель", ship.Type);
        Assert.AreEqual("Одеса", ship.HomePort);
        Assert.AreEqual(10000, ship.Displacement);
        Assert.AreEqual("Іваненко Іван Іванович", ship.CaptainFullName);
        Assert.AreEqual(20, ship.CrewCount);
        Assert.AreEqual(new DateTime(2020, 1, 1), ship.LaunchDate);
        Assert.AreEqual(5000, ship.EnginePower);
        Assert.AreEqual(15, ship.CurrentSpeed);
    }

    [TestMethod]
    public void ChangeSpeed_ShouldIncreaseSpeed()
    {
        Ship ship = new Ship(
            "Test Ship",
            "Корабель",
            "Одеса",
            10000,
            "Іваненко Іван Іванович",
            20,
            new DateTime(2020, 1, 1),
            5000,
            15
        );

        ship.ChangeSpeed(5);

        Assert.AreEqual(20, ship.CurrentSpeed);
    }

    [TestMethod]
    public void ChangeSpeed_ShouldNotMakeSpeedNegative()
    {
        Ship ship = new Ship(
            "Test Ship",
            "Корабель",
            "Одеса",
            10000,
            "Іваненко Іван Іванович",
            20,
            new DateTime(2020, 1, 1),
            5000,
            10
        );

        ship.ChangeSpeed(-20);

        Assert.AreEqual(0, ship.CurrentSpeed);
    }

    [TestMethod]
    public void CargoShipConstructor_ShouldInitializeSpecificProperties()
    {
        CargoShip cargoShip = new CargoShip(
            "Cargo One",
            "Вантажний корабель",
            "Одеса",
            40000,
            "Петренко Петро Петрович",
            30,
            new DateTime(2019, 5, 10),
            10000,
            16,
            "Зерно",
            20000
        );

        Assert.AreEqual("Зерно", cargoShip.CargoType);
        Assert.AreEqual(20000, cargoShip.CargoCapacity);
        Assert.AreEqual("Cargo One", cargoShip.Name);
    }

    [TestMethod]
    public void CruiseLiner_ShouldCalculateTotalSeats()
    {
        CruiseLiner cruiseLiner = new CruiseLiner(
            "Cruise One",
            "Круїзний лайнер",
            "Барселона",
            60000,
            "Сидоренко Сергій Сергійович",
            100,
            new DateTime(2021, 7, 15),
            20000,
            20,
            700,
            300
        );

        Assert.AreEqual(1000, cruiseLiner.GetTotalSeats());
    }
}