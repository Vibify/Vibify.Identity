using Vibify.Identity.Presentation.Features.UserRoles.Helpers;
using Vibify.Identity.Presentation.Features.UserRoles.Utilities;

namespace Vibify.Identity.Presentation.Features.UserRoles.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapUserRoleHub()
		{
			application.MapHub<UserRoleHub>(UserRoleRoutes.Hub);

			return application;
		}
	}
}
