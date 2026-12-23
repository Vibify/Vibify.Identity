using Vibify.Common.Infrastructure.Features.Events.Utilities;
using Vibify.Identity.Events.Features.Users;

namespace Vibify.Identity.Infrastructure.Features.Users.Extensions;

public static class UserEventRequestExtensions
{
	extension(UserEventRequest user)
	{
		public string GetKey()
		{
			return CommonEventKeySelectorMessages.GetKey(user.Id);
		}
	}
}
