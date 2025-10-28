using AutoMapper;
using GokartsApp.Application.CQRS.Queries.GetAvailableGokarts;

namespace GokartsApp.Contracts.Queries.GetAvailableGokarts;

public class GetAvailableGokartsProfile : Profile
{
    public GetAvailableGokartsProfile()
    {
        CreateMap<GetAvailableGokartsRequest, GetAvailableGokartsQuery>();

        CreateMap<List<int>, GetAvailableGokartsQueryResult>()
            .ForMember
            (
                dest => dest.GokartNumbersList,
                exp => exp.MapFrom
                ((
                        src,
                        dest
                    ) => dest.GokartNumbersList = src
                )
            );

        CreateMap<GetAvailableGokartsQueryResult, GetAvailableGokartsResponse>();
    }
}