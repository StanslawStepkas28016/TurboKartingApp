using AutoMapper;
using GokartsApp.Application.CQRS.Queries.GetAvailableGokarts;

namespace GokartsApp.Contracts.Queries.GetAvailableGokartNumbers;

public class GetAvailableGokartsProfile : Profile
{
    public GetAvailableGokartsProfile()
    {
        CreateMap<GetAvailableGokartNumbersRequest, GetAvailableGokartNumbersQuery>();

        CreateMap<List<int>, GetAvailableGokartNumbersQueryResult>()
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

        CreateMap<GetAvailableGokartNumbersQueryResult, GetAvailableGokartNumbersResponse>();
    }
}