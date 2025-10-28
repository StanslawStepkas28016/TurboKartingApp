using FluentValidation;
using FluentValidation.Results;
using GokartsApp.Application.Abstractions;
using GokartsApp.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace GokartsApp.Application.CQRS.Commands.DeleteGokart;

public class DeleteGokartCommandHandler : IRequestHandler<DeleteGokartCommand, DeleteGokartCommandResult>
{
    private readonly ILogger<DeleteGokartCommandHandler> _logger;
    private readonly IValidator<DeleteGokartCommand> _inputValidator;
    private readonly IGokartRepository _gokartRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteGokartCommandHandler(
        ILogger<DeleteGokartCommandHandler> logger,
        IValidator<DeleteGokartCommand> inputValidator,
        IGokartRepository gokartRepository,
        IUnitOfWork unitOfWork
    )
    {
        _logger = logger;
        _inputValidator = inputValidator;
        _gokartRepository = gokartRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<DeleteGokartCommandResult> Handle(
        DeleteGokartCommand deleteGokartCommand,
        CancellationToken cancellationToken
    )
    {
        // Validate the input.
        ValidationResult inputValidationResult = await _inputValidator.ValidateAsync
            (deleteGokartCommand, cancellationToken);

        if (!inputValidationResult.IsValid)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Input validation failed, data provided {@DataProvided}. {Errors}",
                nameof(DeleteGokartCommandHandler),
                nameof(Handle),
                deleteGokartCommand,
                inputValidationResult.Errors.FirstOrDefault()!.ErrorMessage
            );

            throw new ArgumentException($"{inputValidationResult.Errors.FirstOrDefault()}");
        }

        // Check if gokart exits.
        if (!await _gokartRepository.DoesGokartExistByIdGokartAsync(deleteGokartCommand.IdGokart, cancellationToken))
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: User provided IdGokart: {IdGokart}, which does not point to any gokart.",
                nameof(DeleteGokartCommandHandler),
                nameof(Handle),
                deleteGokartCommand.IdGokart
            );

            throw new Exception("Gokart not found.");
        }

        // Fetch gokart data.
        Gokart gokart = (await _gokartRepository
            .GetGokartByIdGokartAsync(deleteGokartCommand.IdGokart, cancellationToken))!;

        gokart.SetIsRiding(false);

        // Persist all changes.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new DeleteGokartCommandResult { Message = "Gokart deleted successfully." };
    }
}