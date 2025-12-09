using AutoMapper;
using TurboKartingApp.Application.CQRS.Commands.AddRide;

namespace TurboKartingApp.Contracts.Commands.AddRide;

public class AddRideProfile : Profile
{
    public AddRideProfile()
    {
        CreateMap<AddRideRequest, AddRideCommand>()
            .ForMember
            (
                dest => dest.IdGokart,
                exp => exp.Ignore()
            );

        CreateMap<AddRideCommandResult, AddRideResponse>();
    }
}