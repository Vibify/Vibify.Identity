using Vibify.Identity.Domain.Features.RefreshTokens.Abstractions;

namespace Vibify.Identity.Application.Tests.Features.RefreshTokens.Utilities;

public static class RefreshTokenApplicationMockFactory
{
	public static IRefreshTokenCommandService CreateCommandService()
	{
		return Mocker.Mock<IRefreshTokenCommandService>();
	}
}
