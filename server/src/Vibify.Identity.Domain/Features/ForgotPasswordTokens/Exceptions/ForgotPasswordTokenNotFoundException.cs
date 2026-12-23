using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Utilities;

namespace Vibify.Identity.Domain.Features.ForgotPasswordTokens.Exceptions;

public class ForgotPasswordTokenNotFoundException : NotFoundException
{
	public ForgotPasswordTokenNotFoundException(ForgotPasswordTokenId id)
		: base(ForgotPasswordTokenExceptionErrorMessages.GetNotFoundMessage(id))
	{
	}
}
