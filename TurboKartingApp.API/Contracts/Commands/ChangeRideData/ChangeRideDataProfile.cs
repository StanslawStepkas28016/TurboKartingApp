using AutoMapper;
using TurboKartingApp.Application.CQRS.Commands.ChangeRideData;

namespace TurboKartingApp.Contracts.Commands.ChangeRideData;

public class ChangeRideDataProfile : Profile
{
    public ChangeRideDataProfile()
    {
        CreateMap<ChangeRideDataRequest, ChangeRideDataCommand>()
            .ForMember(dest => dest.IdRide, exp => exp.Ignore());

        CreateMap<ChangeRideDataCommandResult, ChangeRideDataResponse>();
    }
}