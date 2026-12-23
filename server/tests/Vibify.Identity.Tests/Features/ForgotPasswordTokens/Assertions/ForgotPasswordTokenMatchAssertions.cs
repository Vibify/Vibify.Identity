using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Assertions;
using Vibify.Identity.Tests.Features.ForgotPasswordTokens.Assertions;

namespace Vibify.Identity.Tests.Features.ForgotPasswordTokens.Assertions;

public static class ForgotPasswordTokenMatchAssertions
{
	extension(ForgotPasswordToken u)
	{
		public void ShouldSatisfy(ForgotPasswordToken forgotPasswordToken)
		{
			u.ShouldSatisfy(u => u.Matches(forgotPasswordToken));
		}
	}

	extension(ICollection<ForgotPasswordToken> u)
	{
		public void ShouldSatisfy(ICollection<ForgotPasswordToken> forgotPasswordTokens)
		{
			u.ShouldSatisfy(u => u.Matches(forgotPasswordTokens));
		}
	}
}
