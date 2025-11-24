using TurboKartingApp.Domain.Enums;

namespace TurboKartingApp.Domain.Entities;

public class Ride
{
    // Properties.
    public Guid IdRide { get; private set; }
    public RideTimes RideTime { get; private set; }
    public DateTime RideStartTime { get; private set; }
    public string EmployeeNote { get; private set; }

    // Navigation properties.
    public Guid IdGokart { get; set; }
    public Gokart Gokart { get; set; }

    public Guid IdRideStatus { get; set; }
    public RideStatus RideStatus { get; set; }

    // Factory methods.
    public static Ride Create(
        RideTimes rideTime,
        string rideNote,
        Guid idGokart,
        Guid idRideStatus
    )
    {
        return new Ride
        {
            IdRide = Guid.NewGuid(),
            RideTime = rideTime,
            RideStartTime = DateTime.UtcNow,
            EmployeeNote = rideNote,
            IdGokart = idGokart,
            IdRideStatus = idRideStatus
        };
    }

    public static Ride CreateWithDate(
        RideTimes rideTime,
        DateTime rideStartTime,
        string rideNote,
        Guid idGokart,
        Guid idRideStatus
    )
    {
        return new Ride
        {
            IdRide = Guid.NewGuid(),
            RideTime = rideTime,
            RideStartTime = rideStartTime,
            EmployeeNote = rideNote,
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