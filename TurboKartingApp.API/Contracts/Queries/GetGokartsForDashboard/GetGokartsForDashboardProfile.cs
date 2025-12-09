using AutoMapper;
using TurboKartingApp.Application.CQRS.Queries.GetGokartsForDashboard;
using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Contracts.Queries.GetGokartsForDashboard;

public class GetGokartsForDashboardProfile : Profile
{
    public GetGokartsForDashboardProfile()
    {
        CreateMap<GetGokartsForDashboardRequest, GetGokartsForDashboardQuery>();

        CreateMap<PagedListDto<GokartDto>, GetGokartsForDashboardQueryResult>()
            .ForMember
            (
                dest => dest.GokartsPaged,
                exp => exp.MapFrom
                ((
                        src,
                        dest
                    ) => dest.GokartsPaged = src
                )
            );

        CreateMap<GetGokartsForDashboardQueryResult, GetGokartsForDashboardResponse>();
    }
}