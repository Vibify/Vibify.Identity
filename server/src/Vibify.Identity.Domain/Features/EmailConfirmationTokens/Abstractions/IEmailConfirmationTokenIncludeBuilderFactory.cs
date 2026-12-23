using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Helpers;

namespace Vibify.Identity.Domain.Features.EmailConfirmationTokens.Abstractions;

public interface IEmailConfirmationTokenIncludeBuilderFactory
{
	public EmailConfirmationTokenIncludeBuilder Create();
}
