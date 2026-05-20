namespace ShipLibrary;

public class CargoShip : Ship
{
    public string CargoType { get; set; }
    public double CargoCapacity { get; set; }

    public CargoShip(
        string name,
        string type,
        string homePort,
        double displacement,
        string captainFullName,
        int crewCount,
        DateTime launchDate,
        double enginePower,
        double currentSpeed,
        string cargoType,
        double cargoCapacity)
        : base(name, type, homePort, displacement, captainFullName, crewCount, launchDate, enginePower, currentSpeed)
    {
        CargoType = cargoType;
        CargoCapacity = cargoCapacity;
    }

    public override string GetInfo()
    {
        return base.GetInfo() +
               $", Тип вантажу: {CargoType}, Вантажомісткість: {CargoCapacity} т";
    }
}