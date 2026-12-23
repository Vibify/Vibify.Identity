using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Utilities;

namespace Vibify.Identity.Domain.Features.EmailConfirmationTokens.Exceptions;

public class EmailConfirmationTokenExpiredException : BadRequestException
{
	public EmailConfirmationTokenExpiredException(EmailConfirmationTokenId id)
		: base(EmailConfirmationTokenExceptionErrorMessages.GetExpiredMessage(id))
	{
	}
}
