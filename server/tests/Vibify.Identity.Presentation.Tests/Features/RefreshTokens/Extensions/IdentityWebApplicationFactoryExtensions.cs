using Vibify.Common.Presentation.Tests.Features.Helpers;
using Vibify.Identity.Presentation.Tests.Features.RefreshTokens.Abstractions;
using Vibify.Identity.Presentation.Tests.Features.RefreshTokens.Helpers;

namespace Vibify.Identity.Presentation.Tests.Features.RefreshTokens.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IRefreshTokenApiClient CreateRefreshTokenApiClient()
		{
			return new RefreshTokenApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
