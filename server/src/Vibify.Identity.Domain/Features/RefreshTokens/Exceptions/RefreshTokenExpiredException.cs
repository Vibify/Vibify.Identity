using Vibify.Identity.Domain.Features.RefreshTokens.Utilities;

namespace Vibify.Identity.Domain.Features.RefreshTokens.Exceptions;

public class RefreshTokenExpiredException : UnauthorizedException
{
	public RefreshTokenExpiredException(RefreshTokenId id)
		: base(RefreshTokenExceptionErrorMessages.GetExpiredMessage(id))
	{
	}
}
