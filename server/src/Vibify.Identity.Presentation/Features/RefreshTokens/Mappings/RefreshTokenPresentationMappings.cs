using Vibify.Common.Application.Features.AccessTokens.Models;
using Vibify.Common.Presentation.Features.AccessTokens.Models.Responses;
using Vibify.Identity.Application.Features.RefreshTokens.Commands.Delete;
using Vibify.Identity.Application.Features.RefreshTokens.Commands.Issue;
using Vibify.Identity.Application.Features.RefreshTokens.Commands.Rotate;
using Vibify.Identity.Application.Features.RefreshTokens.Models;
using Vibify.Identity.Presentation.Features.RefreshTokens.Models.Responses;

namespace Vibify.Identity.Presentation.Features.RefreshTokens.Mappings;

internal class RefreshTokenPresentationMappings : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<SessionTokenCommandResponse, SetRefreshTokenCookieApiRequest>()
			.ConstructUsing(src => new(src.Id.Id, src.Id.Value, src.ExpiresAtUtc));

		config.NewConfig<IssueRefreshTokenApiRequest, IssueRefreshTokenCommandRequest>()
			.ConstructUsing(src => new(
									   src.Name,
									   src.Body.Password));

		config.NewConfig<IssueRefreshTokenCommandResponse, IssueRefreshTokenApiResponse>()
			.ConstructUsing(src => new(src.Response.AccessToken.Adapt<AccessTokenApiResponse>(config)));

		config.NewConfig<RotateRefreshTokenApiRequest, RotateRefreshTokenCommandRequest>()
			.ConstructUsing(src => new(
				src.Id,
				src.Value));

		config.NewConfig<RotateRefreshTokenCommandResponse, RotateRefreshTokenApiResponse>()
			.ConstructUsing(src => new(src.Response.AccessToken.Adapt<AccessTokenApiResponse>(config)));

		config.NewConfig<DeleteCurrentRefreshTokenApiRequest, DeleteRefreshTokenCommandRequest>()
			.ConstructUsing(src => new(
				src.Id,
				src.Value));

		config.NewConfig<AccessTokenCommandResponse, AccessTokenApiResponse>()
			.ConstructUsing(src => new(
				src.Value,
				src.ExpiresAtUtc));
	}
}
