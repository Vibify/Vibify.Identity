using Vibify.Common.Presentation.Tests.Features.Helpers;
using Vibify.Identity.Presentation.Tests.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Presentation.Tests.Features.EmailConfirmationTokens.Helpers;

namespace Vibify.Identity.Presentation.Tests.Features.EmailConfirmationTokens.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IEmailConfirmationTokenApiClient CreateEmailConfirmationTokenApiClient()
		{
			return new EmailConfirmationTokenApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
