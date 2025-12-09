namespace TurboKartingApp.Domain.Entities;

public class RideStatus
{
    // Properties.
    public Guid IdRideStatus { get; private set; }
    public string Name { get; private set; }

    // Navigation properties.
    public ICollection<Ride> Rides { get; set; }

    // Factory methods.
    public static RideStatus Create(
        string name
    )
    {
        return new RideStatus
        {
            IdRideStatus = Guid.NewGuid(),
            Name = name
        };
    }
}