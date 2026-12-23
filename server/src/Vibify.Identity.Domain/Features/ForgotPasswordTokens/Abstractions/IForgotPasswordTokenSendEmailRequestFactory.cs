using Vibify.Common.Domain.Features.Emails.Models;

namespace Vibify.Identity.Domain.Features.ForgotPasswordTokens.Abstractions;

public interface IForgotPasswordTokenSendEmailRequestFactory
{
	public Task<SendEmailRequest> GetAsync(ForgotPasswordToken forgotPasswordToken, CancellationToken cancellationToken);
}
