using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Abstractions;
using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Helpers;

namespace Vibify.Identity.Tests.Features.ForgotPasswordTokens.Utilities;

public static class ForgotPasswordTokenMockFactory
{
	public static IForgotPasswordTokenIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new ForgotPasswordTokenIncludeBuilderFactory(new ForgotPasswordTokenIncludeDescriptorFactory());
	}
}
