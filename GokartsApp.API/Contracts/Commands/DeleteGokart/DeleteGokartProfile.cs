using AutoMapper;
using GokartsApp.Application.CQRS.Commands.DeleteGokart;

namespace GokartsApp.Contracts.Commands.DeleteGokart;

public class DeleteGokartProfile : Profile
{
    public DeleteGokartProfile()
    {
        CreateMap<Guid, DeleteGokartCommand>()
            .ForMember
            (
                dest => dest.IdGokart,
                exp => exp.MapFrom(src => src)
            );

        CreateMap<DeleteGokartCommandResult, DeleteGokartResponse>();
    }
}