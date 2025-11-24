using AutoMapper;
using GokartsApp.Application.CQRS.Queries.GetGokartsForClientUi;
using GokartsApp.Application.Dtos;

namespace GokartsApp.Contracts.Queries.GetGokartsForClientUi;

public class GetGokartsForClientUiProfile : Profile
{
    public GetGokartsForClientUiProfile()
    {
        CreateMap<GetGokartsForClientUiRequest, GetGokartsForClientUiQuery>();

        CreateMap<PagedListDto<GokartDto>, GetGokartsForClientUiQueryResult>()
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

        CreateMap<GetGokartsForClientUiQueryResult, GetGokartsForClientUiResponse>();
    }
}