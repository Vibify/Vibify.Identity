using Vibify.Identity.Presentation.Features.RefreshTokens.Abstractions;

namespace Vibify.Identity.Presentation.Tests.Features.RefreshTokens.Utilities;

public static class RefreshTokenPresentationMockFactory
{
	public static IRefreshTokenCookieStore CreateCookieStore()
	{
		return Mocker.Mock<IRefreshTokenCookieStore>();
	}
}
