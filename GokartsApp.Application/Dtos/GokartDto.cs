using GokartsApp.Domain.Enums;

namespace GokartsApp.Application.Dtos;

public class GokartDto
{
    public required Guid IdGokart { get; set; }
    public required int Number { get; set; }
    public required int HorsePower { get; set; }
    public required RideTimes RideTime { get; set; }
    public required DateTime RideStartTime { get; set; }
    public required bool IsRiding { get; set; }
    public required string AdditionalNote { get; set; }
}