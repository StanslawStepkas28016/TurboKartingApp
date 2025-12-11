namespace TurboKartingApp.Domain.Entities;

public class Gokart
{
    // Constants.
    public const int MaxHorsePower = 25;
    public const int MinHorsePower = 1;

    // Properties.
    public Guid IdGokart { get; private set; }
    public int Number { get; private set; }
    public int HorsePower { get; private set; }
    public string MechanicalNote { get; private set; }

    // Navigation properties.
    public Guid IdGokartStatus { get; set; }
    public GokartStatus GokartStatus { get; set; }

    public ICollection<Ride> Rides { get; set; }

    // Factory methods.
    public static Gokart Create(
        int number,
        int horsePower,
        string mechanicalNote,
        Guid idGokartStatus
    )
    {
        return new Gokart
        {
            IdGokart = Guid.NewGuid(),
            Number = number,
            HorsePower = horsePower,
            MechanicalNote = mechanicalNote,
            IdGokartStatus = idGokartStatus
        };
    }

    // Business logic methods.
    public void SetMechanicalNote(
        string mechanicalNoteToSet
    )
    {
        MechanicalNote = mechanicalNoteToSet;
    }

    public void SetStatus(
        Guid idGokartStatus
    )
    {
        IdGokartStatus = idGokartStatus;
    }

    public void SetHorsePower(
        int horsePowerToSet
    )
    {
        HorsePower = horsePowerToSet;
    }
}