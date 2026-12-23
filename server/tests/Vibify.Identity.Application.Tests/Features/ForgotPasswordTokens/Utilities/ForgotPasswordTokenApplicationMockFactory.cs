using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Abstractions;

namespace Vibify.Identity.Application.Tests.Features.ForgotPasswordTokens.Utilities;

public static class ForgotPasswordTokenApplicationMockFactory
{
	public static IForgotPasswordTokenCommandService CreateCommandService()
	{
		return Mocker.Mock<IForgotPasswordTokenCommandService>();
	}
}
