using Vibify.Common.Domain.Features.Emails.Models;

namespace Vibify.Identity.Domain.Features.EmailConfirmationTokens.Abstractions;

public interface IEmailConfirmationTokenSendEmailRequestFactory
{
	public Task<SendEmailRequest> GetAsync(EmailConfirmationToken emailConfirmationToken, CancellationToken cancellationToken);
}
