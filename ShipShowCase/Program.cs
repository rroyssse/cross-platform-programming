using ShipLibrary;

class Program
{
    static void Main(string[] args)
    {
        CargoShip cargoShip = new CargoShip(
            "Ocean Carrier",
            "Вантажний корабель",
            "Одеса",
            45000,
            "Іваненко Петро Іванович",
            35,
            new DateTime(2015, 6, 12),
            12000,
            18,
            "Контейнери",
            25000
        );

        CruiseLiner cruiseLiner = new CruiseLiner(
            "Sea Dream",
            "Круїзний лайнер",
            "Барселона",
            70000,
            "Петренко Андрій Миколайович",
            120,
            new DateTime(2018, 4, 20),
            25000,
            22,
            850,
            150
        );

        Console.WriteLine("Інформація про вантажний корабель:");
        Console.WriteLine(cargoShip.GetInfo());

        cargoShip.ChangeSpeed(5);
        Console.WriteLine($"Швидкість після збільшення: {cargoShip.CurrentSpeed} вузлів");

        Console.WriteLine();

        Console.WriteLine("Інформація про круїзний лайнер:");
        Console.WriteLine(cruiseLiner.GetInfo());

        cruiseLiner.ChangeSpeed(-10);
        Console.WriteLine($"Швидкість після зменшення: {cruiseLiner.CurrentSpeed} вузлів");
    }
}