using Vibify.Common.Presentation.Tests.Features.Helpers;
using Vibify.Identity.Presentation.Tests.Features.UserRoles.Abstractions;
using Vibify.Identity.Presentation.Tests.Features.UserRoles.Helpers;

namespace Vibify.Identity.Presentation.Tests.Features.UserRoles.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IUserRoleApiClient CreateRoleApiClient()
		{
			return new UserRoleApiClient(new ApiClient(webApplicationFactory.CreateClient()));
		}
	}
}
