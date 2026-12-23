using Vibify.Common.Presentation.Tests.Features.Helpers;
using Vibify.Identity.Presentation.Tests.Features.Users.Abstractions;
using Vibify.Identity.Presentation.Tests.Features.Users.Helpers;

namespace Vibify.Identity.Presentation.Tests.Features.Users.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IUserApiClient CreateApiClient()
		{
			return new UserApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
