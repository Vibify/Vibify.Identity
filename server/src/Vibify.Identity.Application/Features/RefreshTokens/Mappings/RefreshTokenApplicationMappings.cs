using Vibify.Common.Application.Features.AccessTokens.Models;
using Vibify.Identity.Application.Features.RefreshTokens.Commands.Delete;
using Vibify.Identity.Application.Features.RefreshTokens.Commands.Issue;
using Vibify.Identity.Application.Features.RefreshTokens.Commands.Rotate;
using Vibify.Identity.Application.Features.RefreshTokens.Models;
using Vibify.Identity.Domain.Features.RefreshTokens.Models.Requests;
using Vibify.Identity.Domain.Features.RefreshTokens.Models.Responses;
using Vibify.Identity.Domain.Features.RefreshTokens.Models.ValueObjects;

namespace Vibify.Identity.Application.Features.RefreshTokens.Mappings;

public class RefreshTokenApplicationMappings : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<SessionToken, SessionTokenCommandResponse>()
			.ConstructUsing(src => new(
					src.Id.Adapt<RefreshTokenIdCommandResponse>(config),
					src.AccessToken.Adapt<AccessTokenCommandResponse>(config),
					src.ExpiresAtUtc));

		config.NewConfig<IssueRefreshTokenCommandRequest, IssueRefreshTokenCommand>()
			.ConstructUsing(src => new(
				new(src.Name),
				src.Password));

		config.NewConfig<SessionToken, IssueRefreshTokenCommandResponse>()
			.ConstructUsing(src => new(src.Adapt<SessionTokenCommandResponse>(config)));

		config.NewConfig<RotateRefreshTokenCommandRequest, RotateRefreshTokenCommand>()
			.ConstructUsing(src => new(
									   new(
										   new(src.Id),
										   src.Value)));

		config.NewConfig<SessionToken, RotateRefreshTokenCommandResponse>()
			.ConstructUsing(src => new(src.Adapt<SessionTokenCommandResponse>(config)));

		config.NewConfig<DeleteRefreshTokenCommandRequest, DeleteRefreshTokenCommand>()
			.ConstructUsing(src => new(
									   new(
										   new(src.Id),
										   src.Value)));

		config.NewConfig<RefreshTokenId, RefreshTokenIdCommandResponse>()
			.ConstructUsing(src => new(
				src.Id.Id,
				src.Value));
	}
}
