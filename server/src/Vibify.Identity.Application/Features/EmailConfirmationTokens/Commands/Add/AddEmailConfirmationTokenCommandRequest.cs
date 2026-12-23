namespace Vibify.Identity.Application.Features.EmailConfirmationTokens.Commands.Add;

public record AddEmailConfirmationTokenCommandRequest(string Name) : ICommandRequest;
