using Vibify.Common.Presentation.Tests.Features.Helpers;
using Vibify.Identity.Presentation.Tests.Features.ForgotPasswordTokens.Abstractions;
using Vibify.Identity.Presentation.Tests.Features.ForgotPasswordTokens.Helpers;

namespace Vibify.Identity.Presentation.Tests.Features.ForgotPasswordTokens.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IForgotPasswordTokenApiClient CreateForgotPasswordTokenApiClient()
		{
			return new ForgotPasswordTokenApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
