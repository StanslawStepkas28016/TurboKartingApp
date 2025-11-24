using AutoMapper;
using GokartsApp.Application.CQRS.Queries.GetGokarts;
using GokartsApp.Application.Dtos;

namespace GokartsApp.Contracts.Queries.GetGokartsForDashboard;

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