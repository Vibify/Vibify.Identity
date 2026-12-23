using Vibify.Identity.Presentation.Features.Users.Helpers;
using Vibify.Identity.Presentation.Features.Users.Utilities;

namespace Vibify.Identity.Presentation.Features.Users.Extensions;

public static class WebApplicationExtensions
{
	extension(WebApplication application)
	{
		public WebApplication MapUserHub()
		{
			application.MapHub<UserHub>(UserRoutes.Hub);

			return application;
		}
	}
}
