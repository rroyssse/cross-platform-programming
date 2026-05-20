namespace ShipLibrary;

public class CruiseLiner : Ship
{
    public int OccupiedSeats { get; set; }
    public int FreeSeats { get; set; }

    public CruiseLiner(
        string name,
        string type,
        string homePort,
        double displacement,
        string captainFullName,
        int crewCount,
        DateTime launchDate,
        double enginePower,
        double currentSpeed,
        int occupiedSeats,
        int freeSeats)
        : base(name, type, homePort, displacement, captainFullName, crewCount, launchDate, enginePower, currentSpeed)
    {
        OccupiedSeats = occupiedSeats;
        FreeSeats = freeSeats;
    }

    public int GetTotalSeats()
    {
        return OccupiedSeats + FreeSeats;
    }

    public override string GetInfo()
    {
        return base.GetInfo() +
               $", Зайнятих місць: {OccupiedSeats}, Вільних місць: {FreeSeats}, " +
               $"Загальна кількість місць: {GetTotalSeats()}";
    }
}