using Vibify.Identity.Domain.Features.RefreshTokens.Models.Responses;

namespace Vibify.Identity.Domain.Features.RefreshTokens.Abstractions;

public interface ISessionTokenGenerator
{
	public SessionToken Generate(RefreshToken refreshToken);
}
