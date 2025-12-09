using AutoMapper;
using TurboKartingApp.Application.CQRS.Commands.AddGokart;

namespace TurboKartingApp.Contracts.Commands.AddGokart;

public class AddGokartProfile : Profile
{
    public AddGokartProfile()
    {
        CreateMap<AddGokartRequest, AddGokartCommand>();

        CreateMap<AddGokartCommandResult, AddGokartResponse>();
    }
}