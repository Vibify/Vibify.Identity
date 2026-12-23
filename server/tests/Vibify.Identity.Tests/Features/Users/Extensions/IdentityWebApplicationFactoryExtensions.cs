using Vibify.Common.Tests.Features.Extensions;
using Vibify.Common.Tests.Features.Helpers;
using Vibify.Identity.Presentation.Features.Users.Utilities;
using Vibify.Identity.Tests.Features.Users.Abstractions;
using Vibify.Identity.Tests.Features.Users.Helpers;

namespace Vibify.Identity.Tests.Features.Users.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IUserEventClient CreateEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new UserEventClient(eventClient);
		}

		public IUserNotificationClient CreateNotificationClient(UserId userId)
		{
			var connection = webApplicationFactory.CreateHubConnection(userId.Id, UserRoutes.Hub);

			return new UserNotificationClient(new NotificationClient(connection));
		}
	}
}
