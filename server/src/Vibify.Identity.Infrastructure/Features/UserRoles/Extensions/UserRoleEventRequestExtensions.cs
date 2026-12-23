using Vibify.Common.Infrastructure.Features.Events.Utilities;
using Vibify.Identity.Events.Features.UserRoles;

namespace Vibify.Identity.Infrastructure.Features.UserRoles.Extensions;

public static class UserRoleEventRequestExtensions
{
	extension(UserRoleEventRequest userRole)
	{
		public string GetKey()
		{
			return CommonEventKeySelectorMessages.GetKey(userRole.Id, userRole.Role);
		}
	}
}
