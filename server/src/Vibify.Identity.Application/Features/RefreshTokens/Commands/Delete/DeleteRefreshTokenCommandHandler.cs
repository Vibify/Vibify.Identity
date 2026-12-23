using Vibify.Identity.Domain.Features.RefreshTokens.Abstractions;
using Vibify.Identity.Domain.Features.RefreshTokens.Models.Requests;

namespace Vibify.Identity.Application.Features.RefreshTokens.Commands.Delete;

internal class DeleteRefreshTokenCommandHandler : ICommandHandler<DeleteRefreshTokenCommandRequest>
{
	private readonly IApplicationMapper _mapper;
	private readonly IRefreshTokenCommandService _refreshTokenService;

	public DeleteRefreshTokenCommandHandler(
		IApplicationMapper mapper,
		IRefreshTokenCommandService refreshTokenService)
	{
		_mapper = mapper;
		_refreshTokenService = refreshTokenService;
	}

	public async Task Handle(
		DeleteRefreshTokenCommandRequest request,
		CancellationToken cancellationToken)
	{
		var serviceRequest = _mapper.Map<DeleteRefreshTokenCommand>(request);
		await _refreshTokenService.DeleteAsync(serviceRequest, cancellationToken);
	}
}
