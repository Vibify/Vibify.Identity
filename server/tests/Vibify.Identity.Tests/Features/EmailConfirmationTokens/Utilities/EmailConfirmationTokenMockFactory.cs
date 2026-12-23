using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Helpers;

namespace Vibify.Identity.Tests.Features.EmailConfirmationTokens.Utilities;

public static class EmailConfirmationTokenMockFactory
{
	public static IEmailConfirmationTokenIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new EmailConfirmationTokenIncludeBuilderFactory(new EmailConfirmationTokenIncludeDescriptorFactory());
	}
}
