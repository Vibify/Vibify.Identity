using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Utilities;

namespace Vibify.Identity.Domain.Features.ForgotPasswordTokens.Exceptions;

public class ForgotPasswordTokenExpiredException : BadRequestException
{
	public ForgotPasswordTokenExpiredException(ForgotPasswordTokenId id)
		: base(ForgotPasswordTokenExceptionErrorMessages.GetExpiredMessage(id))
	{
	}
}
