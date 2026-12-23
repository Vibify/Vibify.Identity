using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Abstractions;

namespace Vibify.Identity.Application.Tests.Features.EmailConfirmationTokens.Utilities;

public static class EmailConfirmationTokenApplicationMockFactory
{
	public static IEmailConfirmationTokenCommandService CreateCommandService()
	{
		return Mocker.Mock<IEmailConfirmationTokenCommandService>();
	}
}
