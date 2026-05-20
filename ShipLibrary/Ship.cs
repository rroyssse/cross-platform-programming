namespace ShipLibrary;

public class Ship
{
    public string Name { get; set; }
    public string Type { get; set; }
    public string HomePort { get; set; }
    public double Displacement { get; set; }
    public string CaptainFullName { get; set; }
    public int CrewCount { get; set; }
    public DateTime LaunchDate { get; set; }
    public double EnginePower { get; set; }
    public double CurrentSpeed { get; private set; }

    public Ship(
        string name,
        string type,
        string homePort,
        double displacement,
        string captainFullName,
        int crewCount,
        DateTime launchDate,
        double enginePower,
        double currentSpeed)
    {
        Name = name;
        Type = type;
        HomePort = homePort;
        Displacement = displacement;
        CaptainFullName = captainFullName;
        CrewCount = crewCount;
        LaunchDate = launchDate;
        EnginePower = enginePower;
        CurrentSpeed = currentSpeed;
    }

    public void ChangeSpeed(double value)
    {
        CurrentSpeed += value;

        if (CurrentSpeed < 0)
        {
            CurrentSpeed = 0;
        }
    }

    public virtual string GetInfo()
    {
        return $"Назва: {Name}, Тип: {Type}, Порт приписки: {HomePort}, " +
               $"Водотоннажність: {Displacement} т, Капітан: {CaptainFullName}, " +
               $"Екіпаж: {CrewCount}, Дата спуску: {LaunchDate.ToShortDateString()}, " +
               $"Потужність двигуна: {EnginePower} кВт, Поточна швидкість: {CurrentSpeed} вузлів";
    }
}