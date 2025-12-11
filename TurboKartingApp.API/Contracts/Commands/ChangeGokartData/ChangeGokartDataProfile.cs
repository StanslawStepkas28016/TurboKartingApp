using AutoMapper;
using TurboKartingApp.Application.CQRS.Commands.ChangeGokartData;

namespace TurboKartingApp.Contracts.Commands.ChangeGokartData;

public class ChangeGokartDataProfile : Profile
{
    public ChangeGokartDataProfile()
    {
        CreateMap<ChangeGokartDataRequest, ChangeGokartDataCommand>()
            .ForMember(dest => dest.IdGokart, opt => opt.Ignore());

        CreateMap<ChangeGokartDataCommandResult, ChangeGokartDataResponse>();
    }
}