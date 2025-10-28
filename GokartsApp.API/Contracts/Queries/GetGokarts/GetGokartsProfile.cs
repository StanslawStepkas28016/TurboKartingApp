using AutoMapper;
using GokartsApp.Application.CQRS.Queries.GetGokarts;
using GokartsApp.Application.Dtos;

namespace GokartsApp.Contracts.Queries.GetGokarts;

public class GetGokartsProfile : Profile
{
    public GetGokartsProfile()
    {
        CreateMap<GetGokartsRequest, GetGokartsQuery>();

        CreateMap<PagedListDto<GokartDto>, GetGokartsQueryResult>()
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

        CreateMap<GetGokartsQueryResult, GetGokartsResponse>();
    }
}