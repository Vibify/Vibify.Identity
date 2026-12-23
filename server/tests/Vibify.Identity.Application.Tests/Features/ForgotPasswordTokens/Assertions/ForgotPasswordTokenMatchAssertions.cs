using Vibify.Identity.Application.Tests.Features.ForgotPasswordTokens.Utilities;
using Vibify.Identity.Domain.Features.Common.Helpers;
using Vibify.Identity.Events.Features.ForgotPasswordTokens;

namespace Vibify.Identity.Application.Tests.Features.ForgotPasswordTokens.Assertions;

public static class ForgotPasswordTokenMatchAssertions
{
	extension(User user)
	{
		public void ShouldSatisfy(VerifyForgotPasswordTokenCommandRequest request, IPasswordHasher passwordHasher)
		{
			user.ShouldSatisfy(p => p.Matches(request, passwordHasher));
		}
	}

	extension(ICollection<ForgotPasswordToken> forgotPasswordTokens)
	{
		public void ShouldSatisfy(AddForgotPasswordTokenCommandRequest request)
		{
			forgotPasswordTokens.ShouldSatisfy(p => p.Matches(request));
		}
	}

	extension(ICollection<ForgotPasswordTokenAddedEventRequest> r)
	{
		public void ShouldSatisfy(AddForgotPasswordTokenCommandRequest request, ICollection<ForgotPasswordToken> entities)
		{
			r.ShouldSatisfy(r => r.Matches(request, entities));
		}
	}

	extension(ICollection<ForgotPasswordTokenDeletedEventRequest> r)
	{
		public void ShouldSatisfy(VerifyForgotPasswordTokenCommandRequest request, ICollection<ForgotPasswordToken> entities)
		{
			r.ShouldSatisfy(r => r.Matches(request, entities));
		}
	}
}
