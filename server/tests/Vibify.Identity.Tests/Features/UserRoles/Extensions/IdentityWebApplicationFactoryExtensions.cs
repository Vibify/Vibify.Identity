using Vibify.Common.Tests.Features.Extensions;
using Vibify.Common.Tests.Features.Helpers;
using Vibify.Identity.Presentation.Features.UserRoles.Utilities;
using Vibify.Identity.Tests.Features.UserRoles.Abstractions;
using Vibify.Identity.Tests.Features.UserRoles.Helpers;

namespace Vibify.Identity.Tests.Features.UserRoles.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IUserRoleEventClient CreateRoleEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new UserRoleEventClient(eventClient);
		}

		public IUserRoleNotificationClient CreateRoleNotificationClient(UserId userId)
		{
			var connection = webApplicationFactory.CreateHubConnection(userId.Id, UserRoleRoutes.Hub);

			return new UserRoleNotificationClient(new NotificationClient(connection));
		}
	}
}
