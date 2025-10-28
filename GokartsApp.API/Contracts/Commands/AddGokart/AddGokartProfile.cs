using AutoMapper;
using GokartsApp.Application.CQRS.Commands.AddGokart;

namespace GokartsApp.Contracts.Commands.AddGokart;

public class AddGokartProfile : Profile
{
    public AddGokartProfile()
    {
        CreateMap<AddGokartRequest, AddGokartCommand>();

        CreateMap<AddGokartCommandResult, AddGokartResponse>();
    }
}