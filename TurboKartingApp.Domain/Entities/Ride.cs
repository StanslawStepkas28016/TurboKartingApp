using TurboKartingApp.Domain.Enums;

namespace TurboKartingApp.Domain.Entities;

public class Ride
{
    // Properties.
    public Guid IdRide { get; private set; }
    public RideTimes RideTime { get; private set; }
    public DateTime RideStartTime { get; private set; }
    public int HorsePowerPerRide { get; set; }
    public string EmployeeNote { get; private set; }

    // Navigation properties.
    public Guid IdGokart { get; set; }
    public Gokart Gokart { get; set; }

    public Guid IdRideStatus { get; set; }
    public RideStatus RideStatus { get; set; }

    // Factory methods.
    public static Ride Create(
        RideTimes rideTime,
        int horsePowerPerRide,
        string employeeNote,
        Guid idGokart,
        Guid idRideStatus
    )
    {
        return new Ride
        {
            IdRide = Guid.NewGuid(),
            RideTime = rideTime,
            RideStartTime = DateTime.UtcNow,
            HorsePowerPerRide = horsePowerPerRide,
            EmployeeNote = employeeNote,
            IdGokart = idGokart,
            IdRideStatus = idRideStatus
        };
    }

    public static Ride CreateWithDate(
        RideTimes rideTime,
        DateTime rideStartTime,
        int horsePowerPerRide,
        string employeeNote,
        Guid idGokart,
        Guid idRideStatus
    )
    {
        return new Ride
        {
            IdRide = Guid.NewGuid(),
            RideTime = rideTime,
            RideStartTime = rideStartTime,
            HorsePowerPerRide = horsePowerPerRide,
            EmployeeNote = employeeNote,
            IdGokart = idGokart,
            IdRideStatus = idRideStatus
        };
    }

    public void SetEmployeeNote(
        string employeeNoteToSet
    )
    {
        EmployeeNote = employeeNoteToSet;
    }

    public void SetStatus(
        Guid idRideStatus
    )
    {
        IdRideStatus = idRideStatus;
    }
}