using AutoMapper;
using TurboKartingApp.Application.CQRS.Queries.GetRidesForClientUi;
using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Contracts.Queries.GetRidesForClientUi;

public class GetRidesForClientUiProfile : Profile
{
    public GetRidesForClientUiProfile()
    {
        CreateMap<GetRidesForClientUiRequest, GetRidesForClientUiQuery>();

        CreateMap<PagedListDto<RideDto>, GetRidesForClientUiQueryResult>()
            .ForMember
            (
                dest => dest.RidesPaged,
                exp => exp.MapFrom
                ((
                        src,
                        dest
                    ) => dest.RidesPaged = src
                )
            );

        CreateMap<GetRidesForClientUiQueryResult, GetRidesForClientUiResponse>();
    }
}