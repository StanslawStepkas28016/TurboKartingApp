using AutoMapper;
using TurboKartingApp.Application.CQRS.Queries.GetNonRidingGokarts;
using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Contracts.Queries.GetNonRidingGokarts;

public class GetNonRidingGokartsProfile : Profile
{
    public GetNonRidingGokartsProfile()
    {
        CreateMap<GetNonRidingGokartsRequest, GetNonRidingGokartsQuery>();

        CreateMap<List<GokartDto>, GetNonRidingGokartsQueryResult>()
            .ForMember
            (
                dest => dest.NonRidingGokarts,
                exp => exp.MapFrom
                ((
                        src,
                        dest
                    ) => dest.NonRidingGokarts = src
                )
            );

        CreateMap<GetNonRidingGokartsQueryResult, GetNonRidingGokartsResponse>();
    }
}