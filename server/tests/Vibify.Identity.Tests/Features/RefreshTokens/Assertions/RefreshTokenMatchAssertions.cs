using Vibify.Identity.Tests.Features.RefreshTokens.Assertions;
using Vibify.Identity.Tests.Features.UserRoles.Assertions;

namespace Vibify.Identity.Tests.Features.RefreshTokens.Assertions;

public static class RefreshTokenMatchAssertions
{
	extension(RefreshToken u)
	{
		public void ShouldSatisfy(RefreshToken refreshToken)
		{
			u.ShouldSatisfy(u => u.Matches(refreshToken));
		}
	}
}
