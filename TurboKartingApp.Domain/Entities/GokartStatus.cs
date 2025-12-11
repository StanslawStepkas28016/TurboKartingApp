namespace TurboKartingApp.Domain.Entities;

public class GokartStatus
{
    // Properties.
    public Guid IdGokartStatus { get; set; }
    public string Name { get; set; }

    // Navigation properties.
    public ICollection<Gokart> Gokarts { get; set; }

    // Factory methods.
    public static GokartStatus Create(
        string name
    )
    {
        return new GokartStatus
        {
            IdGokartStatus = Guid.NewGuid(),
            Name = name
        };
    }
}