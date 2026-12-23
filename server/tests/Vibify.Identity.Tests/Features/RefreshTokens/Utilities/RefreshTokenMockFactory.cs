using Vibify.Identity.Domain.Features.RefreshTokens.Abstractions;
using Vibify.Identity.Domain.Features.RefreshTokens.Helpers;

namespace Vibify.Identity.Tests.Features.RefreshTokens.Utilities;

public static class RefreshTokenMockFactory
{
	public static IRefreshTokenIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new RefreshTokenIncludeBuilderFactory(new RefreshTokenIncludeDescriptorFactory());
	}
}
