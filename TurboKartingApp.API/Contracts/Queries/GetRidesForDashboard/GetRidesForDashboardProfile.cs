using AutoMapper;
using TurboKartingApp.Application.CQRS.Queries.GetRidesForDashboard;
using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Contracts.Queries.GetRidesForDashboard;

public class GetRidesForDashboardProfile : Profile
{
    public GetRidesForDashboardProfile()
    {
        CreateMap<GetRidesForDashboardRequest, GetRidesForDashboardQuery>();

        CreateMap<PagedListDto<RideDto>, GetRidesForDashboardQueryResult>()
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

        CreateMap<GetRidesForDashboardQueryResult, GetRidesForDashboardResponse>();
    }
}