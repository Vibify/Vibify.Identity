using Vibify.Common.Application.Features.AccessTokens.Models;

namespace Vibify.Identity.Application.Features.RefreshTokens.Models;

public record SessionTokenCommandResponse(
	RefreshTokenIdCommandResponse Id,
	AccessTokenCommandResponse AccessToken,
	DateTimeOffset ExpiresAtUtc);
