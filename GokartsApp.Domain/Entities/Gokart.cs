using GokartsApp.Domain.Enums;

namespace GokartsApp.Domain.Entities;

public class Gokart
{
    public const int MaxHorsePower = 25;
    public Guid IdGokart { get; private set; }
    public int Number { get; private set; }
    public int HorsePower { get; private set; }
    public RideTimes RideTime { get; private set; }
    public DateTime RideStartTime { get; private set; }
    public bool IsRiding { get; private set; }
    public string AdditionalNote { get; private set; } = string.Empty;

    public static Gokart Create(
        int number,
        int horsePower,
        RideTimes rideTime,
        string additionalNote
    )
    {
        return new Gokart
        {
            IdGokart = Guid.NewGuid(),
            Number = number,
            HorsePower = horsePower,
            RideTime = rideTime,
            RideStartTime = DateTime.UtcNow,
            IsRiding = true,
            AdditionalNote = additionalNote
        };
    }

    public void SetIsRiding(
        bool isRiding
    )
    {
        if (isRiding == IsRiding)
        {
            throw new Exception("Gokart is already of the track.");
        }

        IsRiding = isRiding;
    }
}